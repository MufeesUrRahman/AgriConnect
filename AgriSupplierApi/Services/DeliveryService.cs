
using Microsoft.EntityFrameworkCore;
using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs;
using AgriSupplierApi.Entities;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Services;

public class DeliveryService : IDeliveryService
{
    private readonly SupplierDbContext _context;

    public DeliveryService(SupplierDbContext context)
    {
        _context = context;
    }

    public async Task<List<DeliveryDto>> GetAllAsync(int? supplierId)
    {
        var query = _context.Set<Delivery>().AsQueryable();

        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId.Value);

        return await query.Select(entity => new DeliveryDto
        {
            Id = entity.Id,
            OrderId = entity.OrderId,
            SupplierId = entity.SupplierId,
            DeliveryAddress = entity.DeliveryAddress,
            EstimatedDate = entity.EstimatedDate,
            DeliveredDate = entity.DeliveredDate,
            Status = entity.Status
        }).ToListAsync();
    }

    public async Task<DeliveryDto?> GetByIdAsync(
        int id,
        int? supplierId)
    {
        var query = _context.Set<Delivery>()
            .Where(x => x.Id == id);

        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId.Value);

        return await query.Select(entity => new DeliveryDto
        {
            Id = entity.Id,
            OrderId = entity.OrderId,
            SupplierId = entity.SupplierId,
            DeliveryAddress = entity.DeliveryAddress,
            EstimatedDate = entity.EstimatedDate,
            DeliveredDate = entity.DeliveredDate,
            Status = entity.Status
        }).FirstOrDefaultAsync();
    }

    public async Task<DeliveryDto> CreateAsync(
        DeliveryDto dto,
        int supplierId,
        bool isAdmin)
    {
        var entity = new Delivery
        {
            OrderId = dto.OrderId,
            SupplierId = isAdmin ? dto.SupplierId : supplierId,
            DeliveryAddress = dto.DeliveryAddress,
            EstimatedDate = dto.EstimatedDate,
            DeliveredDate = dto.DeliveredDate,
            Status = dto.Status
        };

        _context.Set<Delivery>().Add(entity);
        await _context.SaveChangesAsync();

        dto.Id = entity.Id;
        dto.SupplierId = entity.SupplierId;

        return dto;
    }

    public async Task<bool> UpdateAsync(
        int id,
        DeliveryDto dto,
        int supplierId,
        bool isAdmin)
    {
        var entity = await _context.Set<Delivery>().FindAsync(id);

        if (entity is null)
            return false;

        if (!isAdmin && entity.SupplierId != supplierId)
            return false;

        entity.OrderId = dto.OrderId;
        entity.SupplierId = isAdmin ? dto.SupplierId : supplierId;
        entity.DeliveryAddress = dto.DeliveryAddress;
        entity.EstimatedDate = dto.EstimatedDate;
        entity.DeliveredDate = dto.DeliveredDate;
        entity.Status = dto.Status;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        int supplierId,
        bool isAdmin)
    {
        var entity = await _context.Set<Delivery>().FindAsync(id);

        if (entity is null)
            return false;

        if (!isAdmin && entity.SupplierId != supplierId)
            return false;

        _context.Set<Delivery>().Remove(entity);
        await _context.SaveChangesAsync();

        return true;
    }
}
