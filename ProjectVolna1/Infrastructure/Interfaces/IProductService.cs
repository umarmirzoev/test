using Domain.Common;
using WebApi.Responses;

public interface IProductService
{
    Task<Response<string>> CreateAsync(ProductInsertDto dto);
    Task<Response<ProductGetDto>> GetByIdAsync(int id);
    Task<PagedResult<ProductGetDto>> GetAllAsync(ProductFilterDto filter, PagedQuery pagedQuery);
    Task<Response<List<ProductImageGetDto>>> GetImagesAsync(int productId);
    Task<Response<List<ProductSpecificationGetDto>>> GetSpecificationsAsync(int productId);
    Task<Response<string>> AddImageAsync(ProductImageInsertDto dto);
    Task<Response<string>> AddSpecificationAsync(ProductSpecificationInsertDto dto);
    Task<Response<string>> UpdateAsync(int id, ProductUpdateDto dto);
    Task<Response<string>> DeleteAsync(int id);
}
