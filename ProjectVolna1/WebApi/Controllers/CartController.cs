using Domain.Common;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;




[Route("api/[controller]")]
[ApiController]
public class CartController(ICartService cardService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(CartInsertDto dto)
        => await cardService.CreateAsync(dto);

    [HttpPut("{cardId}")]
    public async Task<Response<string>> UpdateAsync(int cardId, CartUpdateDto dto)
        => await cardService.UpdateAsync(cardId, dto);

    [HttpDelete("{cardId}")]
    public async Task<Response<string>> DeleteAsync(int cardId)
        => await cardService.DeleteAsync(cardId);

    [HttpGet]
    public async Task<Response<CartGetDto>> Get([FromQuery] CartFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await cardService.GetAllAsync(filter, pagedQuery);

    [HttpGet("{cardId}")]
    public async Task<Response<CartGetDto>> GetById(int cardId)
        => await cardService.GetByIdAsync(cardId);

    [HttpGet("user/{userId}")]
    public async Task<Response<CartGetDto>> GetByUser(string userId)
        => await cardService.GetUserCartAsync(userId);

    [HttpDelete("user/{userId}/items")]
    public async Task<Response<string>> ClearUserCart(string userId)
        => await cardService.ClearCartAsync(userId);

    [HttpPost("items")]
    public async Task<Response<string>> AddItem(CartItemInsertDto dto)
        => await cardService.AddItemAsync(dto);

    [HttpPut("items/{cartItemId}")]
    public async Task<Response<string>> UpdateItem(int cartItemId, CartItemUpdateDto dto)
        => await cardService.UpdateItemAsync(cartItemId, dto);

    [HttpDelete("items/{cartItemId}")]
    public async Task<Response<string>> RemoveItem(int cartItemId)
        => await cardService.RemoveItemAsync(cartItemId);
}
