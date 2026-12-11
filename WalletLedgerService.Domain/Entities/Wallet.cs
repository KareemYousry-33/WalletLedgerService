namespace WalletLedgerService.Domain.Entities;

public class Wallet
{
    public Guid Id { get; private set; }
    public string OwnerName { get; private set; } = string.Empty;
    public string AccountNumber { get; private set; } = string.Empty;
    public string Currency { get; private set; } = "EGP";
    public decimal Balance { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private readonly List<LedgerEntry> _ledgerEntries = new();
    public IReadOnlyCollection<LedgerEntry> LedgerEntries => _ledgerEntries.AsReadOnly();

    private Wallet() { }

    public Wallet(string ownerName, string accountNumber, string currency = "EGP")
    {
        if (string.IsNullOrWhiteSpace(ownerName))
            throw new ArgumentException("اسم صاحب المحفظة مطلوب.");

        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("رقم الحساب مطلوب.");

        Id = Guid.NewGuid();
        OwnerName = ownerName.Trim();
        AccountNumber = accountNumber.Trim().ToUpperInvariant();
        Currency = string.IsNullOrWhiteSpace(currency) ? "EGP" : currency.Trim().ToUpperInvariant();
        Balance = 0m;
        IsActive = true;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void Deposit(decimal amount)
    {
        EnsureActive();
        if (amount <= 0)
            throw new InvalidOperationException("مبلغ الإيداع يجب أن يكون أكبر من صفر.");

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        EnsureActive();
        if (amount <= 0)
            throw new InvalidOperationException("مبلغ السحب يجب أن يكون أكبر من صفر.");

        if (Balance < amount)
            throw new InvalidOperationException("الرصيد غير كافٍ لإتمام العملية.");

        Balance -= amount;
    }

    public void Deactivate() => IsActive = false;

    private void EnsureActive()
    {
        if (!IsActive)
            throw new InvalidOperationException("المحفظة غير نشطة حالياً.");
    }
}