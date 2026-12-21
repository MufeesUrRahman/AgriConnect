using AgriOfficerApi.DTOs;
namespace AgriOfficerApi.IServices;
public interface IRecommendationService
{
 Task<List<RecommendationDto>> GetAllAsync(int? officerId);
 Task<RecommendationDto?> GetByIdAsync(int id,int? officerId);
 Task<RecommendationDto> CreateAsync(RecommendationDto dto,int officerId,bool isAdmin);
 Task<bool> UpdateAsync(int id,RecommendationDto dto,int officerId,bool isAdmin);
 Task<bool> DeleteAsync(int id,int officerId,bool isAdmin);
}
