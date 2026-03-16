using Domain.Common;
using WebApi.Responses;

public interface IUserService
{
    Task<Response<string>> RegisterAsync(UserInsertDto dto);
    Task<Response<string>> LoginAsync(LoginDto dto);
    Task<Response<UserGetDto>> GetByIdAsync(string userId);
    Task<PagedResult<UserGetDto>> GetAllAsync(UserFilterDto filter, PagedQuery pagedQuery);
    Task<Response<string>> UpdateAsync(string userId, UserUpdateDto dto);
    Task<Response<string>> DeleteAsync(string userId);
}
