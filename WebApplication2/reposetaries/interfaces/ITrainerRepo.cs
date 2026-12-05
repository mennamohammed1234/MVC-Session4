using WebApplication2.Entites;

namespace WebApplication2.reposetaries.interfaces
{
    public interface ITrainerRepo:IGenaricReposatory<Trainer>
    {
        Task<Trainer?> GetTRainerWithSessions(int id, CancellationToken ct);
    }
}
