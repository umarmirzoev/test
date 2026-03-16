public class CartItemService : ICartItemService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CartItemService> _logger;

    public CartItemService(ApplicationDbContext context, ILogger<CartItemService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> AddCartItemAsync(CartItemInsertDto dto)
    {
        try
        {
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null)
                return new Response<string>(HttpStatusCode.BadRequest, "Product not found");

            var item = new CartItem
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                Price = product.Price,
                UserId = dto.UserId
            };

            _context.CartItems.Add(item);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Cart item added");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Add CartItem failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Something went wrong");
        }
    }

    public async Task<Response<CartItem>> GetCartItemBuyIdAsync(int id)
    {
        try
        {
            var item = await _context.CartItems
                .AsNoTracking()
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (item == null)
                return new Response<CartItem>(HttpStatusCode.NotFound, "Cart item not found");

            return new Response<CartItem>(HttpStatusCode.OK, "Success", item);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Get CartItem failed");
            return new Response<CartItem>(HttpStatusCode.InternalServerError, "Something went wrong");
        }
    }

    public async Task<PagedResult<CartItem>> GetCartItme(CartItemFiltres filter, PagedQuery pagedQuery)
    {
        var page = pagedQuery.PageNumber <= 0 ? 1 : pagedQuery.PageNumber;
        var pageSize = pagedQuery.PageSize <= 0 ? 10 : pagedQuery.PageSize;

        IQueryable<CartItem> query = _context.CartItems
            .AsNoTracking()
            .Include(c => c.Product);

        if (!string.IsNullOrEmpty(filter?.UserId))
            query = query.Where(c => c.UserId == filter.UserId);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<CartItem>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }

    public async Task<Response<string>> UpdateAsync(int id, CartItemUpdateDto dto)
    {
        try
        {
            var item = await _context.CartItems.FindAsync(id);
            if (item == null)
                return new Response<string>(HttpStatusCode.NotFound, "Cart item not found");

            item.Quantity = dto.Quantity;
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Updated");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update CartItem failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Something went wrong");
        }
    }

    public async Task<Response<string>> DeleteAsync(int id)
    {
        try
        {
            var item = await _context.CartItems.FindAsync(id);
            if (item == null)
                return new Response<string>(HttpStatusCode.NotFound, "Cart item not found");

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Deleted");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete CartItem failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Something went wrong");
        }
    }
}