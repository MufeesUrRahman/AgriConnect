using AgriOfficerApi.DTOs;

namespace AgriOfficerApi.IServices;

public interface IAgricultureOfficerService
{
    Task<List<OfficerDto>> GetAllAsync();
    Task<OfficerDto?> GetByIdAsync(int id);
    Task<OfficerDto> CreateAsync(OfficerDto dto);
    Task<bool> UpdateAsync(int id, OfficerDto dto);
    Task<bool> DeleteAsync(int id);
}