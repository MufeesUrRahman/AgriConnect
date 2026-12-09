namespace AgriSupplierApi.Entities;

public class Quotation
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int SupplierId { get; set; }
    public decimal Price { get; set; }
    public decimal AvailableQuantity { get; set; }
    public DateTime EstimatedDeliveryDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}