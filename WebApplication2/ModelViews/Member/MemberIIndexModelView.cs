using WebApplication2.Entites;

namespace WebApplication2.ModelViews.Member
{
    public class MemberIIndexModelView
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;
       

        public string Gender { get; set; }=null!;
        public string? Photo { get; set; }

    }
}
