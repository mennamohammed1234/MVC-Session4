using Microsoft.EntityFrameworkCore;
using WebApplication2.Dbcontext;
using WebApplication2.Entites;
using WebApplication2.reposetaries.interfaces;

namespace WebApplication2.reposetaries.clacces
{
    public class TrainerRepo: GenaricReposatory<Trainer>,  ITrainerRepo
    {
        private Gymcontxt _dbcontext;

        public TrainerRepo(Gymcontxt gymcontxt):base(gymcontxt)
        {
            _dbcontext = gymcontxt;
        }

       public async Task<Trainer?> GetTRainerWithSessions(int id, CancellationToken ct)
        {
            return await _dbcontext.Set<Trainer>().Include(t=>t.Sessions).FirstOrDefaultAsync(t=>t.Id==id,  ct);
        }
    }


}
