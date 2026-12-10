using AgriOfficerApi.DTOs;

namespace AgriOfficerApi.IServices;

public interface IRecommendationService
{
    Task<List<RecommendationDto>> GetAllAsync();
    Task<RecommendationDto?> GetByIdAsync(int id);
    Task<RecommendationDto> CreateAsync(RecommendationDto dto);
    Task<bool> UpdateAsync(int id, RecommendationDto dto);
    Task<bool> DeleteAsync(int id);
}