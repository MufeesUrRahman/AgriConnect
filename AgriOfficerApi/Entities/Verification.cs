namespace AgriOfficerApi.Entities;

public class Verification
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int OfficerId { get; set; }
    public string Decision { get; set; } = string.Empty;
    public string ComplianceNotes { get; set; } = string.Empty;
    public DateTime ReviewedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}