using Domain.Common;
using WebApi.Responses;

public interface IBrandService
{
    Task<Response<string>> CreateAsync(BrandInsertDto dto);
    Task<Response<BrandGetDto>> GetByIdAsync(int id);
    Task<PagedResult<BrandGetDto>> GetAllAsync(PagedQuery pagedQuery);
    Task<Response<string>> UpdateAsync(int id, BrandUpdateDto dto);
    Task<Response<string>> DeleteAsync(int id);
}
