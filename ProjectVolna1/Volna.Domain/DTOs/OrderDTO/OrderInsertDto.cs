    public class OrderInsertDto
    {
        public string UserId { get; set; } = string.Empty;
        public List<OrderItemInsertDto> Items { get; set; } = new();
    }
