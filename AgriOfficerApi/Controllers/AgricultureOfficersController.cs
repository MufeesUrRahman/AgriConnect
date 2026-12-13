using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using AgriOfficerApi.DTOs; using AgriOfficerApi.IServices;
namespace AgriOfficerApi.Controllers;
[ApiController][Route("api/officers")][Authorize(Roles="Officer,Admin")]
public class AgricultureOfficersController:ControllerBase
{
 private readonly IAgricultureOfficerService _service; public AgricultureOfficersController(IAgricultureOfficerService service)=>_service=service;
 private int ProfileId=>int.TryParse(User.FindFirst("profileId")?.Value,out var id)?id:0; private bool IsAdmin=>User.IsInRole("Admin");
 [HttpGet] public async Task<ActionResult<List<OfficerDto>>> GetAll(){if(!IsAdmin)return Forbid();return Ok(await _service.GetAllAsync());}
 [HttpGet("{id:int}")] public async Task<ActionResult<OfficerDto>> GetById(int id){if(!IsAdmin&&(ProfileId<=0||id!=ProfileId))return Forbid();var x=await _service.GetByIdAsync(id);return x is null?NotFound():Ok(x);}
 [HttpPost][Authorize(Roles="Admin")] public async Task<ActionResult<OfficerDto>> Create(OfficerDto dto){var x=await _service.CreateAsync(dto);return CreatedAtAction(nameof(GetById),new{id=x.Id},x);}
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,OfficerDto dto){if(!IsAdmin&&(ProfileId<=0||id!=ProfileId))return Forbid();return await _service.UpdateAsync(id,dto)?NoContent():NotFound();}
 [HttpDelete("{id:int}")][Authorize(Roles="Admin")] public async Task<IActionResult> Delete(int id)=>await _service.DeleteAsync(id)?NoContent():NotFound();
}
