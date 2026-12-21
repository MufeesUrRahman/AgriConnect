
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AgriSupplierApi.DTOs;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Controllers;

[ApiController]
[Route("api/quotations")]
[Authorize(Roles = "Supplier,Admin")]
public class QuotationsController : ControllerBase
{
    private readonly IQuotationService _service;

    public QuotationsController(IQuotationService service)
    {
        _service = service;
    }

    private int GetProfileId()
    {
        return int.TryParse(
            User.FindFirst("profileId")?.Value,
            out var id) ? id : 0;
    }

    [HttpGet]
    public async Task<ActionResult<List<QuotationDto>>> GetAll()
    {
        int? supplierId = User.IsInRole("Supplier")
            ? GetProfileId()
            : null;

        if (User.IsInRole("Supplier") && supplierId == 0)
            return Forbid();

        return Ok(await _service.GetAllAsync(supplierId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<QuotationDto>> GetById(int id)
    {
        int? supplierId = User.IsInRole("Supplier")
            ? GetProfileId()
            : null;

        if (User.IsInRole("Supplier") && supplierId == 0)
            return Forbid();

        var item = await _service.GetByIdAsync(id, supplierId);

        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<QuotationDto>> Create(
        QuotationDto dto)
    {
        bool isAdmin = User.IsInRole("Admin");
        int supplierId = GetProfileId();

        if (!isAdmin && supplierId <= 0)
            return Forbid();

        var created = await _service.CreateAsync(
            dto, supplierId, isAdmin);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        QuotationDto dto)
    {
        bool isAdmin = User.IsInRole("Admin");
        int supplierId = GetProfileId();

        if (!isAdmin && supplierId <= 0)
            return Forbid();

        bool updated = await _service.UpdateAsync(
            id, dto, supplierId, isAdmin);

        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool isAdmin = User.IsInRole("Admin");
        int supplierId = GetProfileId();

        if (!isAdmin && supplierId <= 0)
            return Forbid();

        bool deleted = await _service.DeleteAsync(
            id, supplierId, isAdmin);

        return deleted ? NoContent() : NotFound();
    }
}
