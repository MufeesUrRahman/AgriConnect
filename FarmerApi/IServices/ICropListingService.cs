using FarmerApi.DTOs;

namespace FarmerApi.IServices;

public interface ICropListingService
{
    Task<List<CropListingDto>> GetAllAsync();
    Task<CropListingDto?> GetByIdAsync(int id);
    Task<CropListingDto> CreateAsync(CropListingDto dto);
    Task<bool> UpdateAsync(int id, CropListingDto dto);
    Task<bool> DeleteAsync(int id);
}
