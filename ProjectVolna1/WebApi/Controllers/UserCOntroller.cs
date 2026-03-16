using Domain.Common;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpPost]
    public async Task<Response<string>> RegisterAsync(UserInsertDto dto ) =>
        await userService.RegisterAsync(dto);

    [HttpPut("{userId}")]
    public async Task<Response<string>> UpdateAsync(string userId, UserUpdateDto dto) =>
        await userService.UpdateAsync(userId, dto);

    [HttpDelete("{userId}")]
    public async Task<Response<string>> DeleteAsync(string userId) =>
        await userService.DeleteAsync(userId);

    [HttpGet]
    public async Task<PagedResult<UserGetDto>> Get([FromQuery] UserFilterDto filter, [FromQuery] PagedQuery pagedQuery) =>
        await userService. GetAllAsync(filter, pagedQuery);

    [HttpGet("{userId}")]
    public async Task<Response<UserGetDto>> GetById(string userId) =>
        await userService.GetByIdAsync(userId);
}