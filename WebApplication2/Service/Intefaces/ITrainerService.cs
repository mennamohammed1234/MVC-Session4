using WebApplication2.ModelViews.Trainer;

namespace WebApplication2.Service.Intefaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> getindextrainers(CancellationToken  ct);
        Task<TrainerDetailsViewModel> getDetailstrainers(  int id,CancellationToken ct);
        Task<EditTrainerViewModel> getTrainerToUpdate(int id, CancellationToken ct);
        Task<bool> UpdateTrainer(EditTrainerViewModel trainer,  CancellationToken ct);
        Task<bool> AddTrainer(CreateTrainerViewModel trainerview,  CancellationToken ct);
        Task<DeleteTrainerModelView>GetTrainerToDelete(int id,CancellationToken ct);
        Task<bool> DeleteTrainer(DeleteTrainerModelView deletedTrainer, CancellationToken ct);
    }
}
