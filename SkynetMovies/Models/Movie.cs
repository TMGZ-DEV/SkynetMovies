using System.ComponentModel.DataAnnotations;

namespace SkynetMovies.Models
{
    public class Movie
    {
        public Guid ID { get; set; }

        [StringLength(75, MinimumLength = 1)]
        [Required]
        public string Name { get; set; } = string.Empty;

        [StringLength(20, MinimumLength = 1)]
        [Required]
        public string DateSortie { get; set; } = string.Empty;

        [StringLength(3, MinimumLength = 1)]
        [Required]
        public string Note { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [StringLength(100, MinimumLength = 1)]
        [Required]
        public string CoversURL { get; set; } = string.Empty;

        [StringLength(8, MinimumLength = 1)]
        [Required]
        public string Time { get; set; } = string.Empty;

        [StringLength(50, MinimumLength = 1)]
        [Required]
        public string Director { get; set; } = string.Empty;

        [StringLength(300, MinimumLength = 1)]
        [Required]
        public string Path { get; set; } = string.Empty;

        public static implicit operator List<object>(Movie v)
        {
            throw new NotImplementedException();
        }
    }
}
