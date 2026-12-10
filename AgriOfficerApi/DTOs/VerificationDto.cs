namespace AgriOfficerApi.DTOs;

public class VerificationDto
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int OfficerId { get; set; }
    public string Decision { get; set; } = string.Empty;
    public string ComplianceNotes { get; set; } = string.Empty;
    public DateTime ReviewedAt { get; set; }
}