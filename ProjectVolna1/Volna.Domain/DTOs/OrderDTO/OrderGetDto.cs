    public class OrderGetDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string DeliveryAddress { get; set; } = string.Empty;
        public string? CustomerComment { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<OrderItemGetDto> Items { get; set; } = new();
    }
