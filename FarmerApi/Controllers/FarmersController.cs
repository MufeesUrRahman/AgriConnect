using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FarmerApi.DTOs;
using FarmerApi.IServices;

namespace FarmerApi.Controllers;

[ApiController]
[Route("api/farmers")]
[Authorize]
public class FarmersController : ControllerBase
{
    private readonly IFarmerService _service;

    public FarmersController(IFarmerService service)
    {
        _service = service;
    }

    private int FarmerId =>
        int.TryParse(User.FindFirst("profileId")?.Value, out var id) ? id : 0;

    private bool IsAdmin => User.IsInRole("Admin");

    // Admin can view all profiles. Farmers must use their own profile endpoint.
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<FarmerDto>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Farmer,Admin")]
    public async Task<ActionResult<FarmerDto>> GetById(int id)
    {
        if (!IsAdmin && (FarmerId <= 0 || FarmerId != id))
            return Forbid();

        var farmer = await _service.GetByIdAsync(id);
        return farmer is null ? NotFound() : Ok(farmer);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FarmerDto>> Create(FarmerDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Farmer,Admin")]
    public async Task<IActionResult> Update(int id, FarmerDto dto)
    {
        if (!IsAdmin && (FarmerId <= 0 || FarmerId != id))
            return Forbid();

        return await _service.UpdateAsync(id, dto)
            ? NoContent()
            : NotFound();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        return await _service.DeleteAsync(id)
            ? NoContent()
            : NotFound();
    }
}
