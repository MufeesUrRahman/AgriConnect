
using AgriSupplierApi.DTOs;

namespace AgriSupplierApi.IServices;

public interface IDeliveryService
{
    Task<List<DeliveryDto>> GetAllAsync(int? supplierId);
    Task<DeliveryDto?> GetByIdAsync(int id, int? supplierId);

    Task<DeliveryDto> CreateAsync(
        DeliveryDto dto,
        int supplierId,
        bool isAdmin);

    Task<bool> UpdateAsync(
        int id,
        DeliveryDto dto,
        int supplierId,
        bool isAdmin);

    Task<bool> DeleteAsync(
        int id,
        int supplierId,
        bool isAdmin);
}
