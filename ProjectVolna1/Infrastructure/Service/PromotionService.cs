using System.Net;
using Domain.Common;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApi.Responses;

public class PromotionService : IPromotionService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<PromotionService> _logger;

    public PromotionService(ApplicationDbContext context, ILogger<PromotionService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> CreateAsync(PromotionInsertDto dto)
    {
        try
        {
            _context.Promotions.Add(new Promotion
            {
                Title = dto.Title,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                BannerImage = dto.BannerImage
            });
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Promotion created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create promotion failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Create promotion failed");
        }
    }

    public async Task<PagedResult<PromotionGetDto>> GetActiveAsync(PagedQuery pagedQuery)
    {
        var now = DateTime.UtcNow;
        return await GetPaged(_context.Promotions.AsNoTracking().Where(x => x.StartDate <= now && x.EndDate >= now), pagedQuery);
    }

    public async Task<PagedResult<PromotionGetDto>> GetAllAsync(PromotionFilterDto filter, PagedQuery pagedQuery)
    {
        IQueryable<Promotion> query = _context.Promotions.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filter.Title))
            query = query.Where(x => x.Title.Contains(filter.Title));
        if (filter.ActiveFrom.HasValue)
            query = query.Where(x => x.EndDate >= filter.ActiveFrom.Value);
        if (filter.ActiveTo.HasValue)
            query = query.Where(x => x.StartDate <= filter.ActiveTo.Value);

        return await GetPaged(query, pagedQuery);
    }

    public async Task<Response<PromotionGetDto>> GetByIdAsync(int promotionId)
    {
        var promotion = await _context.Promotions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == promotionId);
        if (promotion == null)
            return new Response<PromotionGetDto>(HttpStatusCode.NotFound, "Promotion not found");

        return new Response<PromotionGetDto>(HttpStatusCode.OK, "OK", Map(promotion));
    }

    public async Task<Response<string>> UpdateAsync(int id, PromotionUpdateDto dto)
    {
        var promotion = await _context.Promotions.FindAsync(id);
        if (promotion == null)
            return new Response<string>(HttpStatusCode.NotFound, "Promotion not found");

        promotion.Title = dto.Title;
        promotion.Description = dto.Description;
        promotion.StartDate = dto.StartDate;
        promotion.EndDate = dto.EndDate;
        promotion.BannerImage = dto.BannerImage;

        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Promotion updated");
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        var promotion = await _context.Promotions.FindAsync(id);
        if (promotion == null)
            return new Response<string>(HttpStatusCode.NotFound, "Promotion not found");

        _context.Promotions.Remove(promotion);
        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Promotion deleted");
    }

    private static PromotionGetDto Map(Promotion promotion)
    {
        return new PromotionGetDto
        {
            Id = promotion.Id,
            Title = promotion.Title,
            Description = promotion.Description,
            StartDate = promotion.StartDate,
            EndDate = promotion.EndDate,
            BannerImage = promotion.BannerImage
        };
    }

    private async Task<PagedResult<PromotionGetDto>> GetPaged(IQueryable<Promotion> query, PagedQuery pagedQuery)
    {
        var page = Math.Max(1, pagedQuery.PageNumber);
        var size = Math.Max(1, pagedQuery.PageSize);
        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.StartDate)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<PromotionGetDto>
        {
            Items = items.Select(Map).ToList(),
            Page = page,
            PageSize = size,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)size)
        };
    }
}
