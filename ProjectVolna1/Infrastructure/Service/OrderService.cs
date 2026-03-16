using System.Net;
using Domain.Common;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WebApi.Responses;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<OrderService> _logger;

    public OrderService(ApplicationDbContext context, ILogger<OrderService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> CreateAsync(OrderInsertDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.UserId))
                return new Response<string>(HttpStatusCode.BadRequest, "UserId is required");

            var order = new Order
            {
                UserId = dto.UserId,
                DeliveryAddress = string.Empty,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            decimal total = 0;
            foreach (var item in dto.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null)
                    continue;

                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = product.Price
                };

                total += product.Price * item.Quantity;
                _context.OrderItems.Add(orderItem);
            }

            order.TotalPrice = total;
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Order created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create order failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Create order failed");
        }
    }

    public async Task<Response<string>> CheckoutAsync(CheckoutDto dto)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems!)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.Id == dto.CartId && c.UserId == dto.UserId);

        if (cart == null)
            return new Response<string>(HttpStatusCode.NotFound, "Cart not found");

        if (cart.CartItems == null || cart.CartItems.Count == 0)
            return new Response<string>(HttpStatusCode.BadRequest, "Cart is empty");

        var order = new Order
        {
            UserId = dto.UserId,
            ShippingId = dto.ShippingId,
            DeliveryAddress = dto.DeliveryAddress ?? string.Empty,
            CustomerComment = dto.Comment,
            CreatedAt = DateTime.UtcNow,
            Status = "Pending"
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        decimal total = 0;
        foreach (var cartItem in cart.CartItems)
        {
            var price = cartItem.Product?.Price ?? 0;
            total += price * cartItem.Quantity;
            _context.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = cartItem.ProductId,
                Quantity = cartItem.Quantity,
                Price = price
            });
        }

        order.TotalPrice = total;
        _context.CartItems.RemoveRange(cart.CartItems);
        await _context.SaveChangesAsync();

        return new Response<string>(HttpStatusCode.OK, "Checkout completed");
    }

    public async Task<Response<OrderGetDto>> GetByIdAsync(string id)
    {
        if (!int.TryParse(id, out var orderId))
            return new Response<OrderGetDto>(HttpStatusCode.BadRequest, "Invalid order id");

        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems!)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null)
            return new Response<OrderGetDto>(HttpStatusCode.NotFound, "Order not found");

        return new Response<OrderGetDto>(HttpStatusCode.OK, "OK", Map(order));
    }

    public async Task<PagedResult<OrderGetDto>> GetUserOrdersAsync(string userId, OrderFilterDto filter, PagedQuery pagedQuery)
    {
        filter.UserId = userId;

        return await GetAllAsync(filter, pagedQuery);
    }

    public async Task<PagedResult<OrderGetDto>> GetAllAsync(OrderFilterDto filter, PagedQuery pagedQuery)
    {
        var page = Math.Max(1, pagedQuery.PageNumber);
        var size = Math.Max(1, pagedQuery.PageSize);

        IQueryable<Order> query = _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems!)
            .ThenInclude(i => i.Product);

        if (!string.IsNullOrWhiteSpace(filter.UserId))
            query = query.Where(o => o.UserId == filter.UserId);

        if (!string.IsNullOrWhiteSpace(filter.Status))
            query = query.Where(o => o.Status == filter.Status);

        if (filter.FromDate.HasValue)
            query = query.Where(o => o.CreatedAt >= filter.FromDate.Value);

        if (filter.ToDate.HasValue)
            query = query.Where(o => o.CreatedAt <= filter.ToDate.Value);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<OrderGetDto>
        {
            Items = items.Select(Map).ToList(),
            Page = page,
            PageSize = size,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)size)
        };
    }

    public async Task<Response<string>> UpdateStatusAsync(string id, string status)
    {
        if (!int.TryParse(id, out var orderId))
            return new Response<string>(HttpStatusCode.BadRequest, "Invalid order id");

        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
            return new Response<string>(HttpStatusCode.NotFound, "Order not found");

        order.Status = string.IsNullOrWhiteSpace(status) ? order.Status : status;
        await _context.SaveChangesAsync();

        return new Response<string>(HttpStatusCode.OK, "Order status updated");
    }

    public async Task<Response<string>> DeleteAsync(string id)
    {
        if (!int.TryParse(id, out var orderId))
            return new Response<string>(HttpStatusCode.BadRequest, "Invalid order id");

        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
            return new Response<string>(HttpStatusCode.NotFound, "Order not found");

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return new Response<string>(HttpStatusCode.OK, "Order deleted");
    }

    private static OrderGetDto Map(Order order)
    {
        return new OrderGetDto
        {
            Id = order.Id,
            UserName = $"User-{order.UserId}",
            DeliveryAddress = order.DeliveryAddress,
            CustomerComment = order.CustomerComment,
            TotalPrice = order.TotalPrice,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            Items = (order.OrderItems ?? []).Select(i => new OrderItemGetDto
            {
                ProductId = i.ProductId,
                ProductName = i.Product?.Name ?? string.Empty,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };
    }
}
