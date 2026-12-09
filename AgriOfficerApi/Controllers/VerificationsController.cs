using Microsoft.AspNetCore.Mvc;
using AgriOfficerApi.DTOs;
using AgriOfficerApi.IServices;

namespace AgriOfficerApi.Controllers;

[ApiController]
[Route("api/verifications")]
public class VerificationsController : ControllerBase
{
    private readonly IVerificationService _service;
    public VerificationsController(IVerificationService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<VerificationDto>>> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VerificationDto>> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<VerificationDto>> Create(VerificationDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, VerificationDto dto) =>
        await _service.UpdateAsync(id, dto) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();
}