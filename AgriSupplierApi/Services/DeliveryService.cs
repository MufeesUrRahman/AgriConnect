using Microsoft.EntityFrameworkCore;
using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs;
using AgriSupplierApi.Entities;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Services;

public class DeliveryService : IDeliveryService
{
    private readonly SupplierDbContext _context;
    public DeliveryService(SupplierDbContext context) => _context = context;

    public async Task<List<DeliveryDto>> GetAllAsync() => await _context.Set<Delivery>()
        .Select(entity => new DeliveryDto
        {
            Id = entity.Id,
            OrderId = entity.OrderId,
            SupplierId = entity.SupplierId,
            DeliveryAddress = entity.DeliveryAddress,
            EstimatedDate = entity.EstimatedDate,
            DeliveredDate = entity.DeliveredDate,
            Status = entity.Status,
        }).ToListAsync();

    public async Task<DeliveryDto?> GetByIdAsync(int id) => await _context.Set<Delivery>()
        .Where(entity => entity.Id == id)
        .Select(entity => new DeliveryDto
        {
            Id = entity.Id,
            OrderId = entity.OrderId,
            SupplierId = entity.SupplierId,
            DeliveryAddress = entity.DeliveryAddress,
            EstimatedDate = entity.EstimatedDate,
            DeliveredDate = entity.DeliveredDate,
            Status = entity.Status,
        }).FirstOrDefaultAsync();

    public async Task<DeliveryDto> CreateAsync(DeliveryDto dto)
    {
        var entity = new Delivery
        {
            OrderId = dto.OrderId,
            SupplierId = dto.SupplierId,
            DeliveryAddress = dto.DeliveryAddress,
            EstimatedDate = dto.EstimatedDate,
            DeliveredDate = dto.DeliveredDate,
            Status = dto.Status,
        };
        _context.Set<Delivery>().Add(entity);
        await _context.SaveChangesAsync();
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, DeliveryDto dto)
    {
        var entity = await _context.Set<Delivery>().FindAsync(id);
        if (entity is null) return false;
        entity.OrderId = dto.OrderId;
        entity.SupplierId = dto.SupplierId;
        entity.DeliveryAddress = dto.DeliveryAddress;
        entity.EstimatedDate = dto.EstimatedDate;
        entity.DeliveredDate = dto.DeliveredDate;
        entity.Status = dto.Status;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Set<Delivery>().FindAsync(id);
        if (entity is null) return false;
        _context.Set<Delivery>().Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }
}