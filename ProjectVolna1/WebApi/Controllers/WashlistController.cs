using Domain.Common;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WishlistController(IWishlistService wishlistService) : ControllerBase
{
    [HttpPost]
    [Authorize]
    public async Task<Response<string>> Add(WishlistInsertDto dto)
        => await wishlistService.AddAsync(dto);

    [HttpPut("{id}")]
    public async Task<Response<string>> Update(string id, WishlistUpdateDto dto)
        => await wishlistService.UpdateAsync(id, dto);

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<Response<string>> Delete(string id)
        => await wishlistService.DeleteAsync(id);


    [HttpGet]
    [Authorize]
    public async Task<Response<WishlistGetDto>> Get([FromQuery] WishlistFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await wishlistService.GetByIdAsync(filter, pagedQuery);

    [HttpGet("user/{userId}")]
    [Authorize]
    public async Task<PagedResult<WishlistGetDto>> GetUser(string userId, [FromQuery] PagedQuery pagedQuery)
        => await wishlistService.GetUserWishlistAsync(userId, pagedQuery);

    [HttpDelete("item/{id:int}")]
    [Authorize]
    public async Task<Response<string>> RemoveItem(int id)
        => await wishlistService.RemoveAsync(id);
}
