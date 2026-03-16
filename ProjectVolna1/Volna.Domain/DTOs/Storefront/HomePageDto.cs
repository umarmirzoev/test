public class HomePageDto
{
    public List<BannerGetDto> Banners { get; set; } = new();
    public List<PromotionGetDto> Promotions { get; set; } = new();
    public List<CategoryGetDto> Categories { get; set; } = new();
    public List<ProductGetDto> PopularProducts { get; set; } = new();
    public List<ProductGetDto> NewProducts { get; set; } = new();
}
