using Domain.Common;
using WebApi.Responses;

public interface ICartItemService
{
    Task<Response<string>> AddAsync(CartItemInsertDto dto);
    Task<Response<CartItemGetDto>> GetByIdAsync(string id);

    Task<PagedResult<CartItemGetDto>> GetAllAsync(CartItemFilter filter, PagedQuery pagedQuery);

    Task<Response<string>> UpdateAsync(string id, CartItemUpdateDto dto);
    Task<Response<string>> DeleteAsync(string id);

    Task<Response<string>> GetCartTotalAsync(string userId);
}