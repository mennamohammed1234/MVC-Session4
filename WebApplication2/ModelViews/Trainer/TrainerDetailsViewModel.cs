using WebApplication2.Entites;

namespace WebApplication2.ModelViews.Trainer
{
    public class TrainerDetailsViewModel
    {
        public int Id { get; set; }
        public string Speciality { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime HireDate { get; set; }
        public Gender Gender { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Phone { get; set; } = null!;
        public string Adress { get; set; } = null!;
    }
}
