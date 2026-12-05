using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Dbcontext;
using WebApplication2.Entites;
using WebApplication2.reposetaries.interfaces;

namespace WebApplication2.reposetaries.clacces
{
    public class MemberRepo : GenaricReposatory<Member>, IMemberRepo

    {

        private Gymcontxt _context;

        public MemberRepo(Gymcontxt context):base(context)
        {
            _context = context;
        } 
   
      

        public async Task<Member?> getmemberdetailAsync(Expression<Func<Member, bool>> prediction, CancellationToken ct)
        {
            var member =await _context.Members.Include(m=>m.MemberSubscriptions.Where(m=>m.EndDate>DateTime.Now & m.StartDate<DateTime.Now)).ThenInclude(mb=>mb.Plane). FirstOrDefaultAsync(prediction, ct);
            return member;
        }
    }
}
