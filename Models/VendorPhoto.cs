using System.ComponentModel.DataAnnotations;

namespace WeddingMarketPlace.Models
{
    public class VendorPhoto
    {
        public int Id { get; set; }

        // Photo belongs to one Vendor
        public int VendorId { get; set; }
        public Vendor Vendor { get; set; } = null!;

        [Required]
        [StringLength(500)]
        public string PhotoUrl { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Caption { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public bool IsCoverPhoto { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}