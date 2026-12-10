using Microsoft.EntityFrameworkCore;
using AgriOfficerApi.Data;
using AgriOfficerApi.DTOs;
using AgriOfficerApi.Entities;
using AgriOfficerApi.IServices;

namespace AgriOfficerApi.Services;

public class VerificationService : IVerificationService
{
    private readonly OfficerDbContext _context;
    public VerificationService(OfficerDbContext context) => _context = context;

    public async Task<List<VerificationDto>> GetAllAsync() => await _context.Set<Verification>()
        .Select(entity => new VerificationDto
        {
            Id = entity.Id,
            SupplyRequestId = entity.SupplyRequestId,
            OfficerId = entity.OfficerId,
            Decision = entity.Decision,
            ComplianceNotes = entity.ComplianceNotes,
            ReviewedAt = entity.ReviewedAt,
        }).ToListAsync();

    public async Task<VerificationDto?> GetByIdAsync(int id) => await _context.Set<Verification>()
        .Where(entity => entity.Id == id)
        .Select(entity => new VerificationDto
        {
            Id = entity.Id,
            SupplyRequestId = entity.SupplyRequestId,
            OfficerId = entity.OfficerId,
            Decision = entity.Decision,
            ComplianceNotes = entity.ComplianceNotes,
            ReviewedAt = entity.ReviewedAt,
        }).FirstOrDefaultAsync();

    public async Task<VerificationDto> CreateAsync(VerificationDto dto)
    {
        var entity = new Verification
        {
            SupplyRequestId = dto.SupplyRequestId,
            OfficerId = dto.OfficerId,
            Decision = dto.Decision,
            ComplianceNotes = dto.ComplianceNotes,
            ReviewedAt = dto.ReviewedAt,
        };
        _context.Set<Verification>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, VerificationDto dto)
    {
        var entity = await _context.Set<Verification>().FindAsync(id);
        if (entity is null) return false;
        entity.SupplyRequestId = dto.SupplyRequestId;
        entity.OfficerId = dto.OfficerId;
        entity.Decision = dto.Decision;
        entity.ComplianceNotes = dto.ComplianceNotes;
        entity.ReviewedAt = dto.ReviewedAt;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<Verification>().FindAsync(id);
        if (entity is null) return false;
        _context.Set<Verification>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}