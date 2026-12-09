using Microsoft.EntityFrameworkCore;
using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;

namespace FarmerApi.Services;

public class FarmerService : IFarmerService
{
    private readonly FarmerDbContext _context;
    public FarmerService(FarmerDbContext context) => _context = context;

    public async Task<List<FarmerDto>> GetAllAsync() => await _context.Set<Farmer>()
        .Select(entity => new FarmerDto
        {
            Id = entity.Id,
            FullName = entity.FullName,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            Address = entity.Address,
        }).ToListAsync();

    public async Task<FarmerDto?> GetByIdAsync(int id) => await _context.Set<Farmer>()
        .Where(entity => entity.Id == id)
        .Select(entity => new FarmerDto
        {
            Id = entity.Id,
            FullName = entity.FullName,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            Address = entity.Address,
        }).FirstOrDefaultAsync();

    public async Task<FarmerDto> CreateAsync(FarmerDto dto)
    {
        var entity = new Farmer
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
        };
        _context.Set<Farmer>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, FarmerDto dto)
    {
        var entity = await _context.Set<Farmer>().FindAsync(id);
        if (entity is null) return false;
        entity.FullName = dto.FullName;
        entity.Email = dto.Email;
        entity.PhoneNumber = dto.PhoneNumber;
        entity.Address = dto.Address;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<Farmer>().FindAsync(id);
        if (entity is null) return false;
        _context.Set<Farmer>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
