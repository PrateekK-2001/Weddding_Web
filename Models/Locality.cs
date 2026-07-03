using System.ComponentModel.DataAnnotations;

namespace WeddingMarketPlace.Models
{
    public class Locality
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Locality belongs to one City
        public int CityId { get; set; }
        public City City { get; set; } = null!;
    }
}