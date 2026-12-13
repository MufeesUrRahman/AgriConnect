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

    public AuthAccountsController(AdminDbContext db, AuthPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    [HttpGet]
    public async Task<ActionResult<List<AuthAccountDto>>> GetAll()
    {
        var accounts = await _db.AuthAccounts.AsNoTracking()
            .OrderBy(x => x.Role).ThenBy(x => x.Email)
            .Select(x => new AuthAccountDto
            {
                Id = x.Id, FullName = x.FullName, Email = x.Email,
                Role = x.Role, ProfileId = x.ProfileId,
                IsActive = x.IsActive, CreatedAt = x.CreatedAt
            }).ToListAsync();
        return Ok(accounts);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthAccountDto>> GetById(int id)
    {
        var x = await _db.AuthAccounts.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        if (x is null) return NotFound();
        return Ok(new AuthAccountDto
        {
            Id = x.Id, FullName = x.FullName, Email = x.Email, Role = x.Role,
            ProfileId = x.ProfileId, IsActive = x.IsActive, CreatedAt = x.CreatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<AuthAccountDto>> Create(CreateAuthAccountDto request)
    {
        var role = AllowedRoles.FirstOrDefault(x =>
            string.Equals(x, request.Role?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (role is null)
            return BadRequest(new { message = "Role must be Farmer, Supplier, Officer or Admin." });

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.AuthAccounts.AnyAsync(x => x.Email == email))
            return Conflict(new { message = "An account with this email already exists." });

        if (role != "Admin" && (!request.ProfileId.HasValue || request.ProfileId.Value <= 0))
            return BadRequest(new { message = "A valid existing role profile ID is required for Farmer, Supplier and Officer accounts." });

        if (role == "Admin" && request.ProfileId.HasValue)
            return BadRequest(new { message = "Admin accounts must not have a role profile ID." });

        var account = new AuthAccount
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = _passwords.HashPassword(email, request.Password),
            Role = role,
            ProfileId = request.ProfileId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.AuthAccounts.Add(account);
        await _db.SaveChangesAsync();

        var result = new AuthAccountDto
        {
            Id = account.Id, FullName = account.FullName, Email = account.Email,
            Role = account.Role, ProfileId = account.ProfileId,
            IsActive = account.IsActive, CreatedAt = account.CreatedAt
        };

        return CreatedAtAction(nameof(GetById), new { id = account.Id }, result);
    }

    [HttpPatch("{id:int}/active")]
    public async Task<IActionResult> SetActive(int id, [FromBody] bool isActive)
    {
        var account = await _db.AuthAccounts.FindAsync(id);
        if (account is null) return NotFound();
        if (account.Role == "Admin" && !isActive &&
            await _db.AuthAccounts.CountAsync(x => x.Role == "Admin" && x.IsActive) <= 1)
            return Conflict(new { message = "The last active administrator cannot be disabled." });
        account.IsActive = isActive;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
