using Domain.Common;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderItemController(IOrderItemService orderItemService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(OrderItemInsertDto dto)
        => await orderItemService.AddOrderItemAsync(dto);

    [HttpPut("{orderItemId}")]
    public async Task<Response<string>> UpdateAsync(int orderItemId, OrderItemUpdateDto  dto)
        => await orderItemService.UpdateAsync(orderItemId, dto);

    [HttpDelete("{orderItemId}")]
    public async Task<Response<string>> DeleteAsync(int orderItemId)
        => await orderItemService.DeleteAsync(orderItemId);

    [HttpGet]
    public async Task<PagedResult<OrderItemGetDto>> Get([FromQuery] OrderItemFilter filter, [FromQuery] PagedQuery pagedQuery)
        => await orderItemService.GetAllAsync(filter, pagedQuery);

    [HttpGet("{orderItemId}")]
    public async Task<Response<OrderItemGetDto>> GetById(int orderItemId)
        => await orderItemService.GetByIdAsync(orderItemId);
}