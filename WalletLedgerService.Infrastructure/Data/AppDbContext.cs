using Microsoft.EntityFrameworkCore;
using WalletLedgerService.Domain.Entities;

namespace WalletLedgerService.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.ToTable("Wallets");
            entity.HasKey(w => w.Id);

            entity.Property(w => w.OwnerName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(w => w.AccountNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(w => w.AccountNumber)
                .IsUnique();

            entity.Property(w => w.Currency)
                .IsRequired()
                .HasMaxLength(10);

            entity.Property(w => w.Balance)
                .HasPrecision(18, 2);
        });

        modelBuilder.Entity<LedgerEntry>(entity =>
        {
            entity.ToTable("LedgerEntries");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Amount)
                .HasPrecision(18, 2);

            entity.Property(e => e.BalanceAfter)
                .HasPrecision(18, 2);

            entity.Property(e => e.ReferenceCode)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(e => e.ReferenceCode)
                .IsUnique();

            entity.Property(e => e.Note)
                .HasMaxLength(300);

            entity.HasOne(e => e.Wallet)
                .WithMany(w => w.LedgerEntries)
                .HasForeignKey(e => e.WalletId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}