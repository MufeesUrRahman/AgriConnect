using Microsoft.EntityFrameworkCore;
using AgriOfficerApi.Data;
using AgriOfficerApi.DTOs;
using AgriOfficerApi.Entities;
using AgriOfficerApi.IServices;

namespace AgriOfficerApi.Services;

public class RecommendationService : IRecommendationService
{
    private readonly OfficerDbContext _context;
    public RecommendationService(OfficerDbContext context) => _context = context;

    public async Task<List<RecommendationDto>> GetAllAsync() => await _context.Set<Recommendation>()
        .Select(entity => new RecommendationDto
        {
            Id = entity.Id,
            OfficerId = entity.OfficerId,
            FarmerId = entity.FarmerId,
            Title = entity.Title,
            Details = entity.Details,
            CreatedAt = entity.CreatedAt,
        }).ToListAsync();

    public async Task<RecommendationDto?> GetByIdAsync(int id) => await _context.Set<Recommendation>()
        .Where(entity => entity.Id == id)
        .Select(entity => new RecommendationDto
        {
            Id = entity.Id,
            OfficerId = entity.OfficerId,
            FarmerId = entity.FarmerId,
            Title = entity.Title,
            Details = entity.Details,
            CreatedAt = entity.CreatedAt,
        }).FirstOrDefaultAsync();

    public async Task<RecommendationDto> CreateAsync(RecommendationDto dto)
    {
        var entity = new Recommendation
        {
            OfficerId = dto.OfficerId,
            FarmerId = dto.FarmerId,
            Title = dto.Title,
            Details = dto.Details,
            CreatedAt = dto.CreatedAt,
        };
        _context.Set<Recommendation>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, RecommendationDto dto)
    {
        var entity = await _context.Set<Recommendation>().FindAsync(id);
        if (entity is null) return false;
        entity.OfficerId = dto.OfficerId;
        entity.FarmerId = dto.FarmerId;
        entity.Title = dto.Title;
        entity.Details = dto.Details;
        entity.CreatedAt = dto.CreatedAt;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<Recommendation>().FindAsync(id);
        if (entity is null) return false;
        _context.Set<Recommendation>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}