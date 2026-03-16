using System.Net;
using Domain.Common;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Volna.Tests.Infrastructure;
using WebApi.Responses;
using Xunit;

namespace Volna.Tests;

public class CategoryAndCatalogServiceTests
{
    [Fact]
    public async Task CategoryGetAllReturnsSeededData()
    {
        using var factory = new SqliteTestContextFactory();
        using var context = factory.CreateContext();
        context.Categories.AddRange(
            new Category { Name = "Phones" },
            new Category { Name = "Laptops" },
            new Category { Name = "Audio" });
        await context.SaveChangesAsync();

        var service = new CategoryService(context, NullLogger<CategoryService>.Instance);

        var result = await service.GetAllAsync(new PagedQuery { PageNumber = 1, PageSize = 10 });

        Assert.Equal(4, result.TotalCount);
        Assert.Equal(4, result.Items.Count);
        Assert.Contains(result.Items, x => x.Name == "Phones");
    }

    [Fact]
    public async Task CategoryGetAllNormalizesInvalidPagingValues()
    {
        using var factory = new SqliteTestContextFactory();
        using var context = factory.CreateContext();
        context.Categories.AddRange(
            new Category { Name = "A" },
            new Category { Name = "B" },
            new Category { Name = "C" });
        await context.SaveChangesAsync();

        var service = new CategoryService(context, NullLogger<CategoryService>.Instance);

        var result = await service.GetAllAsync(new PagedQuery { PageNumber = 0, PageSize = 0 });

        Assert.Equal(1, result.Page);
        Assert.Equal(1, result.PageSize);
        Assert.Single(result.Items);
        Assert.Equal(4, result.TotalCount);
    }

    [Fact]
    public async Task CategoryGetByIdReturnsCategoryWhenItExists()
    {
        using var factory = new SqliteTestContextFactory();
        using var context = factory.CreateContext();
        var category = new Category { Name = "Gaming" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var service = new CategoryService(context, NullLogger<CategoryService>.Instance);

        var result = await service.GetByIdAsync(category.Id);

        Assert.Equal((int)HttpStatusCode.OK, result.StatusCode);
        Assert.NotNull(result.Data);
        Assert.Equal("Gaming", result.Data!.Name);
    }

    [Fact]
    public async Task CategoryGetByIdReturnsNotFoundWhenMissing()
    {
        using var factory = new SqliteTestContextFactory();
        using var context = factory.CreateContext();
        var service = new CategoryService(context, NullLogger<CategoryService>.Instance);

        var result = await service.GetByIdAsync(9999);

        Assert.Equal((int)HttpStatusCode.NotFound, result.StatusCode);
        Assert.Null(result.Data);
        Assert.Contains("Category not found", result.Description);
    }

    [Fact]
    public async Task CategoryCreatePersistsCategory()
    {
        using var factory = new SqliteTestContextFactory();
        using var context = factory.CreateContext();
        var service = new CategoryService(context, NullLogger<CategoryService>.Instance);

        var response = await service.CreateAsync(new CategoryInsertDto { Name = "Wearables" });

        Assert.Equal((int)HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, await context.Categories.CountAsync());
        Assert.True(await context.Categories.AnyAsync(x => x.Name == "Wearables"));
    }

    [Fact]
    public async Task CategoryUpdateChangesStoredName()
    {
        using var factory = new SqliteTestContextFactory();
        using var context = factory.CreateContext();
        var category = new Category { Name = "Old Name" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        var service = new CategoryService(context, NullLogger<CategoryService>.Instance);

        var response = await service.UpdateAsync(category.Id, new CategoryUpdateDto { Id = category.Id, Name = "New Name" });

        Assert.Equal((int)HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("New Name", (await context.Categories.FindAsync(category.Id))!.Name);
    }

    [Fact]
    public async Task CategoryDeleteRemovesExistingEntity()
    {
        using var factory = new SqliteTestContextFactory();
        using var context = factory.CreateContext();
        var category = new Category { Name = "Disposable" };
        context.Categories.Add(category);
        await context.SaveChangesAsync();
        var service = new CategoryService(context, NullLogger<CategoryService>.Instance);

        var response = await service.DeleteAsync(category.Id);

        Assert.Equal((int)HttpStatusCode.OK, response.StatusCode);
        Assert.False(await context.Categories.AnyAsync(x => x.Id == category.Id));
    }

    [Fact]
    public async Task CategoryDeleteReturnsNotFoundForMissingEntity()
    {
        using var factory = new SqliteTestContextFactory();
        using var context = factory.CreateContext();
        var service = new CategoryService(context, NullLogger<CategoryService>.Instance);

        var response = await service.DeleteAsync(404);

        Assert.Equal((int)HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Category not found", response.Description);
    }

    [Fact]
    public async Task BrandGetByIdReturnsMappedDto()
    {
        using var factory = new SqliteTestContextFactory();
        using var context = factory.CreateContext();
        var brand = new Brand { Name = "Acme", LogoUrl = "/logos/acme.png" };
        context.Brands.Add(brand);
        await context.SaveChangesAsync();
        var service = new BrandService(context, NullLogger<BrandService>.Instance);

        var response = await service.GetByIdAsync(brand.Id);

        Assert.Equal((int)HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(response.Data);
        Assert.Equal("Acme", response.Data!.Name);
        Assert.Equal("/logos/acme.png", response.Data.LogoUrl);
    }

    [Fact]
    public async Task BannerGetAllFiltersByTitleAndOrdersNewestFirst()
    {
        using var factory = new SqliteTestContextFactory();
        using var context = factory.CreateContext();
        context.Banners.AddRange(
            new Banner { Title = "Spring Sale", ImageUrl = "/1.png", CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Banner { Title = "Spring New Arrivals", ImageUrl = "/2.png", CreatedAt = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Banner { Title = "Winter Sale", ImageUrl = "/3.png", CreatedAt = new DateTime(2024, 12, 1, 0, 0, 0, DateTimeKind.Utc) });
        await context.SaveChangesAsync();
        var service = new BannerService(context, NullLogger<BannerService>.Instance);

        PagedResult<BannerGetDto> response = await service.GetAllAsync(
            new BannerFilterDto { Title = "Spring" },
            new PagedQuery { PageNumber = 1, PageSize = 10 });

        Assert.Equal(2, response.TotalCount);
        Assert.Equal(2, response.Items.Count);
        Assert.Equal("Spring New Arrivals", response.Items[0].Title);
        Assert.All(response.Items, x => Assert.Contains("Spring", x.Title));
    }
}
