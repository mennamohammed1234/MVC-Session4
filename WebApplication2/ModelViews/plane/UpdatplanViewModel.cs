using System.ComponentModel.DataAnnotations;

namespace WebApplication2.ModelViews.plane
{
    public class UpdatplanViewModel
    {
        public string Name { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        [Range(0, 200)]
        public int DurationDays { get; set; }
        [Required]
        public decimal Price { get; set; }
    }
}
