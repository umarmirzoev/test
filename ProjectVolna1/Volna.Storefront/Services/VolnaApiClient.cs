using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Forms;
using Volna.Storefront.Models;

namespace Volna.Storefront.Services;

public class VolnaApiClient
{
    private readonly HttpClient _http;
    private readonly JwtAuthStateProvider _authStateProvider;

    public VolnaApiClient(HttpClient http, JwtAuthStateProvider authStateProvider)
    {
        _http = http;
        _authStateProvider = authStateProvider;
    }

    public async Task<ApiResponse<string>?> LoginAsync(LoginRequest request)
        => await PostAsync<LoginRequest, string>("api/Auth/login", request);

    public async Task<ApiResponse<string>?> RegisterAsync(RegisterRequest request)
        => await PostAsync<RegisterRequest, string>("api/Auth/register", request);

    public async Task<HomePageDto?> GetHomeAsync()
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(12));
            var response = await _http.GetFromJsonAsync<ApiResponse<HomePageDto>>("api/Storefront/home", cts.Token);
            return response?.Data ?? new HomePageDto();
        }
        catch
        {
            return new HomePageDto();
        }
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductFilterRequest request)
    {
        var query = new StringBuilder("api/Product?");
        query.Append($"Search={Uri.EscapeDataString(request.Search ?? string.Empty)}");
        query.Append($"&CategoryId={request.CategoryId}");
        query.Append($"&BrandId={request.BrandId}");
        query.Append($"&PageNumber={request.PageNumber}&PageSize={request.PageSize}");
        if (request.MinPrice.HasValue) query.Append($"&MinPrice={request.MinPrice.Value}");
        if (request.MaxPrice.HasValue) query.Append($"&MaxPrice={request.MaxPrice.Value}");
        if (request.InStock.HasValue) query.Append($"&InStock={request.InStock.Value}");
        if (!string.IsNullOrWhiteSpace(request.SortBy)) query.Append($"&SortBy={Uri.EscapeDataString(request.SortBy)}");

        return await _http.GetFromJsonAsync<PagedResult<ProductDto>>(query.ToString()) ?? new PagedResult<ProductDto>();
    }

    public async Task<ProductDto?> GetProductAsync(int id)
    {
        var response = await _http.GetFromJsonAsync<ApiResponse<ProductDto>>($"api/Product/{id}");
        return response?.Data;
    }

    public async Task<List<ProductImageDto>> GetProductImagesAsync(int id)
    {
        var response = await _http.GetFromJsonAsync<ApiResponse<List<ProductImageDto>>>($"api/Product/{id}/images");
        return response?.Data ?? new List<ProductImageDto>();
    }

    public async Task<List<ProductSpecDto>> GetProductSpecsAsync(int id)
    {
        var response = await _http.GetFromJsonAsync<ApiResponse<List<ProductSpecDto>>>($"api/Product/{id}/specifications");
        return response?.Data ?? new List<ProductSpecDto>();
    }

    public async Task<PagedResult<CategoryDto>> GetCategoriesAsync()
        => await _http.GetFromJsonAsync<PagedResult<CategoryDto>>("api/Category?PageNumber=1&PageSize=100") ?? new PagedResult<CategoryDto>();

    public async Task<PagedResult<BrandDto>> GetBrandsAsync()
        => await _http.GetFromJsonAsync<PagedResult<BrandDto>>("api/Brand?PageNumber=1&PageSize=100") ?? new PagedResult<BrandDto>();

    public async Task<ApiResponse<string>?> CreateCartAsync(string userId)
        => await PostAsync<object, string>("api/Cart", new { userId });

    public async Task<CartDto?> GetUserCartAsync(string userId)
    {
        var response = await _http.GetFromJsonAsync<ApiResponse<CartDto>>($"api/Cart/user/{userId}");
        return response?.Data;
    }

    public async Task<ApiResponse<string>?> AddCartItemAsync(int cartId, int productId, int quantity)
        => await PostAsync<object, string>("api/Cart/items", new { cartId, productId, quantity });

    public async Task<ApiResponse<string>?> RemoveCartItemAsync(int cartItemId)
        => await DeleteAsync<string>($"api/Cart/items/{cartItemId}");

    public async Task<ApiResponse<string>?> CheckoutAsync(string userId, int cartId, int? shippingId = null, string? deliveryAddress = null, string? comment = null)
        => await PostAsync<object, string>("api/Order/checkout", new { userId, cartId, shippingId, deliveryAddress, comment });

    public async Task<PagedResult<OrderDto>> GetMyOrdersAsync(string userId)
    {
        await SetAuthHeaderAsync();
        return await _http.GetFromJsonAsync<PagedResult<OrderDto>>($"api/Order?userId={Uri.EscapeDataString(userId)}&PageNumber=1&PageSize=50")
               ?? new PagedResult<OrderDto>();
    }

    public async Task<PagedResult<OrderDto>> GetAllOrdersAsync()
    {
        await SetAuthHeaderAsync();
        return await _http.GetFromJsonAsync<PagedResult<OrderDto>>("api/Order/admin?PageNumber=1&PageSize=100")
               ?? new PagedResult<OrderDto>();
    }

    public async Task<ApiResponse<string>?> UpdateOrderStatusAsync(int orderId, string status)
        => await PutAsync<object, string>($"api/Order/{orderId}", new { id = orderId, status });

    public async Task<PagedResult<WishlistDto>> GetWishlistAsync(string userId)
    {
        await SetAuthHeaderAsync();
        return await _http.GetFromJsonAsync<PagedResult<WishlistDto>>($"api/Wishlist/user/{Uri.EscapeDataString(userId)}?PageNumber=1&PageSize=100")
               ?? new PagedResult<WishlistDto>();
    }

    public async Task<ApiResponse<string>?> AddWishlistAsync(string userId, int productId)
        => await PostAsync<object, string>("api/Wishlist", new { userId, productId });

    public async Task<ApiResponse<string>?> RemoveWishlistItemAsync(int id)
        => await DeleteAsync<string>($"api/Wishlist/item/{id}");

    public async Task<PagedResult<AddressDto>> GetAddressesAsync(string userId)
    {
        await SetAuthHeaderAsync();
        return await _http.GetFromJsonAsync<PagedResult<AddressDto>>($"api/Address/user/{Uri.EscapeDataString(userId)}?PageNumber=1&PageSize=100")
               ?? new PagedResult<AddressDto>();
    }

    public async Task<ApiResponse<string>?> CreateAddressAsync(string userId, string street, string building, string zipCode)
        => await PostAsync<object, string>("api/Address", new { userId, cityId = 1, street, building, zipCode });

    public async Task<ApiResponse<string>?> DeleteAddressAsync(int id)
        => await DeleteAsync<string>($"api/Address/{id}");

    public async Task<PagedResult<BannerDto>> GetBannersAsync()
    {
        await SetAuthHeaderAsync();
        return await _http.GetFromJsonAsync<PagedResult<BannerDto>>("api/Banner?PageNumber=1&PageSize=100") ?? new PagedResult<BannerDto>();
    }

    public async Task<ApiResponse<string>?> CreateBannerAsync(string title, string imageUrl, string? link)
        => await PostAsync<object, string>("api/Banner", new { title, imageUrl, link });

    public async Task<ApiResponse<string>?> DeleteBannerAsync(int id)
        => await DeleteAsync<string>($"api/Banner/{id}");

    public async Task<PagedResult<PromotionDto>> GetPromotionsAsync()
    {
        await SetAuthHeaderAsync();
        return await _http.GetFromJsonAsync<PagedResult<PromotionDto>>("api/Promotion?PageNumber=1&PageSize=100") ?? new PagedResult<PromotionDto>();
    }

    public async Task<ApiResponse<string>?> CreatePromotionAsync(string title, string description, DateTime startDate, DateTime endDate, string? bannerImage)
        => await PostAsync<object, string>("api/Promotion", new { title, description, startDate, endDate, bannerImage });

    public async Task<ApiResponse<string>?> DeletePromotionAsync(int id)
        => await DeleteAsync<string>($"api/Promotion/{id}");

    public async Task<string?> UploadImageAsync(IBrowserFile file)
    {
        await SetAuthHeaderAsync();
        using var content = new MultipartFormDataContent();
        await using var stream = file.OpenReadStream(10_000_000);
        using var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
        content.Add(fileContent, "file", file.Name);

        var response = await _http.PostAsync("api/Media/upload-image", content);
        var payload = await response.Content.ReadFromJsonAsync<ApiResponse<string>>();
        return payload?.Data;
    }

    public async Task<ApiResponse<string>?> CreateCategoryAsync(string name)
        => await PostAsync<object, string>("api/Category", new { name });

    public async Task<ApiResponse<string>?> CreateBrandAsync(string name, string logoUrl)
        => await PostAsync<object, string>("api/Brand", new { name, logoUrl });

    public async Task<ApiResponse<string>?> CreateProductAsync(object payload)
        => await PostAsync<object, string>("api/Product", payload);

    public async Task<ApiResponse<string>?> UpdateProductAsync(int id, object payload)
        => await PutAsync<object, string>($"api/Product/{id}", payload);

    public async Task<ApiResponse<string>?> DeleteProductAsync(int id)
        => await DeleteAsync<string>($"api/Product/{id}");

    public async Task<string?> GetCurrentUserIdAsync()
    {
        var authState = await _authStateProvider.GetAuthenticationStateAsync();
        return authState.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
               ?? authState.User.FindFirst("nameid")?.Value
               ?? authState.User.FindFirst("sub")?.Value;
    }

    public async Task SetAuthHeaderAsync()
    {
        var token = await _authStateProvider.GetTokenAsync();
        _http.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(token)
            ? null
            : new AuthenticationHeaderValue("Bearer", token);
    }

    private async Task<ApiResponse<TResponse>?> PostAsync<TRequest, TResponse>(string url, TRequest payload)
    {
        await SetAuthHeaderAsync();
        var response = await _http.PostAsJsonAsync(url, payload);
        return await response.Content.ReadFromJsonAsync<ApiResponse<TResponse>>();
    }

    private async Task<ApiResponse<TResponse>?> PutAsync<TRequest, TResponse>(string url, TRequest payload)
    {
        await SetAuthHeaderAsync();
        var response = await _http.PutAsJsonAsync(url, payload);
        return await response.Content.ReadFromJsonAsync<ApiResponse<TResponse>>();
    }

    private async Task<ApiResponse<TResponse>?> DeleteAsync<TResponse>(string url)
    {
        await SetAuthHeaderAsync();
        var response = await _http.DeleteAsync(url);
        return await response.Content.ReadFromJsonAsync<ApiResponse<TResponse>>();
    }
}

public class BrandDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
}
