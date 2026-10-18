namespace FinancePlanner.Api.Controllers;

[ApiController]
[Route("api/finance-planer/account")]
public class AccountController : ControllerBase
{
    [HttpPost]
    [Route("create")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAccountAsync()
    {
        return Ok();
    }
    
    [HttpGet]
    [Route("get")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAccountAsync()
    {
        return Ok();
    }
    
    [HttpPut]
    [Route("update")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateAccountAsync()
    {
        return Ok();
    }
    
    [HttpDelete]
    [Route("delete")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteAccountAsync()
    {
        return Ok();
    }
}