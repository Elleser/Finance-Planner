namespace FinancePlanner.Api.Controllers;

[ApiController]
[Route("api/finance-planer/transaction")]
public class TransactionController(TransactionService transactionService) : ControllerBase
{
    [HttpPost]
    [Route("income")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> IncomeAsync(TransactionDto request, CancellationToken cancellationToken)
    {
        var id = await transactionService.CreateTransaction(request, cancellationToken);
        return Ok(id);
    }
    
    [HttpPost]
    [Route("expenses")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExpensesAsync(TransactionDto request, CancellationToken cancellationToken)
    {
        var id = await transactionService.CreateTransaction(request, cancellationToken);
        return Ok(id);
    }
    
    [HttpGet]
    [Route("expenses")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetExpensesAsync()
    {
        return Ok();
    }
    
    [HttpGet]
    [Route("income")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetIncomeAsync()
    {
        return Ok();
    }
}
