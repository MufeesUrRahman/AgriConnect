using AgriOfficerApi.DTOs;
namespace AgriOfficerApi.IServices;
public interface IVerificationService
{
 Task<List<VerificationDto>> GetAllAsync(int? officerId);
 Task<VerificationDto?> GetByIdAsync(int id,int? officerId);
 Task<VerificationDto> CreateAsync(VerificationDto dto,int officerId,bool isAdmin);
 Task<bool> UpdateAsync(int id,VerificationDto dto,int officerId,bool isAdmin);
 Task<bool> DeleteAsync(int id,int officerId,bool isAdmin);
}
