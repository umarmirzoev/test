using Domain.Common;
using WebApi.Responses;

public interface IOrderItemService
{
    Task<Response<string>> AddOrderItemAsync(OrderItemInsertDto dto);
        Task<PagedResult<OrderItemGetDto>> GetAllAsync(OrderItemFilter filter, PagedQuery pagedQuery);
    Task<Response<OrderItemGetDto>> GetByIdAsync(int id);


    Task<Response<string>> DeleteAsync(int id);
    
    Task<Response<string>> UpdateAsync(int id, OrderItemUpdateDto dto);
}