using System.Net;
using Domain.Common;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApi.Responses;

public class WishlistService : IWishlistService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<WishlistService> _logger;

    public WishlistService(ApplicationDbContext context, ILogger<WishlistService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> AddAsync(WishlistInsertDto dto)
    {
        try
        {
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null)
                return new Response<string>(HttpStatusCode.BadRequest, "Product not found");

            var wishlist = await _context.Wishlists.FirstOrDefaultAsync(x => x.UserId == dto.UserId);
            if (wishlist == null)
            {
                wishlist = new Wishlist { UserId = dto.UserId };
                _context.Wishlists.Add(wishlist);
                await _context.SaveChangesAsync();
            }

            var exists = await _context.WishlistItems.AnyAsync(x => x.WishlistId == wishlist.Id && x.ProductId == dto.ProductId);
            if (exists)
                return new Response<string>(HttpStatusCode.OK, "Already in wishlist");

            _context.WishlistItems.Add(new WishlistItem { WishlistId = wishlist.Id, ProductId = dto.ProductId, CreatedAt = DateTime.UtcNow });
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Added to wishlist");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Add wishlist failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Add wishlist failed");
        }
    }

    public async Task<Response<string>> RemoveAsync(int id)
    {
        var item = await _context.WishlistItems.FindAsync(id);
        if (item == null)
            return new Response<string>(HttpStatusCode.NotFound, "Wishlist item not found");

        _context.WishlistItems.Remove(item);
        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Removed");
    }

    public async Task<PagedResult<WishlistGetDto>> GetUserWishlistAsync(string userId, PagedQuery pagedQuery)
    {
        return await GetAllAsync(new WishlistFilterDto { UserId = userId }, pagedQuery);
    }

    public async Task<PagedResult<WishlistGetDto>> GetAllAsync(WishlistFilterDto filter, PagedQuery pagedQuery)
    {
        var page = Math.Max(1, pagedQuery.PageNumber);
        var size = Math.Max(1, pagedQuery.PageSize);

        var query = _context.WishlistItems
            .AsNoTracking()
            .Include(i => i.Product)
            .Include(i => i.Wishlist)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.UserId))
            query = query.Where(x => x.Wishlist != null && x.Wishlist.UserId == filter.UserId);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new WishlistGetDto
            {
                Id = x.Id,
                UserName = x.Wishlist != null ? $"User-{x.Wishlist.UserId}" : string.Empty,
                ProductId = x.ProductId,
                ProductName = x.Product != null ? x.Product.Name : string.Empty,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return new PagedResult<WishlistGetDto>
        {
            Items = items,
            Page = page,
            PageSize = size,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)size)
        };
    }

    public async Task<Response<WishlistGetDto>> GetByIdAsync(WishlistFilterDto filter, PagedQuery pagedQuery)
    {
        var list = await GetAllAsync(filter, pagedQuery);
        var first = list.Items.FirstOrDefault();
        if (first == null)
            return new Response<WishlistGetDto>(HttpStatusCode.NotFound, "Wishlist item not found");

        return new Response<WishlistGetDto>(HttpStatusCode.OK, "OK", first);
    }

    public async Task<Response<string>> UpdateAsync(string userId, WishlistUpdateDto dto)
    {
        var item = await _context.WishlistItems.Include(x => x.Wishlist).FirstOrDefaultAsync(x => x.Id == dto.Id);
        if (item == null)
            return new Response<string>(HttpStatusCode.NotFound, "Wishlist item not found");

        if (item.Wishlist?.UserId != userId)
            return new Response<string>(HttpStatusCode.Forbidden, "Access denied");

        item.ProductId = dto.ProductId;
        await _context.SaveChangesAsync();

        return new Response<string>(HttpStatusCode.OK, "Wishlist item updated");
    }

    public async Task<Response<string>> DeleteAsync(string userId)
    {
        var wishlists = await _context.Wishlists.Where(w => w.UserId == userId).Select(w => w.Id).ToListAsync();
        var items = await _context.WishlistItems.Where(i => wishlists.Contains(i.WishlistId)).ToListAsync();

        if (items.Count > 0)
            _context.WishlistItems.RemoveRange(items);

        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Wishlist cleared");
    }
}
