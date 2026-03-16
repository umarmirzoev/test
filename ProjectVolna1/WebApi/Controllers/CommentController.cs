using Domain.Common;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CommentController(ICommentService commentService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(CommentInsertDto dto)
        => await commentService.CreateAsync(dto);

    [HttpPut("{commentId}")]
    public async Task<Response<string>> UpdateAsync(int commentId, CommentUpdateDto dto)
        => await commentService.UpdateAsync(commentId, dto);

    [HttpDelete("{commentId}")]
    public async Task<Response<string>> DeleteAsync(int commentId)
        => await commentService.DeleteAsync(commentId);

    [HttpGet]
    public async Task<PagedResult<CommentGetDto>> Get([FromQuery] CommentFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await commentService.GetAllAsync(filter, pagedQuery);

    [HttpGet("{commentId}")]
    public async Task<Response<CommentGetDto>> GetById(int commentId)
        => await commentService.GetByIdAsync(commentId);
}