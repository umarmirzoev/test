using Domain.Common;
using WebApi.Responses;

public interface IShippingService
{
    Task<Response<string>> CreateAsync(ShippingInsertDto dto);
    Task<Response<ShippingGetDto>> GetByIdAsync(int id);
    Task<PagedResult<ShippingGetDto>> GetAllAsync(ShippingFilterDto filterDto, PagedQuery pagedQuery);
    Task<Response<string>> UpdateAsync(int id, ShippingUpdateDto dto);
    Task<Response<string>> DeleteAsync(int id);
}
