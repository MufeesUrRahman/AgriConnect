using FarmerApi.DTOs;

namespace FarmerApi.IServices;

public interface IFarmerService
{
    Task<List<FarmerDto>> GetAllAsync();
    Task<FarmerDto?> GetByIdAsync(int id);
    Task<FarmerDto> CreateAsync(FarmerDto dto);
    Task<bool> UpdateAsync(int id, FarmerDto dto);
    Task<bool> DeleteAsync(int id);
}
