using System.Net;
using Domain.Common;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApi.Responses;

public class BannerService : IBannerService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BannerService> _logger;

    public BannerService(ApplicationDbContext context, ILogger<BannerService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> CreateAsync(BannerInsertDto dto)
    {
        try
        {
            _context.Banners.Add(new Banner
            {
                Title = dto.Title,
                ImageUrl = dto.ImageUrl,
                Link = dto.Link,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Banner created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create banner failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Create banner failed");
        }
    }

    public async Task<Response<BannerGetDto>> GetByIdAsync(int id)
    {
        var banner = await _context.Banners.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (banner == null)
            return new Response<BannerGetDto>(HttpStatusCode.NotFound, "Banner not found");

        return new Response<BannerGetDto>(HttpStatusCode.OK, "OK", Map(banner));
    }

    public async Task<PagedResult<BannerGetDto>> GetAllAsync(BannerFilterDto filter, PagedQuery pagedQuery)
    {
        var page = Math.Max(1, pagedQuery.PageNumber);
        var size = Math.Max(1, pagedQuery.PageSize);

        IQueryable<Banner> query = _context.Banners.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Title))
            query = query.Where(x => x.Title.Contains(filter.Title));

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<BannerGetDto>
        {
            Items = items.Select(Map).ToList(),
            Page = page,
            PageSize = size,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)size)
        };
    }

    public async Task<Response<string>> UpdateAsync(int id, BannerUpdateDto dto)
    {
        var banner = await _context.Banners.FindAsync(id);
        if (banner == null)
            return new Response<string>(HttpStatusCode.NotFound, "Banner not found");

        banner.Title = dto.Title;
        banner.ImageUrl = dto.ImageUrl;
        banner.Link = dto.Link;

        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Banner updated");
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        var banner = await _context.Banners.FindAsync(id);
        if (banner == null)
            return new Response<string>(HttpStatusCode.NotFound, "Banner not found");

        _context.Banners.Remove(banner);
        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Banner deleted");
    }

    public async Task<Response<List<BannerGetDto>>> GetActiveBannersAsync()
    {
        var banners = await _context.Banners
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Take(10)
            .ToListAsync();

        return new Response<List<BannerGetDto>>(HttpStatusCode.OK, "OK", banners.Select(Map).ToList());
    }

    private static BannerGetDto Map(Banner banner)
    {
        return new BannerGetDto
        {
            Id = banner.Id,
            Title = banner.Title,
            ImageUrl = banner.ImageUrl,
            Link = banner.Link,
            CreatedAt = banner.CreatedAt
        };
    }
}
