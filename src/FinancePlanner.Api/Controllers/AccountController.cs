using Microsoft.AspNetCore.Mvc;

namespace FinancePlanner.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class AccountController : ControllerBase
{
    public AccountController()
    {
        
    }
    
    [HttpPost]
    public async Task<IActionResult> CreateAccountAsync()
    {
        return Ok();
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAccountAsync()
    {
        return Ok();
    }
    
    [HttpPut]
    public async Task<IActionResult> UpdateAccountAsync()
    {
        return Ok();
    }
    
    [HttpDelete]
    public async Task<IActionResult> DeleteAccountAsync()
    {
        return Ok();
    }
}