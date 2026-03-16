public class WishlistItemService : IWishlistItemService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<WishlistItemService> _logger;

    public WishlistItemService(ApplicationDbContext context, ILogger<WishlistItemService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> AddAsync(WishlistItemInsertDto dto)
    {
        try
        {
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null)
                return new Response<string>(HttpStatusCode.BadRequest, "Product not found");

            var item = new WishlistItem
            {
                WishlistId = dto.WishlistId,
                ProductId = dto.ProductId
            };

            _context.WishlistItems.Add(item);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Added to wishlist");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Add WishlistItem failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Something went wrong");
        }
    }

    public async Task<Response<string>> RemoveAsync(int id)
    {
        try
        {
            var item = await _context.WishlistItems.FindAsync(id);
            if (item == null)
                return new Response<string>(HttpStatusCode.NotFound, "Wishlist item not found");

            _context.WishlistItems.Remove(item);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Removed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Remove WishlistItem failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Something went wrong");
        }
    }
}