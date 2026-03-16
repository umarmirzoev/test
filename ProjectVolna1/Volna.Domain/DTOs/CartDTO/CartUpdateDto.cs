    public class CartUpdateDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public List<CartItemGetDto> Items { get; set; } = new();
    }
