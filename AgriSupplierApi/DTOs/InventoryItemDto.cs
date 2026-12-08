namespace AgriSupplierApi.DTOs;

public class InventoryItemDto
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal AvailableQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string Unit { get; set; } = string.Empty;
}