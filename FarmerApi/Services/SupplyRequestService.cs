using Microsoft.EntityFrameworkCore;
using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;

namespace FarmerApi.Services;

public class SupplyRequestService : ISupplyRequestService
{
    private readonly FarmerDbContext _context;
    public SupplyRequestService(FarmerDbContext context) => _context = context;

    public async Task<List<SupplyRequestDto>> GetAllAsync() => await _context.Set<SupplyRequest>()
        .Select(entity => new SupplyRequestDto
        {
            Id = entity.Id,
            FarmerId = entity.FarmerId,
            ItemName = entity.ItemName,
            Quantity = entity.Quantity,
            DeliveryLocation = entity.DeliveryLocation,
            PreferredDate = entity.PreferredDate,
            Status = entity.Status,
        }).ToListAsync();

    public async Task<SupplyRequestDto?> GetByIdAsync(int id) => await _context.Set<SupplyRequest>()
        .Where(entity => entity.Id == id)
        .Select(entity => new SupplyRequestDto
        {
            Id = entity.Id,
            FarmerId = entity.FarmerId,
            ItemName = entity.ItemName,
            Quantity = entity.Quantity,
            DeliveryLocation = entity.DeliveryLocation,
            PreferredDate = entity.PreferredDate,
            Status = entity.Status,
        }).FirstOrDefaultAsync();

    public async Task<SupplyRequestDto> CreateAsync(SupplyRequestDto dto)
    {
        var entity = new SupplyRequest
        {
            FarmerId = dto.FarmerId,
            ItemName = dto.ItemName,
            Quantity = dto.Quantity,
            DeliveryLocation = dto.DeliveryLocation,
            PreferredDate = dto.PreferredDate,
            Status = dto.Status,
        };
        _context.Set<SupplyRequest>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, SupplyRequestDto dto)
    {
        var entity = await _context.Set<SupplyRequest>().FindAsync(id);
        if (entity is null) return false;
        entity.FarmerId = dto.FarmerId;
        entity.ItemName = dto.ItemName;
        entity.Quantity = dto.Quantity;
        entity.DeliveryLocation = dto.DeliveryLocation;
        entity.PreferredDate = dto.PreferredDate;
        entity.Status = dto.Status;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<SupplyRequest>().FindAsync(id);
        if (entity is null) return false;
        _context.Set<SupplyRequest>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
