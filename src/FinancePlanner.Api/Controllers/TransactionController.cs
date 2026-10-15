using FinancePlanner.Api.Application.Services;
using FinancePlanner.Api.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace FinancePlanner.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class TransactionController : ControllerBase
{
    
    private readonly ILogger<TransactionController> _logger;
    
    private readonly TransactionService _transactionService;
    
    public TransactionController(ILogger<TransactionController> logger, TransactionService transactionService)
    {
        _logger = logger;
        _transactionService = transactionService;
    }

    [HttpPost]
    public async Task<IActionResult> IncomeAsync(TransactionDto request, CancellationToken cancellationToken)
    {
        var id = await _transactionService.CreateTransaction(request, cancellationToken);
        return Ok(id);
    }
    
    [HttpPost]
    public async Task<IActionResult> ExpensesAsync(TransactionDto request, CancellationToken cancellationToken)
    {
        var id = await _transactionService.CreateTransaction(request, cancellationToken);
        return Ok(id);
    }
    
    [HttpGet]
    public async Task<IActionResult> GetExpensesAsync()
    {
        return Ok();
    }
    
    [HttpGet]
    public async Task<IActionResult> GetIncomeAsync()
    {
        return Ok();
    }
}
