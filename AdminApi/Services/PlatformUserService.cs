using Microsoft.EntityFrameworkCore;
using AdminApi.Data;
using AdminApi.DTOs;
using AdminApi.Entities;
using AdminApi.IServices;

namespace AdminApi.Services;

public class PlatformUserService : IPlatformUserService
{
    private readonly AdminDbContext _context;
    public PlatformUserService(AdminDbContext context) => _context = context;

    public async Task<List<PlatformUserDto>> GetAllAsync() => await _context.Set<PlatformUser>()
        .Select(entity => new PlatformUserDto
        {
            Id = entity.Id,
            FullName = entity.FullName,
            Email = entity.Email,
            Role = entity.Role,
            IsActive = entity.IsActive,
        }).ToListAsync();

    public async Task<PlatformUserDto?> GetByIdAsync(int id) => await _context.Set<PlatformUser>()
        .Where(entity => entity.Id == id)
        .Select(entity => new PlatformUserDto
        {
            Id = entity.Id,
            FullName = entity.FullName,
            Email = entity.Email,
            Role = entity.Role,
            IsActive = entity.IsActive,
        }).FirstOrDefaultAsync();

    public async Task<PlatformUserDto> CreateAsync(PlatformUserDto dto)
    {
        var entity = new PlatformUser
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Role = dto.Role,
            IsActive = dto.IsActive,
        };
        _context.Set<PlatformUser>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, PlatformUserDto dto)
    {
        var entity = await _context.Set<PlatformUser>().FindAsync(id);
        if (entity is null) return false;
        entity.FullName = dto.FullName;
        entity.Email = dto.Email;
        entity.Role = dto.Role;
        entity.IsActive = dto.IsActive;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<PlatformUser>().FindAsync(id);
        if (entity is null) return false;
        _context.Set<PlatformUser>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}