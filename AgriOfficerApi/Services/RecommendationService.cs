using Microsoft.EntityFrameworkCore;
using AgriOfficerApi.Data; using AgriOfficerApi.DTOs; using AgriOfficerApi.Entities; using AgriOfficerApi.IServices;
namespace AgriOfficerApi.Services;
public class RecommendationService : IRecommendationService
{
 private readonly OfficerDbContext _context; public RecommendationService(OfficerDbContext context)=>_context=context;
 private static RecommendationDto Map(Recommendation x)=>new(){Id=x.Id,OfficerId=x.OfficerId,FarmerId = x.FarmerId, Title=x.Title, Details=x.Details, CreatedAt=x.CreatedAt};
 public async Task<List<RecommendationDto>> GetAllAsync(int? officerId){var q=_context.Set<Recommendation>().AsQueryable();if(officerId.HasValue)q=q.Where(x=>x.OfficerId==officerId.Value);return await q.Select(x=>new RecommendationDto{Id=x.Id,OfficerId=x.OfficerId,FarmerId = x.FarmerId, Title=x.Title, Details=x.Details, CreatedAt=x.CreatedAt}).ToListAsync();}
 public async Task<RecommendationDto?> GetByIdAsync(int id,int? officerId){var q=_context.Set<Recommendation>().Where(x=>x.Id==id);if(officerId.HasValue)q=q.Where(x=>x.OfficerId==officerId.Value);var x=await q.FirstOrDefaultAsync();return x is null?null:Map(x);}
 public async Task<RecommendationDto> CreateAsync(RecommendationDto dto,int officerId,bool isAdmin){var entity=new Recommendation{OfficerId=isAdmin?dto.OfficerId:officerId,FarmerId=dto.FarmerId, Title=dto.Title, Details=dto.Details, CreatedAt=DateTime.UtcNow};_context.Add(entity);await _context.SaveChangesAsync();return Map(entity);}
 public async Task<bool> UpdateAsync(int id,RecommendationDto dto,int officerId,bool isAdmin){var entity=await _context.Set<Recommendation>().FirstOrDefaultAsync(x=>x.Id==id&&(isAdmin||x.OfficerId==officerId));if(entity is null)return false;entity.FarmerId=dto.FarmerId; entity.Title=dto.Title; entity.Details=dto.Details;if(isAdmin)entity.OfficerId=dto.OfficerId;await _context.SaveChangesAsync();return true;}
 public async Task<bool> DeleteAsync(int id,int officerId,bool isAdmin){var entity=await _context.Set<Recommendation>().FirstOrDefaultAsync(x=>x.Id==id&&(isAdmin||x.OfficerId==officerId));if(entity is null)return false;_context.Remove(entity);await _context.SaveChangesAsync();return true;}
}
