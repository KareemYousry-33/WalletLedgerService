using Microsoft.AspNetCore.Mvc;
using WalletLedgerService.Application.DTOs;
using WalletLedgerService.Application.Interfaces;

namespace WalletLedgerService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WalletsController : ControllerBase
{
    private readonly IWalletService _walletService;

    public WalletsController(IWalletService walletService)
    {
        _walletService = walletService;
    }

    [HttpPost]
    public async Task<ActionResult<WalletResponse>> Create(
        [FromBody] CreateWalletRequest request,
        CancellationToken cancellationToken)
    {
        var wallet = await _walletService.CreateWalletAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = wallet.Id }, wallet);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WalletResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var wallet = await _walletService.GetByIdAsync(id, cancellationToken);
        return wallet is null ? NotFound() : Ok(wallet);
    }

    [HttpPost("{id:guid}/deposit")]
    public async Task<ActionResult<WalletResponse>> Deposit(
        Guid id,
        [FromBody] WalletAmountRequest request,
        CancellationToken cancellationToken)
    {
        var wallet = await _walletService.DepositAsync(id, request, cancellationToken);
        return Ok(wallet);
    }

    [HttpPost("{id:guid}/withdraw")]
    public async Task<ActionResult<WalletResponse>> Withdraw(
        Guid id,
        [FromBody] WalletAmountRequest request,
        CancellationToken cancellationToken)
    {
        var wallet = await _walletService.WithdrawAsync(id, request, cancellationToken);
        return Ok(wallet);
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer(
        [FromBody] TransferRequest request,
        CancellationToken cancellationToken)
    {
        await _walletService.TransferAsync(request, cancellationToken);
        return Ok(new { message = "تم تنفيذ التحويل بنجاح." });
    }

    [HttpGet("{id:guid}/ledger")]
    public async Task<ActionResult<IReadOnlyList<LedgerEntryResponse>>> GetLedger(
        Guid id,
        CancellationToken cancellationToken)
    {
        var entries = await _walletService.GetLedgerAsync(id, cancellationToken);
        return Ok(entries);
    }
}