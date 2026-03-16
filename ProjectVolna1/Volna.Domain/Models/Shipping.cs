namespace Domain.Models;

    public class Shipping
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int EstimatedDays { get; set; }
    }