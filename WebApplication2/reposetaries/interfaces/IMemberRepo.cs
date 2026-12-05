using System.Linq.Expressions;
using WebApplication2.Entites;

namespace WebApplication2.reposetaries.interfaces
{
    public interface IMemberRepo:IGenaricReposatory<Member>
    {

        public Task<Member?> getmemberdetailAsync(Expression<Func<Member, bool>> prediction, CancellationToken ct);


    }
}
