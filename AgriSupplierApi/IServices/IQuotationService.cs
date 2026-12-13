
using AgriSupplierApi.DTOs;

namespace AgriSupplierApi.IServices;

public interface IQuotationService
{
    Task<List<QuotationDto>> GetAllAsync(int? supplierId);
    Task<QuotationDto?> GetByIdAsync(int id, int? supplierId);

    Task<QuotationDto> CreateAsync(
        QuotationDto dto,
        int supplierId,
        bool isAdmin);

    Task<bool> UpdateAsync(
        int id,
        QuotationDto dto,
        int supplierId,
        bool isAdmin);

    Task<bool> DeleteAsync(
        int id,
        int supplierId,
        bool isAdmin);
}
