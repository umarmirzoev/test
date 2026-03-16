public class CityService : ICityService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CityService> _logger;

    public CityService(ApplicationDbContext context, ILogger<CityService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Response<string>> AddAsync(CityInsertDto dto)
    {
        try
        {
            var city = new City { Name = dto.Name };

            _context.Cities.Add(city);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "City added");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Add City failed");
            return new Response<string>(HttpStatusCode.InternalServerError, "Error");
        }
    }
}