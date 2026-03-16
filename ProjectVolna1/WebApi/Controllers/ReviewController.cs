using Domain.Common;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;


[Route("api/[controller]")]
[ApiController]
public class ReviewController(IReviewService reviewService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(ReviewInsertDto dto)
        => await reviewService.AddAsync(dto);

    [HttpPut("{reviewId}")]
    public async Task<Response<string>> UpdateAsync(int reviewId, ReviewUpdateDto dto)
        => await reviewService.UpdateAsync(reviewId, dto);

    [HttpDelete("{reviewId}")]
    public async Task<Response<string>> DeleteAsync(int reviewId)
        => await reviewService.DeleteAsync(reviewId);

    [HttpGet]
    public async Task<PagedResult<ReviewGetDto>> Get([FromQuery] ReviewFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await reviewService.GetAllAsync(filter, pagedQuery);

    [HttpGet("{reviewId}")]
    public async Task<Response<ReviewGetDto>> GetById(int reviewId)
        => await reviewService.GetByIdAsync(reviewId);
}