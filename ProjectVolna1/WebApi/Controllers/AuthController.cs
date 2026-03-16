using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IUserService userService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<Response<string>> RegisterAsync(UserInsertDto dto)
        => await userService.RegisterAsync(dto);

    [HttpPost("login")]
    public async Task<Response<string>> LoginAsync(LoginDto dto)
        => await userService.LoginAsync(dto);
}
