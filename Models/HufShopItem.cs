namespace HufShop.Models;

public class HufShopItem
{
    public long ShopItemId { get; set; }
    public required string Title { get; set; }
    public required string Titel { get; set; }
    public required string Beschreibung { get; set; }
    public required string Description { get; set; }
    public byte[]? ImageAttachment { get; set; }
    public decimal Price { get; set; }
    public required string CreatedBy { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public string? LastModifiedBy { get; set; }
    public DateTime? LastModifiedOn { get; set; }
}
