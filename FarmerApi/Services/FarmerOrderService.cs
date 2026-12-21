using Microsoft.EntityFrameworkCore;
using FarmerApi.Data; using FarmerApi.DTOs; using FarmerApi.Entities; using FarmerApi.IServices;
namespace FarmerApi.Services;
public class FarmerOrderService : IFarmerOrderService
{
 private readonly FarmerDbContext _context; public FarmerOrderService(FarmerDbContext context)=>_context=context;
 private static FarmerOrderDto Map(FarmerOrder x)=>new(){Id=x.Id,FarmerId=x.FarmerId,SupplierId=x.SupplierId,QuotationId=x.QuotationId,ItemName=x.ItemName,Quantity=x.Quantity,TotalPrice=x.TotalPrice,Status=x.Status};
 public async Task<List<FarmerOrderDto>> GetAllAsync(int farmerId)=>await _context.Set<FarmerOrder>().Where(x=>x.FarmerId==farmerId).Select(x=>new FarmerOrderDto{Id=x.Id,FarmerId=x.FarmerId,SupplierId=x.SupplierId,QuotationId=x.QuotationId,ItemName=x.ItemName,Quantity=x.Quantity,TotalPrice=x.TotalPrice,Status=x.Status}).ToListAsync();
 public async Task<FarmerOrderDto?> GetByIdAsync(int id,int farmerId){var x=await _context.Set<FarmerOrder>().FirstOrDefaultAsync(x=>x.Id==id&&x.FarmerId==farmerId);return x is null?null:Map(x);}
 public async Task<FarmerOrderDto> CreateAsync(FarmerOrderDto dto,int farmerId){var x=new FarmerOrder{FarmerId=farmerId,SupplierId=dto.SupplierId,QuotationId=dto.QuotationId,ItemName=dto.ItemName,Quantity=dto.Quantity,TotalPrice=dto.TotalPrice,Status=string.IsNullOrWhiteSpace(dto.Status)?"Pending":dto.Status};_context.Add(x);await _context.SaveChangesAsync();return Map(x);}
 public async Task<bool> UpdateAsync(int id,FarmerOrderDto dto,int farmerId){var x=await _context.Set<FarmerOrder>().FirstOrDefaultAsync(x=>x.Id==id&&x.FarmerId==farmerId);if(x is null)return false;x.Status=dto.Status;await _context.SaveChangesAsync();return true;}
 public async Task<bool> DeleteAsync(int id,int farmerId){var x=await _context.Set<FarmerOrder>().FirstOrDefaultAsync(x=>x.Id==id&&x.FarmerId==farmerId);if(x is null)return false;_context.Remove(x);await _context.SaveChangesAsync();return true;}
}
