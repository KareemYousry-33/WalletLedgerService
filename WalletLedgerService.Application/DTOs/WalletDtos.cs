using WalletLedgerService.Domain.Enums;

namespace WalletLedgerService.Application.DTOs;

public record CreateWalletRequest(
    string OwnerName,
    string AccountNumber,
    string Currency = "EGP"
);

public record WalletAmountRequest(
    decimal Amount,
    string ReferenceCode,
    string? Note = null
);

public record TransferRequest(
    Guid SourceWalletId,
    Guid TargetWalletId,
    decimal Amount,
    string ReferenceCode,
    string? Note = null
);

public record WalletResponse(
    Guid Id,
    string OwnerName,
    string AccountNumber,
    string Currency,
    decimal Balance,
    bool IsActive,
    DateTimeOffset CreatedAt
);

public record LedgerEntryResponse(
    Guid Id,
    Guid WalletId,
    Guid? RelatedWalletId,
    TransactionType Type,
    decimal Amount,
    decimal BalanceAfter,
    string ReferenceCode,
    string? Note,
    DateTimeOffset CreatedAt
);