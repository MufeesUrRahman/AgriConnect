
using Microsoft.AspNetCore.Identity;

namespace AdminApi.Services;

public class AuthPasswordService
{
    private readonly PasswordHasher<string> _hasher = new();

    public string HashPassword(string email, string password)
    {
        return _hasher.HashPassword(email, password);
    }

    public bool VerifyPassword(
        string email,
        string password,
        string passwordHash)
    {
        var result = _hasher.VerifyHashedPassword(
            email,
            passwordHash,
            password);

        return result != PasswordVerificationResult.Failed;
    }
}
