namespace FinancePlanner.Api.Controllers;

[ApiController]
[Route("api/finance-planer/auth")]
public class AuthContoller : ControllerBase
{
    private readonly AuthService _authService;

    public AuthContoller(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = await _authService.RegisterAsync(request, cancellationToken);
        
        return StatusCode(
            StatusCodes.Status201Created,
            new { userId });
    }
}