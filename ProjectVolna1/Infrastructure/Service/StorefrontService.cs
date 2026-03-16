using System.Net;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using WebApi.Responses;

public class StorefrontService : IStorefrontService
{
    private readonly ApplicationDbContext _context;

    public StorefrontService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Response<HomePageDto>> GetHomeAsync()
    {
        var banners = await _context.Banners
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Take(5)
            .Select(x => new BannerGetDto
            {
                Id = x.Id,
                Title = x.Title,
                ImageUrl = x.ImageUrl,
                Link = x.Link,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        var promotions = await _context.Promotions
            .AsNoTracking()
            .OrderByDescending(x => x.StartDate)
            .Take(6)
            .Select(x => new PromotionGetDto
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                BannerImage = x.BannerImage
            })
            .ToListAsync();

        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Take(12)
            .Select(x => new CategoryGetDto
            {
                Id = x.Id,
                Name = x.Name
            })
            .ToListAsync();

        var popular = await _context.Products
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Brand)
            .Where(x => x.IsPopular)
            .OrderByDescending(x => x.CreatedAt)
            .Take(12)
            .ToListAsync();

        var newest = await _context.Products
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Brand)
            .OrderByDescending(x => x.CreatedAt)
            .Take(12)
            .ToListAsync();

        var dto = new HomePageDto
        {
            Banners = banners,
            Promotions = promotions,
            Categories = categories,
            PopularProducts = popular.Select(MapProduct).ToList(),
            NewProducts = newest.Select(MapProduct).ToList()
        };

        return new Response<HomePageDto>(HttpStatusCode.OK, "OK", dto);
    }

    private static ProductGetDto MapProduct(Domain.Models.Product x)
    {
        return new ProductGetDto
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            Price = x.Price,
            OldPrice = x.OldPrice,
            DiscountPercent = x.DiscountPercent,
            ImageUrl = x.ImageUrl,
            IsInstallmentAvailable = x.IsInstallmentAvailable,
            InstallmentMonths = x.InstallmentMonths,
            StockQuantity = x.StockQuantity,
            IsPopular = x.IsPopular,
            CreatedAt = x.CreatedAt,
            CategoryName = x.Category?.Name ?? string.Empty,
            SubCategoryName = x.SubCategory?.Name ?? string.Empty,
            BrandName = x.Brand?.Name ?? string.Empty
        };
    }
}
