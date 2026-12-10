using AgriOfficerApi.DTOs;

namespace AgriOfficerApi.IServices;

public interface IVerificationService
{
    Task<List<VerificationDto>> GetAllAsync();
    Task<VerificationDto?> GetByIdAsync(int id);
    Task<VerificationDto> CreateAsync(VerificationDto dto);
    Task<bool> UpdateAsync(int id, VerificationDto dto);
    Task<bool> DeleteAsync(int id);
}