using AgriSupplierApi.DTOs;

namespace AgriSupplierApi.IServices;

public interface IInventoryItemService
{
    Task<List<InventoryItemDto>> GetAllAsync();
    Task<InventoryItemDto?> GetByIdAsync(int id);
    Task<InventoryItemDto> CreateAsync(InventoryItemDto dto);
    Task<bool> UpdateAsync(int id, InventoryItemDto dto);
    Task<bool> DeleteAsync(int id);
}