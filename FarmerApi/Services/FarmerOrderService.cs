using Microsoft.EntityFrameworkCore;
using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;

namespace FarmerApi.Services;

public class FarmerOrderService : IFarmerOrderService
{
    private readonly FarmerDbContext _context;
    public FarmerOrderService(FarmerDbContext context) => _context = context;

    public async Task<List<FarmerOrderDto>> GetAllAsync() => await _context.Set<FarmerOrder>()
        .Select(entity => new FarmerOrderDto
        {
            Id = entity.Id,
            FarmerId = entity.FarmerId,
            SupplierId = entity.SupplierId,
            QuotationId = entity.QuotationId,
            ItemName = entity.ItemName,
            Quantity = entity.Quantity,
            TotalPrice = entity.TotalPrice,
            Status = entity.Status,
        }).ToListAsync();

    public async Task<FarmerOrderDto?> GetByIdAsync(int id) => await _context.Set<FarmerOrder>()
        .Where(entity => entity.Id == id)
        .Select(entity => new FarmerOrderDto
        {
            Id = entity.Id,
            FarmerId = entity.FarmerId,
            SupplierId = entity.SupplierId,
            QuotationId = entity.QuotationId,
            ItemName = entity.ItemName,
            Quantity = entity.Quantity,
            TotalPrice = entity.TotalPrice,
            Status = entity.Status,
        }).FirstOrDefaultAsync();

    public async Task<FarmerOrderDto> CreateAsync(FarmerOrderDto dto)
    {
        var entity = new FarmerOrder
        {
            FarmerId = dto.FarmerId,
            SupplierId = dto.SupplierId,
            QuotationId = dto.QuotationId,
            ItemName = dto.ItemName,
            Quantity = dto.Quantity,
            TotalPrice = dto.TotalPrice,
            Status = dto.Status,
        };
        _context.Set<FarmerOrder>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, FarmerOrderDto dto)
    {
        var entity = await _context.Set<FarmerOrder>().FindAsync(id);
        if (entity is null) return false;
        entity.FarmerId = dto.FarmerId;
        entity.SupplierId = dto.SupplierId;
        entity.QuotationId = dto.QuotationId;
        entity.ItemName = dto.ItemName;
        entity.Quantity = dto.Quantity;
        entity.TotalPrice = dto.TotalPrice;
        entity.Status = dto.Status;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<FarmerOrder>().FindAsync(id);
        if (entity is null) return false;
        _context.Set<FarmerOrder>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}
