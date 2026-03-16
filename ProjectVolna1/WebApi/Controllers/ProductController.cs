using Domain.Common;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Responses;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController(IProductService productService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> CreateAsync(ProductInsertDto productInsertDto ) =>
        await productService.CreateAsync(productInsertDto);

    [HttpPut("{productId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> UpdateAsync(int productId, ProductUpdateDto dto) =>
        await productService.UpdateAsync(productId, dto);

    [HttpDelete("{productId}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> DeleteAsync(int productId) =>
        await productService.DeleteAsync(productId);

    [HttpGet]
    public async Task<PagedResult<ProductGetDto>> GetAllAsync([FromQuery] ProductFilterDto filter, [FromQuery] PagedQuery pagedQuery) =>
        await productService.GetAllAsync(filter, pagedQuery);

    [HttpGet("{productId}")]
    public async Task<Response<ProductGetDto>> GetById(int productId) =>
        await productService. GetByIdAsync(productId);

    [HttpGet("{productId}/images")]
    public async Task<Response<List<ProductImageGetDto>>> GetImages(int productId) =>
        await productService.GetImagesAsync(productId);

    [HttpGet("{productId}/specifications")]
    public async Task<Response<List<ProductSpecificationGetDto>>> GetSpecifications(int productId) =>
        await productService.GetSpecificationsAsync(productId);

    [HttpPost("{productId}/images")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> AddImage(int productId, ProductImageInsertDto dto)
    {
        dto.ProductId = productId;
        return await productService.AddImageAsync(dto);
    }

    [HttpPost("{productId}/specifications")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<Response<string>> AddSpecification(int productId, ProductSpecificationInsertDto dto)
    {
        dto.ProductId = productId;
        return await productService.AddSpecificationAsync(dto);
    }
}
