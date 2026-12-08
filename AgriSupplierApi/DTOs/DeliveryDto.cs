namespace AgriSupplierApi.DTOs;

public class DeliveryDto
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int SupplierId { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public DateTime EstimatedDate { get; set; }
    public DateTime? DeliveredDate { get; set; }
    public string Status { get; set; } = string.Empty;
}