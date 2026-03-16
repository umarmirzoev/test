using Domain.Common;
using WebApi.Responses;

public interface IWishlistService
{
    Task<Response<string>> AddAsync(WishlistInsertDto dto);
    Task<Response<string>> RemoveAsync(int id);
    Task<PagedResult<WishlistGetDto>> GetUserWishlistAsync(string userId, PagedQuery pagedQuery);
    Task<PagedResult<WishlistGetDto>> GetAllAsync(WishlistFilterDto filter, PagedQuery pagedQuery);
    Task<Response<WishlistGetDto>> GetByIdAsync(WishlistFilterDto filter, PagedQuery pagedQuery);
    Task<Response<string>> UpdateAsync(string userId, WishlistUpdateDto dto);
    Task<Response<string>> DeleteAsync(string userId);
}
