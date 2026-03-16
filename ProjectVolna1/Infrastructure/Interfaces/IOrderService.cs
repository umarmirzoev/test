using Domain.Common;
using WebApi.Responses;

public interface IOrderService
{
    Task<Response<string>> CreateAsync(OrderInsertDto dto);
    Task<Response<string>> CheckoutAsync(CheckoutDto dto);
    Task<Response<OrderGetDto>> GetByIdAsync(string id);
    Task<PagedResult<OrderGetDto>> GetUserOrdersAsync(string userId, OrderFilterDto orderFilterDto, PagedQuery pagedQuery);
    Task<PagedResult<OrderGetDto>> GetAllAsync(OrderFilterDto filter, PagedQuery pagedQuery);
    Task<Response<string>> UpdateStatusAsync(string id, string status);
    Task<Response<string>> DeleteAsync(string id);
}
