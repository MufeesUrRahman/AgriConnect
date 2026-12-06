using Microsoft.AspNetCore.Mvc;
using AdminApi.DTOs;
using AdminApi.IServices;

namespace AdminApi.Controllers;

[ApiController]
[Route("api/users")]
public class PlatformUsersController : ControllerBase
{
    private readonly IPlatformUserService _service;
    public PlatformUsersController(IPlatformUserService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<PlatformUserDto>>> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlatformUserDto>> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<PlatformUserDto>> Create(PlatformUserDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PlatformUserDto dto) =>
        await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();
}