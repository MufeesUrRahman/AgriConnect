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
    private static SupplyRequestDto Map(SupplyRequest x) => new()
    { Id=x.Id, FarmerId=x.FarmerId, ItemName=x.ItemName, Quantity=x.Quantity, DeliveryLocation=x.DeliveryLocation, PreferredDate=x.PreferredDate, Status=x.Status };
    public async Task<List<SupplyRequestDto>> GetAllAsync(int farmerId) =>
        await _context.Set<SupplyRequest>().Where(x=>x.FarmerId==farmerId).Select(x=>new SupplyRequestDto
        { Id=x.Id, FarmerId=x.FarmerId, ItemName=x.ItemName, Quantity=x.Quantity, DeliveryLocation=x.DeliveryLocation, PreferredDate=x.PreferredDate, Status=x.Status }).ToListAsync();
    public async Task<SupplyRequestDto?> GetByIdAsync(int id,int farmerId)
    { var x=await _context.Set<SupplyRequest>().FirstOrDefaultAsync(x=>x.Id==id&&x.FarmerId==farmerId); return x is null?null:Map(x); }
    public async Task<SupplyRequestDto> CreateAsync(SupplyRequestDto dto,int farmerId)
    { var x=new SupplyRequest { FarmerId=farmerId, ItemName=dto.ItemName, Quantity=dto.Quantity, DeliveryLocation=dto.DeliveryLocation, PreferredDate=dto.PreferredDate, Status=string.IsNullOrWhiteSpace(dto.Status)?"Pending":dto.Status }; _context.Add(x); await _context.SaveChangesAsync(); return Map(x); }
    public async Task<bool> UpdateAsync(int id,SupplyRequestDto dto,int farmerId)
    { var x=await _context.Set<SupplyRequest>().FirstOrDefaultAsync(x=>x.Id==id&&x.FarmerId==farmerId); if(x is null)return false; x.ItemName=dto.ItemName; x.Quantity=dto.Quantity; x.DeliveryLocation=dto.DeliveryLocation; x.PreferredDate=dto.PreferredDate; await _context.SaveChangesAsync(); return true; }
    public async Task<bool> DeleteAsync(int id,int farmerId)
    { var x=await _context.Set<SupplyRequest>().FirstOrDefaultAsync(x=>x.Id==id&&x.FarmerId==farmerId); if(x is null)return false; _context.Remove(x); await _context.SaveChangesAsync(); return true; }
}
