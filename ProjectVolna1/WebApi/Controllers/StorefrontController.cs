using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StorefrontController(IStorefrontService storefrontService) : ControllerBase
{
    [HttpGet("home")]
    public async Task<Response<HomePageDto>> GetHome()
        => await storefrontService.GetHomeAsync();
}
