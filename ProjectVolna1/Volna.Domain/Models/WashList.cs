namespace Domain.Models;
 public class Wishlist
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;

        public ICollection<WishlistItem>? Items { get; set; }
    }
