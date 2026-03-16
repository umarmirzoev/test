using Domain.Common;
using WebApi.Responses;

public interface IPromotionService
{
    Task<Response<string>> CreateAsync(PromotionInsertDto dto);
    Task<PagedResult<PromotionGetDto>> GetActiveAsync(PagedQuery pagedQuery);
    Task<PagedResult<PromotionGetDto>> GetAllAsync(PromotionFilterDto filter, PagedQuery pagedQuery);
    Task<Response<PromotionGetDto>> GetByIdAsync(int promotionId);
    Task<Response<string>> UpdateAsync(int id, PromotionUpdateDto dto);
    Task<Response<string>> DeleteAsync(int id);
}
