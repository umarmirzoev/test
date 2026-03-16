using System.Net;
using Domain.Common;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApi.Responses;

public class CartService : ICartService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CartService> _logger;

    public CartService(ApplicationDbContext context, ILogger<CartService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> CreateAsync(CartInsertDto dto)
    {
        try
        {
            var existing = await _context.Carts.FirstOrDefaultAsync(c => c.UserId == dto.UserId);
            if (existing != null)
                return new Response<string>(HttpStatusCode.OK, "Cart already exists");

            _context.Carts.Add(new Cart { UserId = dto.UserId });
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Cart created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create cart failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Create cart failed");
        }
    }

    public async Task<Response<CartGetDto>> GetByIdAsync(int id)
    {
        var cart = await _context.Carts
            .AsNoTracking()
            .Include(c => c.CartItems!)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cart == null)
            return new Response<CartGetDto>(HttpStatusCode.NotFound, "Cart not found");

        return new Response<CartGetDto>(HttpStatusCode.OK, "OK", Map(cart));
    }

    public async Task<Response<CartGetDto>> GetAllAsync(CartFilterDto filterDto, PagedQuery pagedQuery)
    {
        IQueryable<Cart> query = _context.Carts
            .AsNoTracking()
            .Include(c => c.CartItems!)
            .ThenInclude(i => i.Product);

        if (!string.IsNullOrWhiteSpace(filterDto.UserId))
            query = query.Where(c => c.UserId == filterDto.UserId);

        var page = Math.Max(1, pagedQuery.PageNumber);
        var size = Math.Max(1, pagedQuery.PageSize);

        var cart = await query
            .OrderByDescending(c => c.Id)
            .Skip((page - 1) * size)
            .Take(1)
            .FirstOrDefaultAsync();

        if (cart == null)
            return new Response<CartGetDto>(HttpStatusCode.NotFound, "Cart not found");

        return new Response<CartGetDto>(HttpStatusCode.OK, "OK", Map(cart));
    }

    public async Task<Response<string>> UpdateAsync(int id, CartUpdateDto dto)
    {
        var cart = await _context.Carts.Include(c => c.CartItems).FirstOrDefaultAsync(c => c.Id == id);
        if (cart == null)
            return new Response<string>(HttpStatusCode.NotFound, "Cart not found");

        foreach (var item in dto.Items)
        {
            var cartItem = cart.CartItems?.FirstOrDefault(x => x.Id == item.Id);
            if (cartItem != null)
                cartItem.Quantity = item.Quantity;
        }

        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Cart updated");
    }

    public async Task<Response<string>> AddItemAsync(CartItemInsertDto dto)
    {
        var cart = await _context.Carts.Include(c => c.CartItems).FirstOrDefaultAsync(c => c.Id == dto.CartId);
        if (cart == null)
            return new Response<string>(HttpStatusCode.NotFound, "Cart not found");

        var product = await _context.Products.FindAsync(dto.ProductId);
        if (product == null)
            return new Response<string>(HttpStatusCode.NotFound, "Product not found");

        if (dto.Quantity <= 0)
            return new Response<string>(HttpStatusCode.BadRequest, "Quantity should be greater than zero");

        var existing = cart.CartItems?.FirstOrDefault(x => x.ProductId == dto.ProductId);
        if (existing != null)
            existing.Quantity += dto.Quantity;
        else
        {
            _context.CartItems.Add(new CartItem
            {
                CartId = dto.CartId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            });
        }

        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Cart item added");
    }

    public async Task<Response<string>> UpdateItemAsync(int cartItemId, CartItemUpdateDto dto)
    {
        var item = await _context.CartItems.FindAsync(cartItemId);
        if (item == null)
            return new Response<string>(HttpStatusCode.NotFound, "Cart item not found");

        if (dto.Quantity <= 0)
            return new Response<string>(HttpStatusCode.BadRequest, "Quantity should be greater than zero");

        item.Quantity = dto.Quantity;
        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Cart item updated");
    }

    public async Task<Response<string>> RemoveItemAsync(int cartItemId)
    {
        var item = await _context.CartItems.FindAsync(cartItemId);
        if (item == null)
            return new Response<string>(HttpStatusCode.NotFound, "Cart item not found");

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Cart item removed");
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        var cart = await _context.Carts.FindAsync(id);
        if (cart == null)
            return new Response<string>(HttpStatusCode.NotFound, "Cart not found");

        _context.Carts.Remove(cart);
        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Cart deleted");
    }

    public async Task<Response<CartGetDto>> GetUserCartAsync(string userId)
    {
        var cart = await _context.Carts
            .AsNoTracking()
            .Include(c => c.CartItems!)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
            return new Response<CartGetDto>(HttpStatusCode.NotFound, "Cart not found");

        return new Response<CartGetDto>(HttpStatusCode.OK, "OK", Map(cart));
    }

    public async Task<Response<string>> ClearCartAsync(string userId)
    {
        var cart = await _context.Carts.Include(c => c.CartItems).FirstOrDefaultAsync(c => c.UserId == userId);
        if (cart == null)
            return new Response<string>(HttpStatusCode.NotFound, "Cart not found");

        if (cart.CartItems?.Any() == true)
            _context.CartItems.RemoveRange(cart.CartItems);

        await _context.SaveChangesAsync();
        return new Response<string>(HttpStatusCode.OK, "Cart cleared");
    }

    private static CartGetDto Map(Cart cart)
    {
        return new CartGetDto
        {
            Id = cart.Id,
            UserName = cart.User?.FullName ?? cart.UserId,
            Items = (cart.CartItems ?? []).Select(i => new CartItemGetDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? string.Empty,
                Price = i.Product?.Price ?? 0,
                Quantity = i.Quantity
            }).ToList()
        };
    }
}
