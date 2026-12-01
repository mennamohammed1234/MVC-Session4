using WebApplication2.Entites;

namespace WebApplication2.ModelViews.Member
{
    public class MemberdetailModelView:MemberIIndexModelView
    {
        public string DateOfBirth { get; set; } = null!;

        public string Adress { get; set; } = null!;
        public string? planName { get; set; }
        public string? Membershipstatus { get; set; }
        public string? MembershipStartdate { get; set; }
        public string? MembershipEnddate { get; set; }

        public ICollection<Membership>? MemberSubscriptions = new HashSet<Membership>();
    }
}
