using WebApplication2.ModelViews.MemberShip;

namespace WebApplication2.Service.Intefaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetallMemberships(CancellationToken ct);
    }
}
