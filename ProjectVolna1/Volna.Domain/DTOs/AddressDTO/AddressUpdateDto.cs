    public class AddressUpdateDto
    {
        public int Id { get; set; }
        public int CityId { get; set; }
        public string Street { get; set; } = string.Empty;
        public string Building { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
    }