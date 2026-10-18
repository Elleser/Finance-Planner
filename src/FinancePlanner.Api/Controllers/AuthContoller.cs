namespace FinancePlanner.Api.Controllers;

[ApiController]
[Route("api/finance-planer/auth")]
public class AuthContoller : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}