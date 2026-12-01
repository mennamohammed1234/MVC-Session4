using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Dbcontext;
using WebApplication2.Entites;
using WebApplication2.reposetaries.interfaces;

namespace WebApplication2.reposetaries.clacces
{
    public class MemberRepo : IMemberRepo

    {
        private Gymcontxt _context;
        public MemberRepo(Gymcontxt context) {
            _context=context;
        }
        public async Task<IEnumerable<Member>> getAllmembersAsync(bool Tracked = false, CancellationToken ct = default)
        {
            IQueryable<Member> iq = _context.Members;
         
            if (Tracked)return await  iq.AsNoTracking().ToListAsync(ct);
            return await iq.ToListAsync(ct);
        }

        public async Task<Member?> getmemberAsync(Expression<Func<Member, bool>> prediction, CancellationToken ct)
        {
            var member =await _context.Members.Include(m=>m.MemberSubscriptions.Where(m=>m.EndDate>DateTime.Now & m.StartDate<DateTime.Now)).ThenInclude(mb=>mb.Plane). FirstOrDefaultAsync(prediction, ct);
            return member;
        }
    }
}
