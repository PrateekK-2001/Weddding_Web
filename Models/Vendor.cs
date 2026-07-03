using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WeddingMarketPlace.Models
{
    public class Vendor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string BusinessName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(15)]
        public string? Phone { get; set; }

        [Required]
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string StateName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? Locality { get; set; }

        [StringLength(2000)]
        public string? Description { get; set; }

        public int? YearsInBusiness { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? StartingPrice { get; set; }

        [StringLength(500)]
        public string? CoverPhotoUrl { get; set; }

        [StringLength(500)]
        public string? LogoUrl { get; set; }

        [StringLength(300)]
        public string? InstagramUrl { get; set; }

        [StringLength(300)]
        public string? FacebookUrl { get; set; }

        // Status: Pending, Active, Rejected, Suspended
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        [StringLength(500)]
        public string? RejectionReason { get; set; }

        [Column(TypeName = "decimal(3,2)")]
        public decimal AverageRating { get; set; } = 0;

        public int TotalReviews { get; set; } = 0;

        public int TotalViews { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<VendorPhoto> Photos { get; set; } = new List<VendorPhoto>();
        public ICollection<Inquiry> Inquiries { get; set; } = new List<Inquiry>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
    }
}