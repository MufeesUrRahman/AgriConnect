using AdminApi.DTOs;

namespace AdminApi.IServices;

public interface IPlatformUserService
{
    Task<List<PlatformUserDto>> GetAllAsync();
    Task<PlatformUserDto?> GetByIdAsync(int id);
    Task<PlatformUserDto> CreateAsync(PlatformUserDto dto);
    Task<bool> UpdateAsync(int id, PlatformUserDto dto);
    Task<bool> DeleteAsync(int id);
}