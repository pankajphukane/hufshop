using ClosedXML.Excel;
using HufShop.Data;
using HufShop.Models;
using HufShop.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HufShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<ItemOverviewDto>>> GetItems([FromQuery] ItemListQuery query)
    {
        var normalized = NormalizeQuery(query);
        var data = ApplyFilters(dbContext.HufShopItems.AsNoTracking(), normalized);
        data = ApplySorting(data, normalized.SortBy!, normalized.SortDir!);

        var totalRecords = await data.CountAsync();
        var records = await data
            .Skip((normalized.Page - 1) * normalized.PageSize)
            .Take(normalized.PageSize)
            .Select(x => new ItemOverviewDto
            {
                ShopItemId = x.ShopItemId,
                Title = x.Title,
                Titel = x.Titel,
                Description = x.Description,
                Price = x.Price,
                IsActive = x.IsActive,
                CreatedOn = x.CreatedOn
            })
            .ToListAsync();

        return Ok(new PagedResponse<ItemOverviewDto>
        {
            Records = records,
            Page = normalized.Page,
            PageSize = normalized.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)normalized.PageSize)
        });
    }

    [HttpGet("filter-options")]
    public async Task<ActionResult<ItemFilterOptionsDto>> GetFilterOptions()
    {
        var titles = await dbContext.HufShopItems
            .AsNoTracking()
            .Select(x => x.Title)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        var titels = await dbContext.HufShopItems
            .AsNoTracking()
            .Select(x => x.Titel)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();

        return Ok(new ItemFilterOptionsDto
        {
            Titles = titles,
            Titels = titels
        });
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<HufShopItem>> GetById(long id)
    {
        var item = await dbContext.HufShopItems.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<HufShopItem>> Create([FromBody] ItemCreateUpdateDto dto)
    {
        var item = new HufShopItem
        {
            Title = dto.Title.Trim(),
            Titel = dto.Titel.Trim(),
            Beschreibung = dto.Beschreibung.Trim(),
            Description = dto.Description.Trim(),
            Price = dto.Price,
            IsActive = dto.IsActive,
            CreatedBy = dto.UserName.Trim(),
            LastModifiedBy = dto.UserName.Trim(),
            LastModifiedOn = DateTime.UtcNow
        };

        dbContext.HufShopItems.Add(item);
        await dbContext.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.ShopItemId }, item);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<HufShopItem>> Update(long id, [FromBody] ItemCreateUpdateDto dto)
    {
        var item = await dbContext.HufShopItems.FindAsync(id);
        if (item is null) return NotFound();

        item.Title = dto.Title.Trim();
        item.Titel = dto.Titel.Trim();
        item.Beschreibung = dto.Beschreibung.Trim();
        item.Description = dto.Description.Trim();
        item.Price = dto.Price;
        item.IsActive = dto.IsActive;
        item.LastModifiedBy = dto.UserName.Trim();
        item.LastModifiedOn = DateTime.UtcNow;

        await dbContext.SaveChangesAsync();
        return Ok(item);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var item = await dbContext.HufShopItems.FindAsync(id);
        if (item is null) return NotFound();

        dbContext.HufShopItems.Remove(item);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:long}/image")]
    public async Task<IActionResult> UploadImage(long id, [FromForm] IFormFile file)
    {
        var item = await dbContext.HufShopItems.FindAsync(id);
        if (item is null) return NotFound();
        if (file.Length == 0) return BadRequest("Empty file.");

        await using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        item.ImageAttachment = ms.ToArray();
        item.LastModifiedOn = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("{id:long}/image")]
    public async Task<IActionResult> GetImage(long id)
    {
        var item = await dbContext.HufShopItems.AsNoTracking().SingleOrDefaultAsync(x => x.ShopItemId == id);
        if (item?.ImageAttachment is null || item.ImageAttachment.Length == 0) return NotFound();
        return File(item.ImageAttachment, "application/octet-stream");
    }

    [HttpGet("export")]
    public async Task<IActionResult> ExportToExcel([FromQuery] ItemListQuery query)
    {
        var normalized = NormalizeQuery(query);
        var data = ApplyFilters(dbContext.HufShopItems.AsNoTracking(), normalized);
        data = ApplySorting(data, normalized.SortBy!, normalized.SortDir!);
        var list = await data.ToListAsync();

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("HufShop Items");

        ws.Cell(1, 1).Value = "Item #";
        ws.Cell(1, 2).Value = "Title";
        ws.Cell(1, 3).Value = "Titel";
        ws.Cell(1, 4).Value = "Description";
        ws.Cell(1, 5).Value = "Price";
        ws.Cell(1, 6).Value = "Is Active";
        ws.Cell(1, 7).Value = "Created On";

        for (var i = 0; i < list.Count; i++)
        {
            var row = i + 2;
            var item = list[i];
            ws.Cell(row, 1).Value = item.ShopItemId;
            ws.Cell(row, 2).Value = item.Title;
            ws.Cell(row, 3).Value = item.Titel;
            ws.Cell(row, 4).Value = item.Description;
            ws.Cell(row, 5).Value = item.Price;
            ws.Cell(row, 6).Value = item.IsActive ? "Yes" : "No";
            ws.Cell(row, 7).Value = item.CreatedOn;
            ws.Cell(row, 7).Style.DateFormat.Format = "yyyy-MM-dd HH:mm";
        }

        ws.Columns().AdjustToContents();

        await using var stream = new MemoryStream();
        wb.SaveAs(stream);
        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"hufshop-items-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
    }

    private static ItemListQuery NormalizeQuery(ItemListQuery query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 100 ? 10 : query.PageSize;
        var sortBy = string.IsNullOrWhiteSpace(query.SortBy) ? "createdOn" : query.SortBy.Trim();
        var sortDir = string.Equals(query.SortDir, "asc", StringComparison.OrdinalIgnoreCase) ? "asc" : "desc";
        query.Page = page;
        query.PageSize = pageSize;
        query.SortBy = sortBy;
        query.SortDir = sortDir;
        return query;
    }

    private static IQueryable<HufShopItem> ApplyFilters(IQueryable<HufShopItem> data, ItemListQuery query)
    {
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            data = data.Where(x =>
                x.Title.ToLower().Contains(search) ||
                x.Titel.ToLower().Contains(search) ||
                x.Description.ToLower().Contains(search) ||
                x.Beschreibung.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(query.Title))
        {
            var title = query.Title.Trim().ToLower();
            data = data.Where(x => x.Title.ToLower() == title);
        }

        if (!string.IsNullOrWhiteSpace(query.Titel))
        {
            var titel = query.Titel.Trim().ToLower();
            data = data.Where(x => x.Titel.ToLower() == titel);
        }

        if (!string.IsNullOrWhiteSpace(query.Description))
        {
            var description = query.Description.Trim().ToLower();
            data = data.Where(x =>
                x.Description.ToLower().Contains(description) ||
                x.Beschreibung.ToLower().Contains(description));
        }

        if (query.IsActive.HasValue) data = data.Where(x => x.IsActive == query.IsActive.Value);
        if (query.MinPrice.HasValue) data = data.Where(x => x.Price >= query.MinPrice.Value);
        if (query.MaxPrice.HasValue) data = data.Where(x => x.Price <= query.MaxPrice.Value);

        return data;
    }

    private static IQueryable<HufShopItem> ApplySorting(IQueryable<HufShopItem> data, string sortBy, string sortDir)
    {
        var asc = string.Equals(sortDir, "asc", StringComparison.OrdinalIgnoreCase);
        return sortBy.ToLower() switch
        {
            "title" => asc ? data.OrderBy(x => x.Title) : data.OrderByDescending(x => x.Title),
            "titel" => asc ? data.OrderBy(x => x.Titel) : data.OrderByDescending(x => x.Titel),
            "price" => asc ? data.OrderBy(x => x.Price) : data.OrderByDescending(x => x.Price),
            "shopitemid" => asc ? data.OrderBy(x => x.ShopItemId) : data.OrderByDescending(x => x.ShopItemId),
            _ => asc ? data.OrderBy(x => x.CreatedOn) : data.OrderByDescending(x => x.CreatedOn)
        };
    }
}
