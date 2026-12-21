using FarmerApi.DTOs;
namespace FarmerApi.IServices;
public interface ICropListingService
{
 Task<List<CropListingDto>> GetAllAsync();
 Task<CropListingDto?> GetByIdAsync(int id);
 Task<CropListingDto> CreateAsync(CropListingDto dto,int farmerId);
 Task<bool> UpdateAsync(int id,CropListingDto dto,int farmerId);
 Task<bool> DeleteAsync(int id,int farmerId);
}
