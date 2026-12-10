using Microsoft.EntityFrameworkCore;
using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs;
using AgriSupplierApi.Entities;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Services;

public class SupplierService : ISupplierService
{
    private readonly SupplierDbContext _context;
    public SupplierService(SupplierDbContext context) => _context = context;

    public async Task<List<SupplierDto>> GetAllAsync() => await _context.Set<Supplier>()
        .Select(entity => new SupplierDto
        {
            Id = entity.Id,
            BusinessName = entity.BusinessName,
            ContactPerson = entity.ContactPerson,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            Region = entity.Region,
        }).ToListAsync();

    public async Task<SupplierDto?> GetByIdAsync(int id) => await _context.Set<Supplier>()
        .Where(entity => entity.Id == id)
        .Select(entity => new SupplierDto
        {
            Id = entity.Id,
            BusinessName = entity.BusinessName,
            ContactPerson = entity.ContactPerson,
            Email = entity.Email,
            PhoneNumber = entity.PhoneNumber,
            Region = entity.Region,
        }).FirstOrDefaultAsync();

    public async Task<SupplierDto> CreateAsync(SupplierDto dto)
    {
        var entity = new Supplier
        {
            BusinessName = dto.BusinessName,
            ContactPerson = dto.ContactPerson,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Region = dto.Region,
        };
        _context.Set<Supplier>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, SupplierDto dto)
    {
        var entity = await _context.Set<Supplier>().FindAsync(id);
        if (entity is null) return false;
        entity.BusinessName = dto.BusinessName;
        entity.ContactPerson = dto.ContactPerson;
        entity.Email = dto.Email;
        entity.PhoneNumber = dto.PhoneNumber;
        entity.Region = dto.Region;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<Supplier>().FindAsync(id);
        if (entity is null) return false;
        _context.Set<Supplier>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}