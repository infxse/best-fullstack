namespace api.Controllers;

using api.Dtos;
using api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _users;
    private readonly SignInManager<IdentityUser> _signIn;

    public AuthController(UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) =>
        (_users, _signIn) = (users, signIn);

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] CredentialsRequest request)
    {
        var user = new IdentityUser { UserName = request.Email, Email = request.Email };
        var result = await _users.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(new { error = string.Join(" ", result.Errors.Select(e => e.Description).Distinct()) });

        await _signIn.SignInAsync(user, isPersistent: false);
        return Ok(new UserDto(request.Email, false));
    }

    [EnableRateLimiting("login")]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] CredentialsRequest request)
    {
        var result = await _signIn.PasswordSignInAsync(request.Email, request.Password, isPersistent: false, lockoutOnFailure: true);
        if (!result.Succeeded) return Unauthorized(new { error = "Wrong email or password, or too many attempts." });

        var user = (await _users.FindByNameAsync(request.Email))!;
        return Ok(new UserDto(user.Email!, await _users.IsInRoleAsync(user, AdminSeed.Role)));
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<UserDto> Me() => new UserDto(User.Identity!.Name!, User.IsInRole(AdminSeed.Role));
}
