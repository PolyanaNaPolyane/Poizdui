using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Poizdui.Domain.Entities;

namespace Poizdui.IdentityServer.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(UserManager<User> userManager) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = new User
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            RegistrationDate = DateTime.UtcNow,
            LastLogin = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

        return Ok(new { message = "Registration successful." });
    }
}