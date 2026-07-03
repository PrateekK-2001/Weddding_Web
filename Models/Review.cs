using System.ComponentModel.DataAnnotations;

namespace WeddingMarketPlace.Models
{
    public class Review
    {
        public int Id { get; set; }

        // Which vendor is being reviewed
        public int VendorId { get; set; }
        public Vendor Vendor { get; set; } = null!;

        // Who wrote it
        [Required]
        [StringLength(100)]
        public string ReviewerName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ReviewerEmail { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(2000)]
        public string ReviewText { get; set; } = string.Empty;

        // Vendor reply
        [StringLength(1000)]
        public string? VendorReply { get; set; }

        public DateTime? VendorReplyDate { get; set; }

        // Status: Pending, Approved, Removed
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        [StringLength(500)]
        public string? RemovalReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}