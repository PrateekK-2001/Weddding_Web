using System.ComponentModel.DataAnnotations;

namespace WeddingMarketPlace.Models
{
    public class City
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

       // [Required]
        [StringLength(100)]
        public string Slug { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public bool IsDefault { get; set; } = false;

        // City belongs to one State
        public int StateId { get; set; }
        public State State { get; set; } = null!;

        // One city has many localities
        public ICollection<Locality> Localities { get; set; } = new List<Locality>();
    }
}