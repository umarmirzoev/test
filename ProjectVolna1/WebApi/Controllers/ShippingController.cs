using Domain.Common;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;



[Route("api/[controller]")]
[ApiController]
public class ShippingController(IShippingService shippingService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(ShippingInsertDto dto)
        => await shippingService.CreateAsync(dto);

    [HttpPut("{shippingId}")]
    public async Task<Response<string>> UpdateAsync(int shippingId, ShippingUpdateDto dto)
        => await shippingService.UpdateAsync(shippingId, dto);

    [HttpDelete("{shippingId}")]
    public async Task<Response<string>> DeleteAsync(int shippingId)
        => await shippingService.DeleteAsync(shippingId);

    [HttpGet]
    public async Task<PagedResult<ShippingGetDto>> Get([FromQuery] ShippingFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await shippingService.GetAllAsync(filter, pagedQuery);

    [HttpGet("{shippingId}")]
    public async Task<Response<ShippingGetDto>> GetById(int shippingId)
        => await shippingService.GetByIdAsync(shippingId);
}