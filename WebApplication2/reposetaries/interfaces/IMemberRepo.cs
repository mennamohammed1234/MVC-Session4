using System.Linq.Expressions;
using WebApplication2.Entites;

namespace WebApplication2.reposetaries.interfaces
{
    public interface IMemberRepo
    {
        Task<IEnumerable<Member>> getAllmembersAsync(bool Tracked = false, CancellationToken ct=default);
        Task<Member> getmemberAsync(Expression<Func<Member, bool>> prediction, CancellationToken ct);
       
    }
}
