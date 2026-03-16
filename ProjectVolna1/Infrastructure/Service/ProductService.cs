using System.Net;
using Domain.Common;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApi.Responses;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProductService> _logger;

    public ProductService(ApplicationDbContext context, ILogger<ProductService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> CreateAsync(ProductInsertDto dto)
    {
        try
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                OldPrice = dto.OldPrice,
                DiscountPercent = dto.DiscountPercent,
                ImageUrl = dto.ImageUrl,
                IsInstallmentAvailable = dto.IsInstallmentAvailable,
                InstallmentMonths = dto.InstallmentMonths,
                StockQuantity = dto.StockQuantity,
                IsPopular = dto.IsPopular,
                CategoryId = dto.CategoryId,
                BrandId = dto.BrandId,
                SubCategoryId = dto.SubCategoryId > 0 ? dto.SubCategoryId : null
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Product created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create product failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Create product failed");
        }
    }

    public async Task<Response<ProductGetDto>> GetByIdAsync(int id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.SubCategory)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return new Response<ProductGetDto>(HttpStatusCode.NotFound, "Product not found");

        return new Response<ProductGetDto>(HttpStatusCode.OK, "OK", Map(product));
    }

    public async Task<PagedResult<ProductGetDto>> GetAllAsync(ProductFilterDto filter, PagedQuery pagedQuery)
    {
        var page = Math.Max(1, pagedQuery.PageNumber);
        var size = Math.Max(1, pagedQuery.PageSize);

        IQueryable<Product> query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.SubCategory);

        if (!string.IsNullOrWhiteSpace(filter.Name))
            query = query.Where(p => p.Name.Contains(filter.Name));

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(p => p.Name.Contains(filter.Search) || p.Description.Contains(filter.Search));

        if (filter.CategoryId > 0)
            query = query.Where(p => p.CategoryId == filter.CategoryId);

        if (filter.BrandId > 0)
            query = query.Where(p => p.BrandId == filter.BrandId);

        if (filter.SubCategoryId > 0)
            query = query.Where(p => p.SubCategoryId == filter.SubCategoryId);

        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);

        if (filter.InStock.HasValue)
            query = filter.InStock.Value
                ? query.Where(p => p.StockQuantity > 0)
                : query.Where(p => p.StockQuantity <= 0);

        var sortBy = (filter.SortBy ?? string.Empty).ToLowerInvariant();
        List<Product> items;
        int total;

        if (sortBy is "price-asc" or "price-desc")
        {
            // SQLite does not support ORDER BY decimal, so sort in-memory after filtering.
            var filtered = await query.ToListAsync();
            var ordered = sortBy == "price-asc"
                ? filtered.OrderBy(p => p.Price)
                : filtered.OrderByDescending(p => p.Price);

            total = filtered.Count;
            items = ordered
                .Skip((page - 1) * size)
                .Take(size)
                .ToList();
        }
        else
        {
            query = sortBy switch
            {
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                "popular" => query.OrderByDescending(p => p.IsPopular).ThenByDescending(p => p.CreatedAt),
                _ => query.OrderByDescending(p => p.Id)
            };

            total = await query.CountAsync();
            items = await query
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();
        }

        return new PagedResult<ProductGetDto>
        {
            Items = items.Select(Map).ToList(),
            Page = page,
            PageSize = size,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)size)
        };
    }

    public async Task<Response<string>> UpdateAsync(int id, ProductUpdateDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return new Response<string>(HttpStatusCode.NotFound, "Product not found");

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.OldPrice = dto.OldPrice;
        product.DiscountPercent = dto.DiscountPercent;
        product.ImageUrl = dto.ImageUrl;
        product.IsInstallmentAvailable = dto.IsInstallmentAvailable;
        product.InstallmentMonths = dto.InstallmentMonths;
        product.StockQuantity = dto.StockQuantity;
        product.IsPopular = dto.IsPopular;
        product.CategoryId = dto.CategoryId;
        product.BrandId = dto.BrandId;
        product.SubCategoryId = dto.SubCategoryId > 0 ? dto.SubCategoryId : null;

        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Product updated");
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return new Response<string>(HttpStatusCode.NotFound, "Product not found");

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return new Response<string>(HttpStatusCode.OK, "Product deleted");
    }

    public async Task<Response<List<ProductImageGetDto>>> GetImagesAsync(int productId)
    {
        var images = await _context.Set<ProductImage>()
            .AsNoTracking()
            .Where(x => x.ProductId == productId)
            .OrderBy(x => x.SortOrder)
            .Select(x => new ProductImageGetDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ImageUrl = x.ImageUrl,
                IsMain = x.IsMain,
                SortOrder = x.SortOrder
            })
            .ToListAsync();

        return new Response<List<ProductImageGetDto>>(HttpStatusCode.OK, "OK", images);
    }

    public async Task<Response<List<ProductSpecificationGetDto>>> GetSpecificationsAsync(int productId)
    {
        var specs = await _context.Set<ProductSpecification>()
            .AsNoTracking()
            .Where(x => x.ProductId == productId)
            .Select(x => new ProductSpecificationGetDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                Key = x.Key,
                Value = x.Value
            })
            .ToListAsync();

        return new Response<List<ProductSpecificationGetDto>>(HttpStatusCode.OK, "OK", specs);
    }

    public async Task<Response<string>> AddImageAsync(ProductImageInsertDto dto)
    {
        var exists = await _context.Products.AnyAsync(p => p.Id == dto.ProductId);
        if (!exists)
            return new Response<string>(HttpStatusCode.NotFound, "Product not found");

        _context.Set<ProductImage>().Add(new ProductImage
        {
            ProductId = dto.ProductId,
            ImageUrl = dto.ImageUrl,
            IsMain = dto.IsMain,
            SortOrder = dto.SortOrder
        });
        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Product image added");
    }

    public async Task<Response<string>> AddSpecificationAsync(ProductSpecificationInsertDto dto)
    {
        var exists = await _context.Products.AnyAsync(p => p.Id == dto.ProductId);
        if (!exists)
            return new Response<string>(HttpStatusCode.NotFound, "Product not found");

        _context.Set<ProductSpecification>().Add(new ProductSpecification
        {
            ProductId = dto.ProductId,
            Key = dto.Key,
            Value = dto.Value
        });
        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Product specification added");
    }

    private static ProductGetDto Map(Product product)
    {
        return new ProductGetDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            OldPrice = product.OldPrice,
            DiscountPercent = product.DiscountPercent,
            ImageUrl = product.ImageUrl,
            IsInstallmentAvailable = product.IsInstallmentAvailable,
            InstallmentMonths = product.InstallmentMonths,
            StockQuantity = product.StockQuantity,
            IsPopular = product.IsPopular,
            CreatedAt = product.CreatedAt,
            CategoryName = product.Category?.Name ?? string.Empty,
            SubCategoryName = product.SubCategory?.Name ?? string.Empty,
            BrandName = product.Brand?.Name ?? string.Empty
        };
    }
}
