public class NewsService : INewsService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<NewsService> _logger;

    public NewsService(ApplicationDbContext context, ILogger<NewsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> AddAsync(NewsInsertDto dto)
    {
        try
        {
            var news = new News
            {
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow
            };

            _context.News.Add(news);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "News created");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Add News failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Error");
        }
    }

    public async Task<PagedResult<News>> GetAll(PagedQuery query)
    {
        var page = query.PageNumber <= 0 ? 1 : query.PageNumber;
        var pageSize = query.PageSize <= 0 ? 10 : query.PageSize;

        var data = _context.News.AsNoTracking();

        var total = await data.CountAsync();

        var items = await data
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<News>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)pageSize)
        };
    }
}