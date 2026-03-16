using Domain.Common;
using WebApi.Responses;

public interface ICartService
{
    Task<Response<CartGetDto>> GetUserCartAsync(string userId);
    Task<Response<string>> ClearCartAsync(string userId);
    Task<Response<string>> AddItemAsync(CartItemInsertDto dto);
    Task<Response<string>> UpdateItemAsync(int cartItemId, CartItemUpdateDto dto);
    Task<Response<string>> RemoveItemAsync(int cartItemId);
    Task<Response<string>> CreateAsync(CartInsertDto dto);
    Task<Response<CartGetDto>> GetByIdAsync(int id);
    Task<Response<CartGetDto>> GetAllAsync(CartFilterDto filterDto, PagedQuery pagedQuery);
    Task<Response<string>> UpdateAsync(int id, CartUpdateDto dto);
    Task<Response<string>> DeleteAsync(int id);
}
