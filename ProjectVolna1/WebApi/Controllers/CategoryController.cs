using Domain.Common;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> AddAsync(CategoryInsertDto dto)
        => await categoryService.CreateAsync(dto);

    [HttpPut("{categoryId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> UpdateAsync(int categoryId, CategoryUpdateDto dto)
        => await categoryService.UpdateAsync(categoryId, dto);

    [HttpDelete("{categoryId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> DeleteAsync(int categoryId)
        => await categoryService.DeleteAsync(categoryId);

    [HttpGet]
    public async Task<PagedResult<CategoryGetDto>> Get([FromQuery] PagedQuery pagedQuery)
        => await categoryService.GetAllAsync(pagedQuery);

    [HttpGet("{categoryId}")]
    public async Task<Response<CategoryGetDto>> GetById(int categoryId)
        => await categoryService.GetByIdAsync(categoryId);
}
