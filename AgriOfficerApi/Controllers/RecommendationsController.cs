using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using AgriOfficerApi.DTOs; using AgriOfficerApi.IServices;
namespace AgriOfficerApi.Controllers;
[ApiController][Route("api/recommendations")][Authorize(Roles="Officer,Admin")]
public class RecommendationsController:ControllerBase
{
 private readonly IRecommendationService _service; public RecommendationsController(IRecommendationService service)=>_service=service;
 private int ProfileId=>int.TryParse(User.FindFirst("profileId")?.Value,out var id)?id:0; private bool IsAdmin=>User.IsInRole("Admin");
 [HttpGet] public async Task<ActionResult<List<RecommendationDto>>> GetAll(){if(!IsAdmin&&ProfileId<=0)return Forbid();return Ok(await _service.GetAllAsync(IsAdmin?null:ProfileId));}
 [HttpGet("{id:int}")] public async Task<ActionResult<RecommendationDto>> GetById(int id){if(!IsAdmin&&ProfileId<=0)return Forbid();var x=await _service.GetByIdAsync(id,IsAdmin?null:ProfileId);return x is null?NotFound():Ok(x);}
 [HttpPost] public async Task<ActionResult<RecommendationDto>> Create(RecommendationDto dto){if(!IsAdmin&&ProfileId<=0)return Forbid();var x=await _service.CreateAsync(dto,ProfileId,IsAdmin);return CreatedAtAction(nameof(GetById),new{id=x.Id},x);}
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,RecommendationDto dto){if(!IsAdmin&&ProfileId<=0)return Forbid();return await _service.UpdateAsync(id,dto,ProfileId,IsAdmin)?NoContent():NotFound();}
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id){if(!IsAdmin&&ProfileId<=0)return Forbid();return await _service.DeleteAsync(id,ProfileId,IsAdmin)?NoContent():NotFound();}
}
