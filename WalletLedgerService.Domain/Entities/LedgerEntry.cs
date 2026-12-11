using WalletLedgerService.Domain.Enums;

namespace WalletLedgerService.Domain.Entities;

public class LedgerEntry
{
    public Guid Id { get; private set; }
    public Guid WalletId { get; private set; }
    public Wallet Wallet { get; private set; } = null!;
    public Guid? RelatedWalletId { get; private set; }
    public TransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public decimal BalanceAfter { get; private set; }
    public string ReferenceCode { get; private set; } = string.Empty;
    public string? Note { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private LedgerEntry() { }

    public LedgerEntry(
        Guid walletId,
        TransactionType type,
        decimal amount,
        decimal balanceAfter,
        string referenceCode,
        Guid? relatedWalletId = null,
        string? note = null)
    {
        if (amount <= 0)
            throw new ArgumentException("قيمة القيد المالي يجب أن تكون موجبة.");

        if (string.IsNullOrWhiteSpace(referenceCode))
            throw new ArgumentException("الكود المرجعي مطلوب.");

        Id = Guid.NewGuid();
        WalletId = walletId;
        RelatedWalletId = relatedWalletId;
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
        ReferenceCode = referenceCode.Trim();
        Note = note?.Trim();
        CreatedAt = DateTimeOffset.UtcNow;
    }
}