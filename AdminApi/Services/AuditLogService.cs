using Microsoft.EntityFrameworkCore;
using AdminApi.Data;
using AdminApi.DTOs;
using AdminApi.Entities;
using AdminApi.IServices;

namespace AdminApi.Services;

public class AuditLogService : IAuditLogService
{
    private readonly AdminDbContext _context;
    public AuditLogService(AdminDbContext context) => _context = context;

    public async Task<List<AuditLogDto>> GetAllAsync() => await _context.Set<AuditLog>()
        .Select(entity => new AuditLogDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            Action = entity.Action,
            Details = entity.Details,
            CreatedAt = entity.CreatedAt,
        }).ToListAsync();

    public async Task<AuditLogDto?> GetByIdAsync(int id) => await _context.Set<AuditLog>()
        .Where(entity => entity.Id == id)
        .Select(entity => new AuditLogDto
        {
            Id = entity.Id,
            UserId = entity.UserId,
            Action = entity.Action,
            Details = entity.Details,
            CreatedAt = entity.CreatedAt,
        }).FirstOrDefaultAsync();

    public async Task<AuditLogDto> CreateAsync(AuditLogDto dto)
    {
        var entity = new AuditLog
        {
            UserId = dto.UserId,
            Action = dto.Action,
            Details = dto.Details,
            CreatedAt = dto.CreatedAt,
        };
        _context.Set<AuditLog>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, AuditLogDto dto)
    {
        var entity = await _context.Set<AuditLog>().FindAsync(id);
        if (entity is null) return false;
        entity.UserId = dto.UserId;
        entity.Action = dto.Action;
        entity.Details = dto.Details;
        entity.CreatedAt = dto.CreatedAt;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<AuditLog>().FindAsync(id);
        if (entity is null) return false;
        _context.Set<AuditLog>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}