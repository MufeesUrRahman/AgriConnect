using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using FarmerApi.DTOs; using FarmerApi.IServices;
namespace FarmerApi.Controllers;
[ApiController][Route("api/farmers")][Authorize(Roles="Farmer")]
public class FarmersController:ControllerBase
{
 private readonly IFarmerService _service; public FarmersController(IFarmerService service)=>_service=service;
 private int FarmerId=>int.TryParse(User.FindFirst("profileId")?.Value,out var id)?id:0;
 [HttpGet] public IActionResult GetAll()=>Forbid();
 [HttpGet("{id:int}")] public async Task<ActionResult<FarmerDto>> GetById(int id){if(FarmerId<=0)return Forbid();if(id!=FarmerId)return Forbid();var x=await _service.GetByIdAsync(id);return x is null?NotFound():Ok(x);}
 [HttpPost] public IActionResult Create(FarmerDto dto)=>Forbid();
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,FarmerDto dto){if(FarmerId<=0||id!=FarmerId)return Forbid();return await _service.UpdateAsync(id,dto)?NoContent():NotFound();}
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id){if(FarmerId<=0||id!=FarmerId)return Forbid();return await _service.DeleteAsync(id)?NoContent():NotFound();}
}
