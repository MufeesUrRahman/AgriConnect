using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FarmerApi.DTOs;
using FarmerApi.IServices;
namespace FarmerApi.Controllers;
[ApiController]
[Route("api/supply-requests")]
[Authorize(Roles="Farmer")]
public class SupplyRequestsController : ControllerBase
{
    private readonly ISupplyRequestService _service;
    public SupplyRequestsController(ISupplyRequestService service)=>_service=service;
    private int FarmerId=>int.TryParse(User.FindFirst("profileId")?.Value,out var id)?id:0;
    [HttpGet] public async Task<ActionResult<List<SupplyRequestDto>>> GetAll()=>FarmerId<=0?Forbid():Ok(await _service.GetAllAsync(FarmerId));
    [HttpGet("{id:int}")] public async Task<ActionResult<SupplyRequestDto>> GetById(int id){if(FarmerId<=0)return Forbid();var x=await _service.GetByIdAsync(id,FarmerId);return x is null?NotFound():Ok(x);}
    [HttpPost] public async Task<ActionResult<SupplyRequestDto>> Create(SupplyRequestDto dto){if(FarmerId<=0)return Forbid();var x=await _service.CreateAsync(dto,FarmerId);return CreatedAtAction(nameof(GetById),new{id=x.Id},x);}
    [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,SupplyRequestDto dto){if(FarmerId<=0)return Forbid();return await _service.UpdateAsync(id,dto,FarmerId)?NoContent():NotFound();}
    [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id){if(FarmerId<=0)return Forbid();return await _service.DeleteAsync(id,FarmerId)?NoContent():NotFound();}
}
