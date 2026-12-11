using WalletLedgerService.Application.DTOs;
using WalletLedgerService.Application.Interfaces;
using WalletLedgerService.Domain.Entities;
using WalletLedgerService.Domain.Enums;

namespace WalletLedgerService.Application.Services;

public class WalletService : IWalletService
{
    private readonly IWalletRepository _repository;

    public WalletService(IWalletRepository repository)
    {
        _repository = repository;
    }

    public async Task<WalletResponse> CreateWalletAsync(CreateWalletRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedAccount = request.AccountNumber.Trim().ToUpperInvariant();
        if (await _repository.AccountNumberExistsAsync(normalizedAccount, cancellationToken))
            throw new InvalidOperationException("رقم الحساب مستخدم بالفعل لمحفظة أخرى.");

        var wallet = new Wallet(request.OwnerName, normalizedAccount, request.Currency);
        await _repository.AddWalletAsync(wallet, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return MapToResponse(wallet);
    }

    public async Task<WalletResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var wallet = await _repository.GetByIdAsync(id, cancellationToken);
        return wallet is null ? null : MapToResponse(wallet);
    }

    public async Task<WalletResponse> DepositAsync(Guid walletId, WalletAmountRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureUniqueReferenceAsync(request.ReferenceCode, cancellationToken);

        Wallet? updatedWallet = null;
        await _repository.ExecuteInTransactionAsync(async ct =>
        {
            var wallet = await GetRequiredWalletAsync(walletId, ct);
            wallet.Deposit(request.Amount);

            var entry = new LedgerEntry(
                walletId: wallet.Id,
                type: TransactionType.Deposit,
                amount: request.Amount,
                balanceAfter: wallet.Balance,
                referenceCode: request.ReferenceCode,
                note: request.Note);

            await _repository.AddLedgerEntryAsync(entry, ct);
            await _repository.SaveChangesAsync(ct);
            updatedWallet = wallet;
        }, cancellationToken);

        return MapToResponse(updatedWallet!);
    }

    public async Task<WalletResponse> WithdrawAsync(Guid walletId, WalletAmountRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureUniqueReferenceAsync(request.ReferenceCode, cancellationToken);

        Wallet? updatedWallet = null;
        await _repository.ExecuteInTransactionAsync(async ct =>
        {
            var wallet = await GetRequiredWalletAsync(walletId, ct);
            wallet.Withdraw(request.Amount);

            var entry = new LedgerEntry(
                walletId: wallet.Id,
                type: TransactionType.Withdraw,
                amount: request.Amount,
                balanceAfter: wallet.Balance,
                referenceCode: request.ReferenceCode,
                note: request.Note);

            await _repository.AddLedgerEntryAsync(entry, ct);
            await _repository.SaveChangesAsync(ct);
            updatedWallet = wallet;
        }, cancellationToken);

        return MapToResponse(updatedWallet!);
    }

    public async Task TransferAsync(TransferRequest request, CancellationToken cancellationToken = default)
    {
        if (request.SourceWalletId == request.TargetWalletId)
            throw new InvalidOperationException("لا يمكن تحويل الرصيد من المحفظة إلى نفسها.");

        if (request.Amount <= 0)
            throw new InvalidOperationException("مبلغ التحويل يجب أن يكون أكبر من صفر.");

        await EnsureUniqueReferenceAsync(request.ReferenceCode, cancellationToken);

        await _repository.ExecuteInTransactionAsync(async ct =>
        {
            var sourceWallet = await GetRequiredWalletAsync(request.SourceWalletId, ct);
            var targetWallet = await GetRequiredWalletAsync(request.TargetWalletId, ct);

            sourceWallet.Withdraw(request.Amount);
            targetWallet.Deposit(request.Amount);

            var outEntry = new LedgerEntry(
                walletId: sourceWallet.Id,
                type: TransactionType.TransferOut,
                amount: request.Amount,
                balanceAfter: sourceWallet.Balance,
                referenceCode: $"{request.ReferenceCode.Trim()}-OUT",
                relatedWalletId: targetWallet.Id,
                note: request.Note);

            var inEntry = new LedgerEntry(
                walletId: targetWallet.Id,
                type: TransactionType.TransferIn,
                amount: request.Amount,
                balanceAfter: targetWallet.Balance,
                referenceCode: $"{request.ReferenceCode.Trim()}-IN",
                relatedWalletId: sourceWallet.Id,
                note: request.Note);

            await _repository.AddLedgerEntryAsync(outEntry, ct);
            await _repository.AddLedgerEntryAsync(inEntry, ct);
            await _repository.SaveChangesAsync(ct);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<LedgerEntryResponse>> GetLedgerAsync(Guid walletId, CancellationToken cancellationToken = default)
    {
        _ = await GetRequiredWalletAsync(walletId, cancellationToken);
        var entries = await _repository.GetLedgerByWalletIdAsync(walletId, cancellationToken);

        return entries.Select(e => new LedgerEntryResponse(
            e.Id,
            e.WalletId,
            e.RelatedWalletId,
            e.Type,
            e.Amount,
            e.BalanceAfter,
            e.ReferenceCode,
            e.Note,
            e.CreatedAt)).ToList();
    }

    private async Task<Wallet> GetRequiredWalletAsync(Guid walletId, CancellationToken cancellationToken)
    {
        var wallet = await _repository.GetByIdAsync(walletId, cancellationToken);
        return wallet ?? throw new KeyNotFoundException("المحفظة المطلوبة غير موجودة.");
    }

    private async Task EnsureUniqueReferenceAsync(string referenceCode, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(referenceCode))
            throw new ArgumentException("الكود المرجعي للعملية مطلوب.");

        if (await _repository.ReferenceCodeExistsAsync(referenceCode.Trim(), cancellationToken))
            throw new InvalidOperationException("تم تنفيذ عملية بنفس الكود المرجعي مسبقاً.");
    }

    private static WalletResponse MapToResponse(Wallet wallet) => new(
        wallet.Id,
        wallet.OwnerName,
        wallet.AccountNumber,
        wallet.Currency,
        wallet.Balance,
        wallet.IsActive,
        wallet.CreatedAt);
}