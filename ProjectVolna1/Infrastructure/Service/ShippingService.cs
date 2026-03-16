using System.Net;
using Domain.Common;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApi.Responses;

public class ShippingService : IShippingService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ShippingService> _logger;

    public ShippingService(ApplicationDbContext context, ILogger<ShippingService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> CreateAsync(ShippingInsertDto dto)
    {
        try
        {
            _context.Shippings.Add(new Shipping { Name = dto.Name, Price = dto.Price, EstimatedDays = dto.EstimatedDays });
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Shipping created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create shipping failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Create shipping failed");
        }
    }

    public async Task<Response<ShippingGetDto>> GetByIdAsync(int id)
    {
        var shipping = await _context.Shippings.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (shipping == null)
            return new Response<ShippingGetDto>(HttpStatusCode.NotFound, "Shipping not found");

        return new Response<ShippingGetDto>(HttpStatusCode.OK, "OK", Map(shipping));
    }

    public async Task<PagedResult<ShippingGetDto>> GetAllAsync(ShippingFilterDto filterDto, PagedQuery pagedQuery)
    {
        var page = Math.Max(1, pagedQuery.PageNumber);
        var size = Math.Max(1, pagedQuery.PageSize);

        IQueryable<Shipping> query = _context.Shippings.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filterDto.Name))
            query = query.Where(x => x.Name.Contains(filterDto.Name));
        if (filterDto.MinPrice.HasValue)
            query = query.Where(x => x.Price >= filterDto.MinPrice.Value);
        if (filterDto.MaxPrice.HasValue)
            query = query.Where(x => x.Price <= filterDto.MaxPrice.Value);

        var total = await query.CountAsync();
        var items = await query.OrderBy(x => x.Id).Skip((page - 1) * size).Take(size).ToListAsync();

        return new PagedResult<ShippingGetDto>
        {
            Items = items.Select(Map).ToList(),
            Page = page,
            PageSize = size,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)size)
        };
    }

    public async Task<Response<string>> UpdateAsync(int id, ShippingUpdateDto dto)
    {
        var shipping = await _context.Shippings.FindAsync(id);
        if (shipping == null)
            return new Response<string>(HttpStatusCode.NotFound, "Shipping not found");

        shipping.Name = dto.Name;
        shipping.Price = dto.Price;
        shipping.EstimatedDays = dto.EstimatedDays;
        await _context.SaveChangesAsync();

        return new Response<string>(HttpStatusCode.OK, "Shipping updated");
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        var shipping = await _context.Shippings.FindAsync(id);
        if (shipping == null)
            return new Response<string>(HttpStatusCode.NotFound, "Shipping not found");

        _context.Shippings.Remove(shipping);
        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Shipping deleted");
    }

    private static ShippingGetDto Map(Shipping shipping)
    {
        return new ShippingGetDto
        {
            Id = shipping.Id,
            Name = shipping.Name,
            Price = shipping.Price,
            EstimatedDays = shipping.EstimatedDays
        };
    }
}
