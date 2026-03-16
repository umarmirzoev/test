namespace Domain.Models;

 public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int? ShippingId { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;
        public string? CustomerComment { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<OrderItem>? OrderItems { get; set; }
    }
