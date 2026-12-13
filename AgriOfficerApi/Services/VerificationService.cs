using Microsoft.EntityFrameworkCore;
using AgriOfficerApi.Data; using AgriOfficerApi.DTOs; using AgriOfficerApi.Entities; using AgriOfficerApi.IServices;
namespace AgriOfficerApi.Services;
public class VerificationService : IVerificationService
{
 private readonly OfficerDbContext _context; public VerificationService(OfficerDbContext context)=>_context=context;
 private static VerificationDto Map(Verification x)=>new(){Id=x.Id,OfficerId=x.OfficerId,SupplyRequestId = x.SupplyRequestId, Decision=x.Decision, ComplianceNotes=x.ComplianceNotes, ReviewedAt=x.ReviewedAt};
 public async Task<List<VerificationDto>> GetAllAsync(int? officerId){var q=_context.Set<Verification>().AsQueryable();if(officerId.HasValue)q=q.Where(x=>x.OfficerId==officerId.Value);return await q.Select(x=>new VerificationDto{Id=x.Id,OfficerId=x.OfficerId,SupplyRequestId = x.SupplyRequestId, Decision=x.Decision, ComplianceNotes=x.ComplianceNotes, ReviewedAt=x.ReviewedAt}).ToListAsync();}
 public async Task<VerificationDto?> GetByIdAsync(int id,int? officerId){var q=_context.Set<Verification>().Where(x=>x.Id==id);if(officerId.HasValue)q=q.Where(x=>x.OfficerId==officerId.Value);var x=await q.FirstOrDefaultAsync();return x is null?null:Map(x);}
 public async Task<VerificationDto> CreateAsync(VerificationDto dto,int officerId,bool isAdmin){var entity=new Verification{OfficerId=isAdmin?dto.OfficerId:officerId,SupplyRequestId=dto.SupplyRequestId, Decision=dto.Decision, ComplianceNotes=dto.ComplianceNotes, ReviewedAt=dto.ReviewedAt};_context.Add(entity);await _context.SaveChangesAsync();return Map(entity);}
 public async Task<bool> UpdateAsync(int id,VerificationDto dto,int officerId,bool isAdmin){var entity=await _context.Set<Verification>().FirstOrDefaultAsync(x=>x.Id==id&&(isAdmin||x.OfficerId==officerId));if(entity is null)return false;entity.SupplyRequestId=dto.SupplyRequestId; entity.Decision=dto.Decision; entity.ComplianceNotes=dto.ComplianceNotes; entity.ReviewedAt=dto.ReviewedAt;if(isAdmin)entity.OfficerId=dto.OfficerId;await _context.SaveChangesAsync();return true;}
 public async Task<bool> DeleteAsync(int id,int officerId,bool isAdmin){var entity=await _context.Set<Verification>().FirstOrDefaultAsync(x=>x.Id==id&&(isAdmin||x.OfficerId==officerId));if(entity is null)return false;_context.Remove(entity);await _context.SaveChangesAsync();return true;}
}
