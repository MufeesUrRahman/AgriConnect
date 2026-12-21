using Microsoft.EntityFrameworkCore;
using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;

namespace FarmerApi.Services;

public class CropListingService : ICropListingService
{
    private readonly FarmerDbContext _context;
    public CropListingService(FarmerDbContext context) => _context = context;

    public async Task<List<CropListingDto>> GetAllAsync() => await _context.Set<CropListing>()
        .Select(entity => new CropListingDto
        {
            Id = entity.Id,
            FarmerId = entity.FarmerId,
            CropName = entity.CropName,
            QuantityKg = entity.QuantityKg,
            PricePerKg = entity.PricePerKg,
            Location = entity.Location,
            Description = entity.Description,
        }).ToListAsync();

    public async Task<CropListingDto?> GetByIdAsync(int id) => await _context.Set<CropListing>()
        .Where(entity => entity.Id == id)
        .Select(entity => new CropListingDto
        {
            Id = entity.Id,
            FarmerId = entity.FarmerId,
            CropName = entity.CropName,
            QuantityKg = entity.QuantityKg,
            PricePerKg = entity.PricePerKg,
            Location = entity.Location,
            Description = entity.Description,
        }).FirstOrDefaultAsync();

    public async Task<CropListingDto> CreateAsync(CropListingDto dto, int farmerId)
    {
        var entity = new CropListing
        {
            FarmerId = farmerId,
            CropName = dto.CropName,
            QuantityKg = dto.QuantityKg,
            PricePerKg = dto.PricePerKg,
            Location = dto.Location,
            Description = dto.Description,
        };
        _context.Set<CropListing>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, CropListingDto dto, int farmerId)
    {
        var entity = await _context.Set<CropListing>().FirstOrDefaultAsync(x => x.Id == id && x.FarmerId == farmerId);
        if (entity is null) return false;
        entity.CropName = dto.CropName;
        entity.QuantityKg = dto.QuantityKg;
        entity.PricePerKg = dto.PricePerKg;
        entity.Location = dto.Location;
        entity.Description = dto.Description;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, int farmerId)
    {
        var entity = await _context.Set<CropListing>().FirstOrDefaultAsync(x => x.Id == id && x.FarmerId == farmerId);
        if (entity is null) return false;
        _context.Set<CropListing>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}