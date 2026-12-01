using WebApplication2.ModelViews.Member;

namespace WebApplication2.Service.Intefaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberIIndexModelView>> indexmember(bool tracked, CancellationToken ct);
        Task<MemberdetailModelView> MemberDetails(int id, CancellationToken ct);
    }
}
