using Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderController(IOrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(OrderInsertDto dto)
        => await orderService.CreateAsync(dto);

    [HttpPost("checkout")]
    public async Task<Response<string>> CheckoutAsync(CheckoutDto dto)
        => await orderService.CheckoutAsync(dto);

    [HttpPut("{orderId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> UpdateAsync(string orderId, OrderUpdateDto dto)
        => await orderService.UpdateStatusAsync(orderId, dto.Status);

    [HttpDelete("{orderId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> DeleteAsync(string orderId)
        => await orderService.DeleteAsync(orderId);

    [HttpGet]
    public async Task<PagedResult<OrderGetDto>> Get([FromQuery] string userId, [FromQuery] OrderFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await orderService.GetUserOrdersAsync( userId,filter, pagedQuery);

    [HttpGet("{orderId}")]
    public async Task<Response<OrderGetDto>> GetById(string orderId)
        => await orderService.GetByIdAsync(orderId);

    [HttpGet("admin")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<PagedResult<OrderGetDto>> GetAllAdmin([FromQuery] OrderFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await orderService.GetAllAsync(filter, pagedQuery);
}
