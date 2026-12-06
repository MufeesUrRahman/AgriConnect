using Microsoft.AspNetCore.Mvc;

namespace AgriConnectGateway.Controllers;

[ApiController]
[Route("api/integration")]
public class IntegrationController : ControllerBase
{
    private readonly IHttpClientFactory _clients;
    public IntegrationController(IHttpClientFactory clients) => _clients = clients;

    [HttpGet("health")]
    public async Task<IActionResult> Health()
    {
        var services = new[] { "FarmerApi", "SupplierApi", "OfficerApi", "AdminApi" };
        var results = new Dictionary<string, string>();
        foreach (var name in services)
        {
            try
            {
                var response = await _clients.CreateClient(name).GetAsync("swagger/index.html");
                results[name] = response.IsSuccessStatusCode ? "Available" : $"Responded: {(int)response.StatusCode}";
            }
            catch (HttpRequestException) { results[name] = "Unavailable"; }
        }
        return Ok(results);
    }

    [HttpGet("farmer/supply-requests")]
    public async Task<IActionResult> GetSupplyRequests()
    {
        var response = await _clients.CreateClient("FarmerApi").GetAsync("api/supply-requests");
        var content = await response.Content.ReadAsStringAsync();
        return new ContentResult { Content = content, ContentType = "application/json", StatusCode = (int)response.StatusCode };
    }

    [HttpGet("supplier/quotations")]
    public async Task<IActionResult> GetQuotations()
    {
        var response = await _clients.CreateClient("SupplierApi").GetAsync("api/quotations");
        var content = await response.Content.ReadAsStringAsync();
        return new ContentResult { Content = content, ContentType = "application/json", StatusCode = (int)response.StatusCode };
    }

    [HttpGet("officer/verifications")]
    public async Task<IActionResult> GetVerifications()
    {
        var response = await _clients.CreateClient("OfficerApi").GetAsync("api/verifications");
        var content = await response.Content.ReadAsStringAsync();
        return new ContentResult { Content = content, ContentType = "application/json", StatusCode = (int)response.StatusCode };
    }
}
