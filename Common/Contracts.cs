using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Shared.Contracts;

// ---- Authentication ----
public class LoginDto
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}

public record AuthResponseDto(string Token, int UserId, string Name, string Role, DateTime ExpiresAt);

// ---- Cross-service contracts (the "public API" between services) ----
public record UserSummaryContract(int Id, string Name, string Email, string Role, bool IsActive, string? Location);

public record SupplyRequestContract(
    int Id, int FarmerId, string FarmerName, string ItemName, int Quantity,
    string DeliveryLocation, DateTime PreferredDate, string Status,
    string? OfficerRemarks, DateTime CreatedAt);

public record QuotationContract(
    int Id, int SupplyRequestId, int SupplierId, string SupplierName,
    decimal UnitPrice, int StockQuantity, DateTime EstimatedDeliveryDate,
    string Status, string? Notes);

public record DeliveryContract(
    int Id, int QuotationId, int SupplyRequestId, int FarmerId,
    string DeliveryLocation, string Status, DateTime UpdatedAt);

public record StatusUpdateContract(string Status, string? Remarks);

public record AcceptQuotationContract(int SupplyRequestId, int FarmerId, string DeliveryLocation);

public record SetActiveContract(bool IsActive);

public record StatsContract(string Service, Dictionary<string, decimal> Counts);