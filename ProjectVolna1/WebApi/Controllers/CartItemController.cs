using Domain.Common;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CartItemController(ICartItemService cartItemService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(CartItemInsertDto dto)
        => await cartItemService.AddAsync(dto);

    [HttpPut("{cartItemId}")]
    public async Task<Response<string>> UpdateAsync(string cartItemId, CartItemUpdateDto dto)
        => await cartItemService.UpdateAsync(cartItemId, dto);

    [HttpDelete("{cartItemId}")]
    public async Task<Response<string>> DeleteAsync(string cartItemId)
        => await cartItemService.DeleteAsync(cartItemId);


    [HttpGet("{cartItemId}")]
    public async Task<Response<CartItemGetDto>> GetById(string cartItemId)
        => await cartItemService.GetByIdAsync(cartItemId);


    [HttpPost("clear-user-cart/{userId}")]
    public async Task<Response<string>> ClearUserCart(string userId)
        => await cartItemService.GetCartTotalAsync(userId);
}