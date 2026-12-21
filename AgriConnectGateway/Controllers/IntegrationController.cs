
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AgriConnectGateway.Controllers;

[ApiController]
[Route("api/integration")]
public class IntegrationController : ControllerBase
{
    private readonly IHttpClientFactory _clients;

    public IntegrationController(IHttpClientFactory clients)
    {
        _clients = clients;
    }

    // Public health check
    [AllowAnonymous]
    [HttpGet("health")]
    public async Task<IActionResult> Health()
    {
        var services = new[]
        {
            "FarmerApi",
            "SupplierApi",
            "OfficerApi",
            "AdminApi"
        };

        var results = new Dictionary<string, string>();

        foreach (var name in services)
        {
            try
            {
                var response = await _clients
                    .CreateClient(name)
                    .GetAsync("swagger/index.html");

                results[name] = response.IsSuccessStatusCode
                    ? "Available"
                    : $"Responded: {(int)response.StatusCode}";
            }
            catch (HttpRequestException)
            {
                results[name] = "Unavailable";
            }
        }

        return Ok(results);
    }

    // Farmer access
    [Authorize(Roles = "Farmer")]
    [HttpGet("farmer/supply-requests")]
    public Task<IActionResult> GetSupplyRequests()
    {
        return ForwardGetAsync(
            "FarmerApi",
            "api/supply-requests");
    }

    // Supplier access
    [Authorize(Roles = "Supplier")]
    [HttpGet("supplier/quotations")]
    public Task<IActionResult> GetQuotations()
    {
        return ForwardGetAsync(
            "SupplierApi",
            "api/quotations");
    }

    // Officer access
    [Authorize(Roles = "Officer")]
    [HttpGet("officer/verifications")]
    public Task<IActionResult> GetVerifications()
    {
        return ForwardGetAsync(
            "OfficerApi",
            "api/verifications");
    }

    // Forward the authenticated user's JWT to the downstream API
    private async Task<IActionResult> ForwardGetAsync(
        string clientName,
        string endpoint)
    {
        var client = _clients.CreateClient(clientName);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            endpoint);

        var token = Request.Headers["Authorization"].ToString();

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.TryAddWithoutValidation(
                "Authorization",
                token);
        }

        using var response = await client.SendAsync(request);

        var content = await response.Content.ReadAsStringAsync();

        return new ContentResult
        {
            Content = content,
            ContentType = "application/json",
            StatusCode = (int)response.StatusCode
        };
    }
}
