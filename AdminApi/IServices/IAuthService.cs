
using AdminApi.DTOs;

namespace AdminApi.IServices;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginRequestDto request);
}
