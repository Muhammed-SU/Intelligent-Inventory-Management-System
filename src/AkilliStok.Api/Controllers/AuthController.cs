using System.Security.Claims;
using AkilliStok.Application.Common.Security;
using AkilliStok.Application.Features.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AkilliStok.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await _authService.LoginAsync(request, cancellationToken);
        return Ok(response);
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<CurrentUserDto> Me()
    {
        var currentUser = new CurrentUserDto(
            Guid.Parse(User.FindFirstValue(AppClaimTypes.UserId)!),
            User.FindFirstValue(AppClaimTypes.Email)!,
            User.FindFirstValue(AppClaimTypes.Name)!,
            User.FindAll(AppClaimTypes.Role).Select(claim => claim.Value).ToList());

        return Ok(currentUser);
    }
}