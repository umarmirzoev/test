namespace Domain.Models;

    public class Address
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int CityId { get; set; }
        public City? City { get; set; }
        public string Street { get; set; } = string.Empty;
        public string Building { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
    }
