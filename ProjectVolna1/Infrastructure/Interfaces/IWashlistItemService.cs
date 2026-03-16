using Domain.Common;
using WebApi.Responses;

public interface IWishlistItemService
{
    Task<Response<string>> AddAsync(WishlistItemInsertDto dto);

    Task<Response<WishlistItemGetDto>> GetByIdAsync(int id);

    Task<PagedResult<WishlistItemGetDto>> GetUserItemsAsync(int userId,PagedQuery pagedQuery);

    Task<Response<string>> DeleteAsync(int id);

    Task<Response<bool>> ExistsAsync(int userId, int productId);
}