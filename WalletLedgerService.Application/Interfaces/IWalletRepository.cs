using WalletLedgerService.Domain.Entities;

namespace WalletLedgerService.Application.Interfaces;

public interface IWalletRepository
{
    Task<Wallet?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> AccountNumberExistsAsync(string accountNumber, CancellationToken cancellationToken = default);
    Task<bool> ReferenceCodeExistsAsync(string referenceCode, CancellationToken cancellationToken = default);
    Task AddWalletAsync(Wallet wallet, CancellationToken cancellationToken = default);
    Task AddLedgerEntryAsync(LedgerEntry entry, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LedgerEntry>> GetLedgerByWalletIdAsync(Guid walletId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action, CancellationToken cancellationToken = default);
}