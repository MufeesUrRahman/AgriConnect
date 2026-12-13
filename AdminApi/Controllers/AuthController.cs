using Microsoft.AspNetCore.Authorization;

using AdminApi.DTOs;
using AdminApi.IServices;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AdminApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password) ||
            string.IsNullOrWhiteSpace(request.Role))
        {
            return BadRequest(new
            {
                message = "Email, password and role are required."
            });
        }

        var result = await _authService.LoginAsync(request);

        if (result == null)
        {
            return Unauthorized(new
            {
                message = "Invalid email, password or role."
            });
        }

        return Ok(result);
    }
    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto request)
    {
        var idText = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (!int.TryParse(idText, out var accountId))
            return Unauthorized(new { message = "Invalid account identity." });

        if (request.NewPassword != request.ConfirmNewPassword)
            return BadRequest(new { message = "New password confirmation does not match." });

        var changed = await _authService.ChangePasswordAsync(accountId, request);
        if (!changed)
            return BadRequest(new { message = "Current password is incorrect or the new password is invalid." });

        return Ok(new { message = "Password changed successfully. Please sign in again." });
    }
}
