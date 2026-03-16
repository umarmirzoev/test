using System.Net;
using Domain.Common;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApi.Responses;

public class BrandService : IBrandService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BrandService> _logger;

    public BrandService(ApplicationDbContext context, ILogger<BrandService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> CreateAsync(BrandInsertDto dto)
    {
        try
        {
            _context.Brands.Add(new Brand { Name = dto.Name, LogoUrl = dto.LogoUrl });
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Brand created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create brand failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Create brand failed");
        }
    }

    public async Task<Response<BrandGetDto>> GetByIdAsync(int id)
    {
        var brand = await _context.Brands.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (brand == null)
            return new Response<BrandGetDto>(HttpStatusCode.NotFound, "Brand not found");

        return new Response<BrandGetDto>(HttpStatusCode.OK, "OK", new BrandGetDto
        {
            Id = brand.Id,
            Name = brand.Name,
            LogoUrl = brand.LogoUrl
        });
    }

    public async Task<PagedResult<BrandGetDto>> GetAllAsync(PagedQuery pagedQuery)
    {
        var page = Math.Max(1, pagedQuery.PageNumber);
        var size = Math.Max(1, pagedQuery.PageSize);

        var query = _context.Brands.AsNoTracking().OrderBy(x => x.Id);
        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new BrandGetDto { Id = x.Id, Name = x.Name, LogoUrl = x.LogoUrl })
            .ToListAsync();

        return new PagedResult<BrandGetDto>
        {
            Items = items,
            Page = page,
            PageSize = size,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)size)
        };
    }

    public async Task<Response<string>> UpdateAsync(int id, BrandUpdateDto dto)
    {
        var brand = await _context.Brands.FindAsync(id);
        if (brand == null)
            return new Response<string>(HttpStatusCode.NotFound, "Brand not found");

        brand.Name = dto.Name;
        brand.LogoUrl = dto.LogoUrl;
        await _context.SaveChangesAsync();

        return new Response<string>(HttpStatusCode.OK, "Brand updated");
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        var brand = await _context.Brands.FindAsync(id);
        if (brand == null)
            return new Response<string>(HttpStatusCode.NotFound, "Brand not found");

        _context.Brands.Remove(brand);
        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Brand deleted");
    }
}
