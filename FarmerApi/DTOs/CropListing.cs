namespace FarmerApi.Entities;

public class CropListing
{
    public int Id { get; set; }
    public int FarmerId { get; set; }
    public string CropName { get; set; } = string.Empty;
    public decimal QuantityKg { get; set; }
    public decimal PricePerKg { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
