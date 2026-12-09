using FarmerApi.DTOs;

namespace FarmerApi.IServices;

public interface IFarmerOrderService
{
    Task<List<FarmerOrderDto>> GetAllAsync();
    Task<FarmerOrderDto?> GetByIdAsync(int id);
    Task<FarmerOrderDto> CreateAsync(FarmerOrderDto dto);
    Task<bool> UpdateAsync(int id, FarmerOrderDto dto);
    Task<bool> DeleteAsync(int id);
}
