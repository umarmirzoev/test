public class OrderItemService : IOrderItemService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<OrderItemService> _logger;

    public OrderItemService(
        ApplicationDbContext context,
        ILogger<OrderItemService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> AddAsync(OrderItemInsertDto dto)
    {
        try
        {
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null)
                return new Response<string>(
                    HttpStatusCode.BadRequest, "Product not found");

            var orderItem = new OrderItem
            {
                OrderId = dto.OrderId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                Price = product.Price
            };

            _context.OrderItems.Add(orderItem);
            await _context.SaveChangesAsync();

            return new Response<string>(
                HttpStatusCode.OK, "Order item added");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Add OrderItem failed");
            return new Response<string>(
                HttpStatusCode.InternalServerError, "Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        try
        {
            var item = await _context.OrderItems.FindAsync(id);
            if (item == null)
                return new Response<string>(
                    HttpStatusCode.NotFound, "Not found");

            _context.OrderItems.Remove(item);
            await _context.SaveChangesAsync();

            return new Response<string>(
                HttpStatusCode.OK, "Deleted");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete OrderItem failed");
            return new Response<string>(
                HttpStatusCode.InternalServerError, "Error");
        }
    }
}