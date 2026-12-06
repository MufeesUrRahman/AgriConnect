using Microsoft.AspNetCore.Mvc;
using FarmerApi.DTOs;
using FarmerApi.IServices;

namespace FarmerApi.Controllers;

[ApiController]
[Route("api/farmer-orders")]
public class FarmerOrdersController : ControllerBase
{
    private readonly IFarmerOrderService _service;
    public FarmerOrdersController(IFarmerOrderService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<FarmerOrderDto>>> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<FarmerOrderDto>> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<FarmerOrderDto>> Create(FarmerOrderDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, FarmerOrderDto dto) =>
        await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();
}
