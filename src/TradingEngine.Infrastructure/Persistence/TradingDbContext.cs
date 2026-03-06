using Microsoft.EntityFrameworkCore;
using TradingEngine.Domain.Entities;

namespace TradingEngine.Infrastructure.Persistence;

/// <summary>
/// Entity Framework database context for the trading system
/// </summary>
public class TradingDbContext : DbContext
{
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<Trade> Trades { get; set; } = null!;

    public TradingDbContext(DbContextOptions<TradingDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId);
            
            entity.Property(e => e.UserId)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Symbol)
                .IsRequired()
                .HasMaxLength(10);

            entity.Property(e => e.Price)
                .HasPrecision(18, 8);

            entity.Property(e => e.Quantity)
                .HasPrecision(18, 8);

            entity.Property(e => e.RemainingQuantity)
                .HasPrecision(18, 8);

            entity.HasIndex(e => e.Symbol);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => e.Status);
        });

        // Trade configuration
        modelBuilder.Entity<Trade>(entity =>
        {
            entity.HasKey(e => e.TradeId);

            entity.Property(e => e.Symbol)
                .IsRequired()
                .HasMaxLength(10);

            entity.Property(e => e.Price)
                .HasPrecision(18, 8);

            entity.Property(e => e.Quantity)
                .HasPrecision(18, 8);

            entity.HasIndex(e => e.Symbol);
            entity.HasIndex(e => e.ExecutedAt);
            entity.HasIndex(e => e.BuyOrderId);
            entity.HasIndex(e => e.SellOrderId);

            // Configure relationships
            entity.HasOne(e => e.BuyOrder)
                .WithMany()
                .HasForeignKey(e => e.BuyOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.SellOrder)
                .WithMany()
                .HasForeignKey(e => e.SellOrderId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
