public class MessageService : IMessageService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<MessageService> _logger;

    public MessageService(ApplicationDbContext context, ILogger<MessageService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> SendAsync(MessageInsertDto dto)
    {
        try
        {
            var message = new Message
            {
                UserId = dto.UserId,
                Text = dto.Text,
                CreatedAt = DateTime.UtcNow
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Message sent");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Send Message failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Error");
        }
    }
}