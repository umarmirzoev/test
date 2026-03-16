public class ReviewService : IReviewService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ReviewService> _logger;

    public ReviewService(ApplicationDbContext context, ILogger<ReviewService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> AddAsync(ReviewInsertDto dto)
    {
        try
        {
            var review = new Review
            {
                ProductId = dto.ProductId,
                UserId = dto.UserId,
                Rating = dto.Rating,
                Comment = dto.Comment
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Review added");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Add Review failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Something went wrong");
        }
    }

    public async Task<PagedResult<Review>> GetReviews(ReviewFilter filter, PagedQuery pagedQuery)
    {
        var page = pagedQuery.PageNumber <= 0 ? 1 : pagedQuery.PageNumber;
        var pageSize = pagedQuery.PageSize <= 0 ? 10 : pagedQuery.PageSize;

        IQueryable<Review> query = _context.Reviews
            .AsNoTracking()
            .Include(r => r.Product);

        if (filter?.ProductId != null)
            query = query.Where(r => r.ProductId == filter.ProductId);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Review>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }
}