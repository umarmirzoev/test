using Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BannerController(IBannerService bannerService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> AddAsync(BannerInsertDto dto)
        => await bannerService.CreateAsync(dto);

    [HttpPut("{bannerId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> UpdateAsync(int bannerId, BannerUpdateDto dto)
        => await bannerService.UpdateAsync(bannerId, dto);

    [HttpDelete("{bannerId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> DeleteAsync(int bannerId)
        => await bannerService.DeleteAsync(bannerId);

    [HttpGet]
    public async Task<PagedResult<BannerGetDto>> Get([FromQuery] BannerFilterDto filter, [FromQuery] PagedQuery pagedQuery)
        => await bannerService.GetAllAsync(filter, pagedQuery);

    [HttpGet("{bannerId}")]
    public async Task<Response<BannerGetDto>> GetById(int bannerId)
        => await bannerService.GetByIdAsync(bannerId);
}
