using FarmerApi.DTOs;

namespace FarmerApi.IServices;

public interface ISupplyRequestService
{
    Task<List<SupplyRequestDto>> GetAllAsync();
    Task<SupplyRequestDto?> GetByIdAsync(int id);
    Task<SupplyRequestDto> CreateAsync(SupplyRequestDto dto);
    Task<bool> UpdateAsync(int id, SupplyRequestDto dto);
    Task<bool> DeleteAsync(int id);
}
