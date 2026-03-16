using Domain.Common;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;



[Route("api/[controller]")]
[ApiController]
public class NewsController(INewsService newsService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(NewsInsertDto dto)
        => await newsService.CreateAsync(dto);

    [HttpPut("{newsId}")]
    public async Task<Response<string>> UpdateAsync(int newsId, NewsUpdateDto dto)
        => await newsService.UpdateAsync(newsId, dto);

    [HttpDelete("{newsId}")]
    public async Task<Response<string>> DeleteAsync(int newsId)
        => await newsService.DeleteAsync(newsId);

    [HttpGet]
    public async Task<PagedResult<NewsGetDto>> Get([FromQuery] NewsFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await newsService.GetAllAsync(filter, pagedQuery);

    [HttpGet("{newsId}")]
    public async Task<Response<NewsGetDto>> GetById(int newsId)
        => await newsService.GetByIdAsync(newsId);
}