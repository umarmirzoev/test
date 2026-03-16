    public class ProductGetDto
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
        public DateTime CreatedAt { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string SubCategoryName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
    }
