using Microsoft.EntityFrameworkCore;
using AgriOfficerApi.Data;
using AgriOfficerApi.DTOs;
using AgriOfficerApi.Entities;
using AgriOfficerApi.IServices;

namespace AgriOfficerApi.Services;

public class AgricultureOfficerService : IAgricultureOfficerService
{
    private readonly OfficerDbContext _context;
    public AgricultureOfficerService(OfficerDbContext context) => _context = context;

    public async Task<List<OfficerDto>> GetAllAsync() => await _context.Set<AgricultureOfficer>()
        .Select(entity => new OfficerDto
        {
            Id = entity.Id,
            FullName = entity.FullName,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            Region = entity.Region,
        }).ToListAsync();

    public async Task<OfficerDto?> GetByIdAsync(int id) => await _context.Set<AgricultureOfficer>()
        .Where(entity => entity.Id == id)
        .Select(entity => new OfficerDto
        {
            Id = entity.Id,
            FullName = entity.FullName,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            Region = entity.Region,
        }).FirstOrDefaultAsync();

    public async Task<OfficerDto> CreateAsync(OfficerDto dto)
    {
        var entity = new AgricultureOfficer
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Region = dto.Region,
        };
        _context.Set<AgricultureOfficer>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, OfficerDto dto)
    {
        var entity = await _context.Set<AgricultureOfficer>().FindAsync(id);
        if (entity is null) return false;
        entity.FullName = dto.FullName;
        entity.Email = dto.Email;
        entity.PhoneNumber = dto.PhoneNumber;
        entity.Region = dto.Region;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<AgricultureOfficer>().FindAsync(id);
        if (entity is null) return false;
        _context.Set<AgricultureOfficer>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}