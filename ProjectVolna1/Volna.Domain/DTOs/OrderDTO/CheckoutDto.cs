public class CheckoutDto
{
    public string UserId { get; set; } = string.Empty;
    public int CartId { get; set; }
    public int? ShippingId { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? Comment { get; set; }
}
