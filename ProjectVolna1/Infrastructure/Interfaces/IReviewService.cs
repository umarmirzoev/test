using Domain.Common;
using WebApi.Responses;

public interface IReviewService
{
    Task<Response<string>> AddAsync(ReviewInsertDto dto);

    Task<PagedResult<ReviewGetDto>> GetByProductIdAsync( int productId, PagedQuery pagedQuery);
        Task<Response<ReviewGetDto>> GetByIdAsync(int id);
    Task<PagedResult<ReviewGetDto>> GetAllAsync(ReviewFilterDto reviewFilterDto, PagedQuery pagedQuery);

    Task<Response<string>> DeleteAsync(int id);
    Task<Response<string>> UpdateAsync(int id, ReviewUpdateDto reviewUpdateDto);
}