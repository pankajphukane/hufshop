using HufShop.Models;
using Microsoft.EntityFrameworkCore;

namespace HufShop.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<HufShopItem> HufShopItems => Set<HufShopItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HufShopItem>(entity =>
        {
            entity.ToTable("tbl_hufShop");
            entity.HasKey(x => x.ShopItemId);
            entity.Property(x => x.ShopItemId).ValueGeneratedOnAdd();
            entity.Property(x => x.Title).HasMaxLength(255).IsRequired();
            entity.Property(x => x.Titel).HasMaxLength(255).IsRequired();
            entity.Property(x => x.Beschreibung).HasMaxLength(1000).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(255).IsRequired();
            entity.Property(x => x.Price).HasPrecision(18, 4);
            entity.Property(x => x.CreatedBy).HasMaxLength(50).IsRequired();
            entity.Property(x => x.LastModifiedBy).HasMaxLength(50);
        });
    }
}
