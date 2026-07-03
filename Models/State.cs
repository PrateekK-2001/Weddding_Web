using System.ComponentModel.DataAnnotations;

namespace WeddingMarketPlace.Models
{
    public class State
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        //[Required]
        [StringLength(100)]
        public string Slug { get; set; } = string.Empty;

        // One state has many cities
        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}