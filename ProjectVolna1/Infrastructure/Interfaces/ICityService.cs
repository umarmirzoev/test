using Domain.Common;
using WebApi.Responses;

public interface ICityService
{
    Task<Response<string>> CreateAsync(CityInsertDto dto);
    Task<Response<CityGetDto>> GetByIdAsync(int id);

    Task<PagedResult<CityGetDto>> GetAllAsync(CityFilterDto cityFilterDto,PagedQuery pagedQuery);


    Task<Response<string>> DeleteAsync(int id);
}