using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.ModelViews.MemberShip
{
    public class MembershipViewModel
    {
        public int MemberId { get; set; }

        public String MemberName { get; set; } = null!;


        public int PlaneId { get; set; }

        public String PlaneName { get; set; } = null!;

        public int RemainingDays =>Math.Max(0, ( EndDate.Date- DateTime.Today).Days);
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

       
        public string Status => StartDate > DateTime.Now ?

            "upcoming" : StartDate < DateTime.Now & EndDate > DateTime.Now ? "Active" : "Expired";
    }
}

