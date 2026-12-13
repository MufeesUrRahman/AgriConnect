
using Microsoft.EntityFrameworkCore;
using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs;
using AgriSupplierApi.Entities;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Services;

public class InventoryItemService : IInventoryItemService
{
    private readonly SupplierDbContext _context;

    public InventoryItemService(SupplierDbContext context)
    {
        _context = context;
    }

    public async Task<List<InventoryItemDto>> GetAllAsync(int? supplierId)
    {
        var query = _context.Set<InventoryItem>().AsQueryable();

        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId.Value);

        return await query.Select(entity => new InventoryItemDto
        {
            Id = entity.Id,
            SupplierId = entity.SupplierId,
            ItemName = entity.ItemName,
            AvailableQuantity = entity.AvailableQuantity,
            UnitPrice = entity.UnitPrice,
            Unit = entity.Unit
        }).ToListAsync();
    }

    public async Task<InventoryItemDto?> GetByIdAsync(
        int id,
        int? supplierId)
    {
        var query = _context.Set<InventoryItem>()
            .Where(x => x.Id == id);

        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId.Value);

        return await query.Select(entity => new InventoryItemDto
        {
            Id = entity.Id,
            SupplierId = entity.SupplierId,
            ItemName = entity.ItemName,
            AvailableQuantity = entity.AvailableQuantity,
            UnitPrice = entity.UnitPrice,
            Unit = entity.Unit
        }).FirstOrDefaultAsync();
    }

    public async Task<InventoryItemDto> CreateAsync(
        InventoryItemDto dto,
        int supplierId,
        bool isAdmin)
    {
        var entity = new InventoryItem
        {
            SupplierId = isAdmin ? dto.SupplierId : supplierId,
            ItemName = dto.ItemName,
            AvailableQuantity = dto.AvailableQuantity,
            UnitPrice = dto.UnitPrice,
            Unit = dto.Unit
        };

        _context.Set<InventoryItem>().Add(entity);
        await _context.SaveChangesAsync();

        dto.Id = entity.Id;
        dto.SupplierId = entity.SupplierId;

        return dto;
    }

    public async Task<bool> UpdateAsync(
        int id,
        InventoryItemDto dto,
        int supplierId,
        bool isAdmin)
    {
        var entity = await _context.Set<InventoryItem>().FindAsync(id);

        if (entity is null)
            return false;

        if (!isAdmin && entity.SupplierId != supplierId)
            return false;

        entity.SupplierId = isAdmin ? dto.SupplierId : supplierId;
        entity.ItemName = dto.ItemName;
        entity.AvailableQuantity = dto.AvailableQuantity;
        entity.UnitPrice = dto.UnitPrice;
        entity.Unit = dto.Unit;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        int supplierId,
        bool isAdmin)
    {
        var entity = await _context.Set<InventoryItem>().FindAsync(id);

        if (entity is null)
            return false;

        if (!isAdmin && entity.SupplierId != supplierId)
            return false;

        _context.Set<InventoryItem>().Remove(entity);
        await _context.SaveChangesAsync();

        return true;
    }
}
