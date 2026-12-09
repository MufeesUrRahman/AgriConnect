using AgriSupplierApi.DTOs;

namespace AgriSupplierApi.IServices;

public interface IDeliveryService
{
    Task<List<DeliveryDto>> GetAllAsync();
    Task<DeliveryDto?> GetByIdAsync(int id);
    Task<DeliveryDto> CreateAsync(DeliveryDto dto);
    Task<bool> UpdateAsync(int id, DeliveryDto dto);
    Task<bool> DeleteAsync(int id);
}