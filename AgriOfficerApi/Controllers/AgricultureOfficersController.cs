using Microsoft.AspNetCore.Mvc;
using AgriOfficerApi.DTOs;
using AgriOfficerApi.IServices;

namespace AgriOfficerApi.Controllers;

[ApiController]
[Route("api/officers")]
public class AgricultureOfficersController : ControllerBase
{
    private readonly IAgricultureOfficerService _service;
    public AgricultureOfficersController(IAgricultureOfficerService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<OfficerDto>>> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OfficerDto>> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<OfficerDto>> Create(OfficerDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, OfficerDto dto) =>
        await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();
}