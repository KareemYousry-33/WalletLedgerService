using WalletLedgerService.Application.DTOs;

namespace WalletLedgerService.Application.Interfaces;

public interface IWalletService
{
    Task<WalletResponse> CreateWalletAsync(CreateWalletRequest request, CancellationToken cancellationToken = default);
    Task<WalletResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<WalletResponse> DepositAsync(Guid walletId, WalletAmountRequest request, CancellationToken cancellationToken = default);
    Task<WalletResponse> WithdrawAsync(Guid walletId, WalletAmountRequest request, CancellationToken cancellationToken = default);
    Task TransferAsync(TransferRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LedgerEntryResponse>> GetLedgerAsync(Guid walletId, CancellationToken cancellationToken = default);
}