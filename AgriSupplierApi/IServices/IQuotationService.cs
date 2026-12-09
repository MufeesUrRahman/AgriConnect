using AgriSupplierApi.DTOs;

namespace AgriSupplierApi.IServices;

public interface IQuotationService
{
    Task<List<QuotationDto>> GetAllAsync();
    Task<QuotationDto?> GetByIdAsync(int id);
    Task<QuotationDto> CreateAsync(QuotationDto dto);
    Task<bool> UpdateAsync(int id, QuotationDto dto);
    Task<bool> DeleteAsync(int id);
}