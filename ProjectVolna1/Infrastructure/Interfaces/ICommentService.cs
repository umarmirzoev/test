using Domain.Common;
using WebApi.Responses;

public interface ICommentService
{
    Task<Response<string>> CreateAsync(CommentInsertDto dto);

    Task<Response<CommentGetDto>> GetByIdAsync(int id);
     Task<PagedResult<CommentGetDto>> GetAllAsync(CommentFilterDto messageFilterDto, PagedQuery pagedQuery);


    Task<PagedResult<CommentGetDto>> GetByNewsIdAsync( int newsId,PagedQuery pagedQuery);

    Task<Response<string>> UpdateAsync(int id, CommentUpdateDto dto);

    Task<Response<string>> DeleteAsync(int id);
}