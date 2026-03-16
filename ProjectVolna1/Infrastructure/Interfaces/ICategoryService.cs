using Domain.Common;
using WebApi.Responses;

public interface ICategoryService
{
    Task<Response<string>> CreateAsync(CategoryInsertDto dto);
    Task<Response<CategoryGetDto>> GetByIdAsync(int id);
    Task<PagedResult<CategoryGetDto>> GetAllAsync(PagedQuery pagedQuery);
    Task<Response<string>> UpdateAsync(int id, CategoryUpdateDto dto);
    Task<Response<string>> DeleteAsync(int id);
}
