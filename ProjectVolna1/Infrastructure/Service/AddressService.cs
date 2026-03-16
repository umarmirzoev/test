using System.Net;
using Domain.Common;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApi.Responses;

public class AddressService : IAddressService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AddressService> _logger;

    public AddressService(ApplicationDbContext context, ILogger<AddressService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> CreateAsync(AddressInsertDto dto)
    {
        try
        {
            _context.Addresses.Add(new Address
            {
                UserId = dto.UserId,
                CityId = dto.CityId,
                Street = dto.Street,
                Building = dto.Building,
                ZipCode = dto.ZipCode
            });
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Address created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create address failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Create address failed");
        }
    }

    public async Task<Response<AddressGetDto>> GetByIdAsync(int id)
    {
        var address = await _context.Addresses
            .AsNoTracking()
            .Include(a => a.City)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (address == null)
            return new Response<AddressGetDto>(HttpStatusCode.NotFound, "Address not found");

        return new Response<AddressGetDto>(HttpStatusCode.OK, "OK", Map(address));
    }

    public async Task<PagedResult<AddressGetDto>> GetUserAddressesAsync(string userId, PagedQuery pagedQuery)
    {
        return await GetAllAsync(new AddressFilterDto { UserId = userId }, pagedQuery);
    }

    public async Task<PagedResult<AddressGetDto>> GetAllAsync(AddressFilterDto filterDto, PagedQuery pagedQuery)
    {
        var page = Math.Max(1, pagedQuery.PageNumber);
        var size = Math.Max(1, pagedQuery.PageSize);

        IQueryable<Address> query = _context.Addresses
            .AsNoTracking()
            .Include(a => a.City);

        if (!string.IsNullOrWhiteSpace(filterDto.UserId))
            query = query.Where(a => a.UserId == filterDto.UserId);

        if (filterDto.CityId > 0)
            query = query.Where(a => a.CityId == filterDto.CityId);

        if (!string.IsNullOrWhiteSpace(filterDto.Street))
            query = query.Where(a => a.Street.Contains(filterDto.Street));

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(a => a.Id)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<AddressGetDto>
        {
            Items = items.Select(Map).ToList(),
            Page = page,
            PageSize = size,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)size)
        };
    }

    public async Task<Response<string>> UpdateAsync(int id, AddressUpdateDto dto)
    {
        var address = await _context.Addresses.FindAsync(id);
        if (address == null)
            return new Response<string>(HttpStatusCode.NotFound, "Address not found");

        address.CityId = dto.CityId;
        address.Street = dto.Street;
        address.Building = dto.Building;
        address.ZipCode = dto.ZipCode;

        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Address updated");
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        var address = await _context.Addresses.FindAsync(id);
        if (address == null)
            return new Response<string>(HttpStatusCode.NotFound, "Address not found");

        _context.Addresses.Remove(address);
        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Address deleted");
    }

    private static AddressGetDto Map(Address address)
    {
        return new AddressGetDto
        {
            Id = address.Id,
            UserName = address.UserId,
            CityName = address.City?.Name ?? string.Empty,
            Street = address.Street,
            Building = address.Building,
            ZipCode = address.ZipCode
        };
    }
}
