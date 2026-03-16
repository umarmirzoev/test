public class CommentService : ICommentService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CommentService> _logger;

    public CommentService(ApplicationDbContext context, ILogger<CommentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> AddAsync(CommentInsertDto dto)
    {
        try
        {
            var comment = new Comment
            {
                ProductId = dto.ProductId,
                UserId = dto.UserId,
                Text = dto.Text,
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Comment added");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Add Comment failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Error");
        }
    }
}