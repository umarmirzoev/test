    public class ProductUpdateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int? DiscountPercent { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsInstallmentAvailable { get; set; }
        public int? InstallmentMonths { get; set; }
        public int StockQuantity { get; set; }
        public bool IsPopular { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public int BrandId { get; set; }
    }
