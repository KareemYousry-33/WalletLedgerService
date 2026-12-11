using Microsoft.EntityFrameworkCore;
using WalletLedgerService.Application.Interfaces;
using WalletLedgerService.Domain.Entities;
using WalletLedgerService.Infrastructure.Data;

namespace WalletLedgerService.Infrastructure.Repositories;

public class WalletRepository : IWalletRepository
{
    private readonly AppDbContext _context;

    public WalletRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Wallet?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _context.Wallets.FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    public async Task<bool> AccountNumberExistsAsync(string accountNumber, CancellationToken cancellationToken = default)
        => await _context.Wallets.AnyAsync(w => w.AccountNumber == accountNumber, cancellationToken);

    public async Task<bool> ReferenceCodeExistsAsync(string referenceCode, CancellationToken cancellationToken = default)
        => await _context.LedgerEntries.AnyAsync(e => e.ReferenceCode == referenceCode, cancellationToken);

    public async Task AddWalletAsync(Wallet wallet, CancellationToken cancellationToken = default)
        => await _context.Wallets.AddAsync(wallet, cancellationToken);

    public async Task AddLedgerEntryAsync(LedgerEntry entry, CancellationToken cancellationToken = default)
        => await _context.LedgerEntries.AddAsync(entry, cancellationToken);

    public async Task<IReadOnlyList<LedgerEntry>> GetLedgerByWalletIdAsync(Guid walletId, CancellationToken cancellationToken = default)
        => await _context.LedgerEntries
            .Where(e => e.WalletId == walletId)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await action(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}