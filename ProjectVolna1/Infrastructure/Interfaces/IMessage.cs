using Domain.Common;
using WebApi.Responses;

public interface IMessageService
{
    Task<Response<string>> SendAsync(MessageInsertDto dto);
    Task<Response<string>> AddAsync(MessageInsertDto dto);
    Task<Response<MessageGetDto>> GetByIdAsync(int id);

    Task<PagedResult<MessageGetDto>> GetAllAsync(MessageFilterDto messageFilterDto, PagedQuery pagedQuery);

    Task<Response<string>> DeleteAsync(int id);
    Task<Response<string>> UpdateAsync(int id, MessageUpdateDto messageUpdateDto);
}