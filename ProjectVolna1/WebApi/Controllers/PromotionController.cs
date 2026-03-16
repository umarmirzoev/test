using Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PromotionController(IPromotionService promotionService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> AddAsync(PromotionInsertDto dto)
        => await promotionService.CreateAsync(dto);

    [HttpPut("{promotionId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> UpdateAsync(int promotionId, PromotionUpdateDto dto)
        => await promotionService.UpdateAsync(promotionId, dto);

    [HttpDelete("{promotionId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> DeleteAsync(int promotionId)
        => await promotionService.DeleteAsync(promotionId);

    [HttpGet]
    public async Task<PagedResult<PromotionGetDto>> Get([FromQuery] PromotionFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await promotionService.GetAllAsync(filter, pagedQuery);

    [HttpGet("{promotionId}")]
        public async Task<Response<PromotionGetDto>> GetById(int promotionId)
        => await promotionService.GetByIdAsync( promotionId);
}
