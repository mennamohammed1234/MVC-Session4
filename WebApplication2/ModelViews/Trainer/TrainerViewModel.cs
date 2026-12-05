using WebApplication2.Entites;

namespace WebApplication2.ModelViews.Trainer
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        
        public string Speciality { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;
        public string Adress { get; set; } = null!;
    }
}
