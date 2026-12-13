
using AdminApi.DTOs;

namespace AdminApi.IServices;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);

    Task<bool> ChangePasswordAsync(
        int accountId,
        ChangePasswordDto request);

    Task<bool> ResetPasswordAsync(
        int accountId,
        ResetPasswordDto request);
}
