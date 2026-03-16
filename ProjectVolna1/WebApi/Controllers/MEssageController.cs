using Domain.Common;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MessageController(IMessageService messageService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> AddAsync(MessageInsertDto dto)
        => await messageService.AddAsync(dto);

    [HttpPut("{messageId}")]
    public async Task<Response<string>> UpdateAsync(int messageId, MessageUpdateDto dto)
        => await messageService.UpdateAsync(messageId, dto);

    [HttpDelete("{messageId}")]
    public async Task<Response<string>> DeleteAsync(int messageId)
        => await messageService.DeleteAsync(messageId);

    [HttpGet]
    public async Task<PagedResult<MessageGetDto>> Get([FromQuery] MessageFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await messageService.GetAllAsync(filter, pagedQuery);

    [HttpGet("{messageId}")]
    public async Task<Response<MessageGetDto>> GetById(int messageId)
        => await messageService.GetByIdAsync(messageId);
}