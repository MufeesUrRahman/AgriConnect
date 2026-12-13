
using AdminApi.Data;
using AdminApi.DTOs;
using AdminApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AdminApi.Services;

public class AuthService : IAuthService
{
    private readonly AdminDbContext _context;
    private readonly AuthPasswordService _passwordService;
    private readonly JwtTokenService _jwtService;

    public AuthService(
        AdminDbContext context,
        AuthPasswordService passwordService,
        JwtTokenService jwtService)
    {
        _context = context;
        _passwordService = passwordService;
        _jwtService = jwtService;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var role = request.Role.Trim();
        role = new[] { "Farmer", "Supplier", "Officer", "Admin" }
            .FirstOrDefault(x => string.Equals(x, role, StringComparison.OrdinalIgnoreCase))
            ?? string.Empty;
        if (string.IsNullOrEmpty(role)) return null;

        var account = await _context.AuthAccounts
            .FirstOrDefaultAsync(x =>
                x.Email.ToLower() == email &&
                x.Role == role);

        if (account == null || !account.IsActive)
            return null;

        var passwordValid = _passwordService.VerifyPassword(
            account.Email,
            request.Password,
            account.PasswordHash);

        if (!passwordValid)
            return null;

        var token = _jwtService.GenerateToken(account);

        return new LoginResponseDto
        {
            AccessToken = token.Token,
            ExpiresAt = token.ExpiresAt,
            UserId = account.Id,
            ProfileId = account.ProfileId,
            FullName = account.FullName,
            Email = account.Email,
            Role = account.Role
        };
    }
}
