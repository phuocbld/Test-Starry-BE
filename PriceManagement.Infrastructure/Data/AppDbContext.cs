using Microsoft.EntityFrameworkCore;
using PriceManagement.Domain.Entities;

namespace PriceManagement.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Item> Items => Set<Item>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Price> Prices => Set<Price>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        modelBuilder.Entity<Item>(entity =>
        {
            entity.ToTable("Items");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ItemCode).HasMaxLength(50).IsRequired();
            entity.Property(x => x.ItemName).HasMaxLength(255).IsRequired();
            entity.Property(x => x.Unit).HasMaxLength(50);
            entity.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("Active").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            entity.HasIndex(x => x.ItemCode).IsUnique();
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("Suppliers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.SupplierCode).HasMaxLength(50).IsRequired();
            entity.Property(x => x.SupplierName).HasMaxLength(255).IsRequired();
            entity.Property(x => x.ContactPerson).HasMaxLength(255);
            entity.Property(x => x.Email).HasMaxLength(255);
            entity.Property(x => x.Phone).HasMaxLength(50);
            entity.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("Active").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");
            entity.HasIndex(x => x.SupplierCode).IsUnique();
        });

        modelBuilder.Entity<Price>(entity =>
        {
            entity.ToTable("Prices");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.PriceValue).HasColumnName("Price").HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(x => x.Currency).HasMaxLength(10).HasDefaultValue("VND");
            entity.Property(x => x.EffectiveDate).HasColumnType("datetime").IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(x => x.UpdatedAt).HasColumnType("datetime").HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

            entity.HasIndex(x => x.ItemId).HasDatabaseName("idx_price_item");
            entity.HasIndex(x => x.SupplierId).HasDatabaseName("idx_price_supplier");
            entity.HasIndex(x => x.EffectiveDate).HasDatabaseName("idx_price_effective");

            entity.HasOne(x => x.Item)
                .WithMany(x => x.Prices)
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Supplier)
                .WithMany(x => x.Prices)
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        }
    }
}