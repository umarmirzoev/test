namespace Domain.Models;

    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Address>? Addresses { get; set; }
    }