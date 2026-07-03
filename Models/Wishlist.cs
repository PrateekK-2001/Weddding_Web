using System.ComponentModel.DataAnnotations;

namespace WeddingMarketPlace.Models
{
    public class Wishlist
    {
        public int Id { get; set; }

        // Which vendor was saved
        public int VendorId { get; set; }
        public Vendor Vendor { get; set; } = null!;

        // Who saved it
        [Required]
        [StringLength(100)]
        public string FamilyName { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string FamilyPhone { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}