namespace HufShop.Models.DTOs;

public class ItemListQuery
{
    public string? Search { get; set; }
    public string? Title { get; set; }
    public string? Titel { get; set; }
    public string? Description { get; set; }
    public bool? IsActive { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SortBy { get; set; }
    public string? SortDir { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class ItemCreateUpdateDto
{
    public required string Title { get; set; }
    public required string Titel { get; set; }
    public required string Beschreibung { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public required string UserName { get; set; }
}

public class ItemOverviewDto
{
    public long ShopItemId { get; set; }
    public required string Title { get; set; }
    public required string Titel { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class PagedResponse<T>
{
    public required IReadOnlyCollection<T> Records { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
}

public class ItemFilterOptionsDto
{
    public required IReadOnlyCollection<string> Titles { get; set; }
    public required IReadOnlyCollection<string> Titels { get; set; }
}
