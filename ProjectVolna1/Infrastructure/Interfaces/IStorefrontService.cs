using WebApi.Responses;

public interface IStorefrontService
{
    Task<Response<HomePageDto>> GetHomeAsync();
}
