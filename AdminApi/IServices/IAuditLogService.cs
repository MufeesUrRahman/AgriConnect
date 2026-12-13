using AdminApi.DTOs;

namespace AdminApi.IServices;

public interface IAuditLogService
{
    Task<List<AuditLogDto>> GetAllAsync();
    Task<AuditLogDto?> GetByIdAsync(int id);
    Task<AuditLogDto> CreateAsync(AuditLogDto dto);
    Task<bool> UpdateAsync(int id, AuditLogDto dto);
    Task<bool> DeleteAsync(int id);
}