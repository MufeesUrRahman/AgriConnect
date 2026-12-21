
using AdminApi.Data;
using AdminApi.DTOs;
using AdminApi.Entities;
using AdminApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminApi.Controllers;

[ApiController]
[Route("api/auth/accounts")]
[Authorize(Roles = "Admin")]
public class AuthAccountsController : ControllerBase
{
    private static readonly string[] AllowedRoles =
        ["Farmer", "Supplier", "Officer", "Admin"];

    private readonly AdminDbContext _db;
    private readonly AuthPasswordService _passwords;

    public AuthAccountsController(
        AdminDbContext db,
        AuthPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    // GET: api/auth/accounts
    [HttpGet]
    public async Task<ActionResult<List<AuthAccountDto>>> GetAll()
    {
        var accounts = await _db.AuthAccounts
            .AsNoTracking()
            .OrderBy(x => x.Role)
            .ThenBy(x => x.Email)
            .Select(x => new AuthAccountDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                Role = x.Role,
                ProfileId = x.ProfileId,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Ok(accounts);
    }

    // GET: api/auth/accounts/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthAccountDto>> GetById(int id)
    {
        var account = await _db.AuthAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (account is null)
            return NotFound(new { message = "Account not found." });

        return Ok(new AuthAccountDto
        {
            Id = account.Id,
            FullName = account.FullName,
            Email = account.Email,
            Role = account.Role,
            ProfileId = account.ProfileId,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt
        });
    }

    // POST: api/auth/accounts
    [HttpPost]
    public async Task<ActionResult<AuthAccountDto>> Create(
        [FromBody] CreateAuthAccountDto request)
    {
        var role = AllowedRoles.FirstOrDefault(x =>
            string.Equals(
                x,
                request.Role?.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (role is null)
            return BadRequest(new
            {
                message = "Role must be Farmer, Supplier, Officer or Admin."
            });

        var email = request.Email.Trim().ToLowerInvariant();

        if (await _db.AuthAccounts.AnyAsync(x => x.Email == email))
            return Conflict(new
            {
                message = "An account with this email already exists."
            });

        if (role != "Admin" &&
            (!request.ProfileId.HasValue || request.ProfileId.Value <= 0))
        {
            return BadRequest(new
            {
                message = "A valid role profile ID is required."
            });
        }

        if (role == "Admin" && request.ProfileId.HasValue)
            return BadRequest(new
            {
                message = "Admin accounts must not have a role profile ID."
            });

        var account = new AuthAccount
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = _passwords.HashPassword(
                email,
                request.Password),
            Role = role,
            ProfileId = request.ProfileId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.AuthAccounts.Add(account);
        await _db.SaveChangesAsync();

        var result = new AuthAccountDto
        {
            Id = account.Id,
            FullName = account.FullName,
            Email = account.Email,
            Role = account.Role,
            ProfileId = account.ProfileId,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt
        };

        return CreatedAtAction(
            nameof(GetById),
            new { id = account.Id },
            result);
    }

    // POST: api/auth/accounts/{id}/reset-password
    [HttpPost("{id:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(
        int id,
        [FromBody] ResetPasswordDto request)
    {
        if (string.IsNullOrWhiteSpace(request.NewPassword) ||
            request.NewPassword.Length < 6)
        {
            return BadRequest(new
            {
                message = "Password must contain at least 6 characters."
            });
        }

        var account = await _db.AuthAccounts.FindAsync(id);

        if (account is null)
            return NotFound(new { message = "Account not found." });

        account.PasswordHash = _passwords.HashPassword(
            account.Email,
            request.NewPassword);

        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Password reset successfully."
        });
    }

    // PATCH: api/auth/accounts/{id}/active
    [HttpPatch("{id:int}/active")]
    public async Task<IActionResult> SetActive(
        int id,
        [FromBody] bool isActive)
    {
        var account = await _db.AuthAccounts.FindAsync(id);

        if (account is null)
            return NotFound(new { message = "Account not found." });

        if (account.Role == "Admin" &&
            !isActive &&
            await _db.AuthAccounts.CountAsync(
                x => x.Role == "Admin" && x.IsActive) <= 1)
        {
            return Conflict(new
            {
                message = "The last active administrator cannot be disabled."
            });
        }

        account.IsActive = isActive;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/auth/accounts/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAccount(int id)
    {
        var account = await _db.AuthAccounts.FindAsync(id);

        if (account is null)
            return NotFound(new
            {
                message = "Account not found."
            });

        if (account.Role == "Admin" &&
            account.IsActive &&
            await _db.AuthAccounts.CountAsync(
                x => x.Role == "Admin" && x.IsActive) <= 1)
        {
            return Conflict(new
            {
                message = "The last active administrator cannot be deleted."
            });
        }

        // Delete only the login account.
        // The Farmer/Supplier/Officer profile remains untouched.
        _db.AuthAccounts.Remove(account);

        await _db.SaveChangesAsync();

        return Ok(new
        {
            message = "Login account deleted successfully."
        });
    }
}
