using FarmerApi.DTOs;
namespace FarmerApi.IServices;
public interface ISupplyRequestService
{
    Task<List<SupplyRequestDto>> GetAllAsync(int farmerId);
    Task<SupplyRequestDto?> GetByIdAsync(int id, int farmerId);
    Task<SupplyRequestDto> CreateAsync(SupplyRequestDto dto, int farmerId);
    Task<bool> UpdateAsync(int id, SupplyRequestDto dto, int farmerId);
    Task<bool> DeleteAsync(int id, int farmerId);
}
