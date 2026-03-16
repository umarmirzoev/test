using Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BrandController(IBrandService brandService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> AddAsync(BrandInsertDto dto)
        => await brandService.CreateAsync(dto);

    [HttpPut("{brandId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> UpdateAsync(int brandId, BrandUpdateDto dto)
        => await brandService.UpdateAsync(brandId, dto);

    [HttpDelete("{brandId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> DeleteAsync(int brandId)
        => await brandService.DeleteAsync(brandId);

    [HttpGet]
    public async Task<PagedResult<BrandGetDto>> Get([FromQuery] PagedQuery pagedQuery)
        => await brandService.GetAllAsync(pagedQuery);

    [HttpGet("{brandId}")]
    public async Task<Response<BrandGetDto>> GetById(int brandId)
        => await brandService.GetByIdAsync(brandId);
}
