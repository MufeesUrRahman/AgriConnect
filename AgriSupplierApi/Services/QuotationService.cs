
using Microsoft.EntityFrameworkCore;
using AgriSupplierApi.Data;
using AgriSupplierApi.DTOs;
using AgriSupplierApi.Entities;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Services;

public class QuotationService : IQuotationService
{
    private readonly SupplierDbContext _context;

    public QuotationService(SupplierDbContext context)
    {
        _context = context;
    }

    public async Task<List<QuotationDto>> GetAllAsync(int? supplierId)
    {
        var query = _context.Set<Quotation>().AsQueryable();

        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId.Value);

        return await query.Select(entity => new QuotationDto
        {
            Id = entity.Id,
            SupplyRequestId = entity.SupplyRequestId,
            SupplierId = entity.SupplierId,
            Price = entity.Price,
            AvailableQuantity = entity.AvailableQuantity,
            EstimatedDeliveryDate = entity.EstimatedDeliveryDate,
            Notes = entity.Notes,
            Status = entity.Status
        }).ToListAsync();
    }

    public async Task<QuotationDto?> GetByIdAsync(
        int id,
        int? supplierId)
    {
        var query = _context.Set<Quotation>()
            .Where(x => x.Id == id);

        if (supplierId.HasValue)
            query = query.Where(x => x.SupplierId == supplierId.Value);

        return await query.Select(entity => new QuotationDto
        {
            Id = entity.Id,
            SupplyRequestId = entity.SupplyRequestId,
            SupplierId = entity.SupplierId,
            Price = entity.Price,
            AvailableQuantity = entity.AvailableQuantity,
            EstimatedDeliveryDate = entity.EstimatedDeliveryDate,
            Notes = entity.Notes,
            Status = entity.Status
        }).FirstOrDefaultAsync();
    }

    public async Task<QuotationDto> CreateAsync(
        QuotationDto dto,
        int supplierId,
        bool isAdmin)
    {
        var entity = new Quotation
        {
            SupplyRequestId = dto.SupplyRequestId,
            SupplierId = isAdmin ? dto.SupplierId : supplierId,
            Price = dto.Price,
            AvailableQuantity = dto.AvailableQuantity,
            EstimatedDeliveryDate = dto.EstimatedDeliveryDate,
            Notes = dto.Notes,
            Status = dto.Status
        };

        _context.Set<Quotation>().Add(entity);
        await _context.SaveChangesAsync();

        dto.Id = entity.Id;
        dto.SupplierId = entity.SupplierId;

        return dto;
    }

    public async Task<bool> UpdateAsync(
        int id,
        QuotationDto dto,
        int supplierId,
        bool isAdmin)
    {
        var entity = await _context.Set<Quotation>().FindAsync(id);

        if (entity is null)
            return false;

        if (!isAdmin && entity.SupplierId != supplierId)
            return false;

        entity.SupplyRequestId = dto.SupplyRequestId;
        entity.SupplierId = isAdmin ? dto.SupplierId : supplierId;
        entity.Price = dto.Price;
        entity.AvailableQuantity = dto.AvailableQuantity;
        entity.EstimatedDeliveryDate = dto.EstimatedDeliveryDate;
        entity.Notes = dto.Notes;
        entity.Status = dto.Status;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        int supplierId,
        bool isAdmin)
    {
        var entity = await _context.Set<Quotation>().FindAsync(id);

        if (entity is null)
            return false;

        if (!isAdmin && entity.SupplierId != supplierId)
            return false;

        _context.Set<Quotation>().Remove(entity);
        await _context.SaveChangesAsync();

        return true;
    }
}
