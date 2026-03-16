using Domain.Common;
using WebApi.Responses;

public interface INewsService
{
    Task<Response<string>> CreateAsync(NewsInsertDto dto);
    
    Task<Response<NewsGetDto>> GetByIdAsync(int id);

    Task<PagedResult<NewsGetDto>> GetAllAsync(NewsFilterDto newsFilterDto, PagedQuery pagedQuery);

    Task<Response<string>> UpdateAsync(int id, NewsUpdateDto dto);
    Task<Response<string>> DeleteAsync(int id);
}