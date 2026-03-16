namespace Domain.Models;

 public class Product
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
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int BrandId { get; set; }
        public Brand? Brand { get; set; }
        public int? SubCategoryId { get; set; }
        public SubCategory? SubCategory { get; set; }

        public ICollection<OrderItem>? OrderItems { get; set; }
        public ICollection<WishlistItem>? WishlistItems { get; set; }
        public ICollection<Review>? Reviews { get; set; }
        public ICollection<ProductImage>? Images { get; set; }
        public ICollection<ProductSpecification>? Specifications { get; set; }
    }
