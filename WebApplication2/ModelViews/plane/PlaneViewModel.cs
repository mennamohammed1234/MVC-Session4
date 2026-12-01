using System.Numerics;
using WebApplication2.Entites;
using WebApplication2.reposetaries.clacces;
using WebApplication2.reposetaries.interfaces;

namespace WebApplication2.ModelViews
{
    public class PlaneViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

     

    }
}
