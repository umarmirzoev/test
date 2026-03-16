using Domain.Common;
using WebApi.Responses;

public interface IBannerService
{
    Task<Response<string>> CreateAsync(BannerInsertDto dto);
    Task<Response<BannerGetDto>> GetByIdAsync(int id);
    Task<PagedResult<BannerGetDto>> GetAllAsync(BannerFilterDto filter, PagedQuery pagedQuery);
    Task<Response<string>> UpdateAsync(int id, BannerUpdateDto dto);
    Task<Response<string>> DeleteAsync(int id);
    Task<Response<List<BannerGetDto>>> GetActiveBannersAsync();
}
