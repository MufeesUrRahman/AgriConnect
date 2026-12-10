using Microsoft.EntityFrameworkCore;
using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs;
using AgriSupplierApi.Entities;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Services;

public class InventoryItemService : IInventoryItemService
{
    private readonly SupplierDbContext _context;
    public InventoryItemService(SupplierDbContext context) => _context = context;

    public async Task<List<InventoryItemDto>> GetAllAsync() => await _context.Set<InventoryItem>()
        .Select(entity => new InventoryItemDto
        {
            Id = entity.Id,
            SupplierId = entity.SupplierId,
            ItemName = entity.ItemName,
            AvailableQuantity = entity.AvailableQuantity,
            UnitPrice = entity.UnitPrice,
            Unit = entity.Unit,
        }).ToListAsync();

    public async Task<InventoryItemDto?> GetByIdAsync(int id) => await _context.Set<InventoryItem>()
        .Where(entity => entity.Id == id)
        .Select(entity => new InventoryItemDto
        {
            Id = entity.Id,
            SupplierId = entity.SupplierId,
            ItemName = entity.ItemName,
            AvailableQuantity = entity.AvailableQuantity,
            UnitPrice = entity.UnitPrice,
            Unit = entity.Unit,
        }).FirstOrDefaultAsync();

    public async Task<InventoryItemDto> CreateAsync(InventoryItemDto dto)
    {
        var entity = new InventoryItem
        {
            SupplierId = dto.SupplierId,
            ItemName = dto.ItemName,
            AvailableQuantity = dto.AvailableQuantity,
            UnitPrice = dto.UnitPrice,
            Unit = dto.Unit,
        };
        _context.Set<InventoryItem>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, InventoryItemDto dto)
    {
        var entity = await _context.Set<InventoryItem>().FindAsync(id);
        if (entity is null) return false;
        entity.SupplierId = dto.SupplierId;
        entity.ItemName = dto.ItemName;
        entity.AvailableQuantity = dto.AvailableQuantity;
        entity.UnitPrice = dto.UnitPrice;
        entity.Unit = dto.Unit;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<InventoryItem>().FindAsync(id);
        if (entity is null) return false;
        _context.Set<InventoryItem>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}