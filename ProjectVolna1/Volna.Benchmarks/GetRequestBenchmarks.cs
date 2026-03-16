using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Toolchains.InProcess.NoEmit;
using Domain.Common;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

[Config(typeof(InProcessBenchmarkConfig))]
[MemoryDiagnoser]
public class GetRequestBenchmarks
{
    private SqliteConnection _connection = null!;
    private ApplicationDbContext _context = null!;
    private CategoryService _categoryService = null!;
    private BrandService _brandService = null!;
    private BannerService _bannerService = null!;

    [Params(100, 1000, 10000)]
    public int DatasetSize { get; set; }

    [GlobalSetup]
    public async Task GlobalSetup()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new ApplicationDbContext(options);
        await _context.Database.EnsureCreatedAsync();

        await SeedDataAsync();

        _categoryService = new CategoryService(_context, NullLogger<CategoryService>.Instance);
        _brandService = new BrandService(_context, NullLogger<BrandService>.Instance);
        _bannerService = new BannerService(_context, NullLogger<BannerService>.Instance);
    }

    [GlobalCleanup]
    public async Task GlobalCleanup()
    {
        await _context.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Benchmark]
    public Task GetCategories()
        => _categoryService.GetAllAsync(new PagedQuery { PageNumber = 1, PageSize = DatasetSize });

    [Benchmark]
    public Task GetBrands()
        => _brandService.GetAllAsync(new PagedQuery { PageNumber = 1, PageSize = DatasetSize });

    [Benchmark]
    public Task GetBanners()
        => _bannerService.GetAllAsync(new BannerFilterDto(), new PagedQuery { PageNumber = 1, PageSize = DatasetSize });

    private async Task SeedDataAsync()
    {
        var categories = Enumerable.Range(1, DatasetSize)
            .Select(i => new Category { Name = $"Category {i}" });
        var brands = Enumerable.Range(1, DatasetSize)
            .Select(i => new Brand { Name = $"Brand {i}", LogoUrl = $"/logos/{i}.png" });
        var banners = Enumerable.Range(1, DatasetSize)
            .Select(i => new Banner
            {
                Title = $"Banner {i}",
                ImageUrl = $"/images/{i}.png",
                Link = $"/catalog/{i}",
                CreatedAt = DateTime.UtcNow.AddMinutes(-i)
            });

        await _context.Categories.AddRangeAsync(categories);
        await _context.Brands.AddRangeAsync(brands);
        await _context.Banners.AddRangeAsync(banners);
        await _context.SaveChangesAsync();
    }
}

public sealed class InProcessBenchmarkConfig : ManualConfig
{
    public InProcessBenchmarkConfig()
    {
        AddJob(Job.Default.WithToolchain(InProcessNoEmitToolchain.Instance));
        AddLogger(ConsoleLogger.Default);
        AddExporter(MarkdownExporter.Console, CsvExporter.Default);
        AddColumnProvider(DefaultColumnProviders.Instance);
    }
}
