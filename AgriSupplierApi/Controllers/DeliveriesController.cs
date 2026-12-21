
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AgriSupplierApi.DTOs;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Controllers;

[ApiController]
[Route("api/deliveries")]
[Authorize(Roles = "Supplier,Admin")]
public class DeliveriesController : ControllerBase
{
    private readonly IDeliveryService _service;

    public DeliveriesController(IDeliveryService service)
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
    public async Task<ActionResult<List<DeliveryDto>>> GetAll()
    {
        bool isAdmin = User.IsInRole("Admin");
        int? supplierId = isAdmin ? null : GetProfileId();

        if (!isAdmin && (!supplierId.HasValue || supplierId <= 0))
            return Forbid();

        return Ok(await _service.GetAllAsync(supplierId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DeliveryDto>> GetById(int id)
    {
        bool isAdmin = User.IsInRole("Admin");
        int? supplierId = isAdmin ? null : GetProfileId();

        if (!isAdmin && (!supplierId.HasValue || supplierId <= 0))
            return Forbid();

        var item = await _service.GetByIdAsync(id, supplierId);

        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<DeliveryDto>> Create(DeliveryDto dto)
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
    public async Task<IActionResult> Update(int id, DeliveryDto dto)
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
