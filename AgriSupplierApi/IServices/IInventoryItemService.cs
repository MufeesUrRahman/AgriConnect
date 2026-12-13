
using AgriSupplierApi.DTOs;

namespace AgriSupplierApi.IServices;

public interface IInventoryItemService
{
    Task<List<InventoryItemDto>> GetAllAsync(int? supplierId);
    Task<InventoryItemDto?> GetByIdAsync(int id, int? supplierId);

    Task<InventoryItemDto> CreateAsync(
        InventoryItemDto dto,
        int supplierId,
        bool isAdmin);

    Task<bool> UpdateAsync(
        int id,
        InventoryItemDto dto,
        int supplierId,
        bool isAdmin);

    Task<bool> DeleteAsync(
        int id,
        int supplierId,
        bool isAdmin);
}
