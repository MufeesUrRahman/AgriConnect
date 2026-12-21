using FarmerApi.DTOs;
namespace FarmerApi.IServices;
public interface IFarmerOrderService
{
 Task<List<FarmerOrderDto>> GetAllAsync(int farmerId);
 Task<FarmerOrderDto?> GetByIdAsync(int id,int farmerId);
 Task<FarmerOrderDto> CreateAsync(FarmerOrderDto dto,int farmerId);
 Task<bool> UpdateAsync(int id,FarmerOrderDto dto,int farmerId);
 Task<bool> DeleteAsync(int id,int farmerId);
}
