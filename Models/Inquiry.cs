using System.ComponentModel.DataAnnotations;

namespace WeddingMarketPlace.Models
{
    public class Inquiry
    {
        public int Id { get; set; }

        // Which vendor received it
        public int VendorId { get; set; }
        public Vendor Vendor { get; set; } = null!;

        // Who sent it (Family User)
        [Required]
        [StringLength(100)]
        public string FamilyName { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string FamilyPhone { get; set; } = string.Empty;

        [StringLength(100)]
        public string? FamilyEmail { get; set; }

        public DateTime? EventDate { get; set; }

        public int? GuestCount { get; set; }

        [StringLength(50)]
        public string? BudgetRange { get; set; }

        [Required]
        [StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        // Status: New, Viewed, Responded, Converted, Lost
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "New";

        [StringLength(1000)]
        public string? VendorReply { get; set; }

        public DateTime? VendorReplyDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}