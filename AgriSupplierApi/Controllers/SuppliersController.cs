using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgriSupplierApi.DTOs;
using AgriSupplierApi.IServices;

namespace AgriSupplierApi.Controllers;

[ApiController]
[Route("api/suppliers")]
[Authorize(Roles = "Supplier,Admin")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _service;
    public SuppliersController(ISupplierService service) => _service = service;

    private int ProfileId => int.TryParse(User.FindFirst("profileId")?.Value, out var id) ? id : 0;
    private bool IsAdmin => User.IsInRole("Admin");

    [HttpGet]
    public async Task<ActionResult<List<SupplierDto>>> GetAll()
    {
        if (!IsAdmin) return Forbid();
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplierDto>> GetById(int id)
    {
        if (!IsAdmin && (ProfileId <= 0 || ProfileId != id)) return Forbid();
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SupplierDto>> Create(SupplierDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SupplierDto dto)
    {
        if (!IsAdmin && (ProfileId <= 0 || ProfileId != id)) return Forbid();
        return await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();
}
