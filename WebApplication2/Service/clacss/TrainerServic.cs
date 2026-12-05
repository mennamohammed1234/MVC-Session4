using AutoMapper;
using WebApplication2.Entites;
using WebApplication2.ModelViews.Trainer;
using WebApplication2.reposetaries.interfaces;
using WebApplication2.Service.Intefaces;

namespace WebApplication2.Service.clacss
{
    public class TrainerServic : ITrainerService
    {
        private ITrainerRepo _trainerrepo;
        private IMapper _mapper;

        public TrainerServic(ITrainerRepo trainerRepo, IMapper mapper)
        {
            _trainerrepo= trainerRepo;
            _mapper= mapper;
        }
        public async Task<IEnumerable<TrainerViewModel>> getindextrainers(CancellationToken ct)
        {
            var trainers = await  _trainerrepo.GetAllAsync(ct:ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

       public async Task<bool> AddTrainer(CreateTrainerViewModel trainerview, CancellationToken ct)
        {
          if(trainerview==null) return false;

            if  (await _trainerrepo.getEntityAsync(t => t.Email == trainerview.Email & t.Id != trainerview.Id,ct)!=null) return false;
            if (await _trainerrepo.getEntityAsync(t => t.Phone == trainerview.Phone & t.Id != trainerview.Id, ct) != null) return false;
            var member=_mapper.Map<Trainer>(trainerview);

            return await _trainerrepo.AddAsync(member, ct) > 0;


        }

        public async Task<TrainerDetailsViewModel> getDetailstrainers(int id,  CancellationToken ct)
        {
            var trainer = await _trainerrepo.Getbyidasync(id,ct);
            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

      public async  Task<EditTrainerViewModel> getTrainerToUpdate(int id, CancellationToken ct)
        {
            var trainer= await _trainerrepo.Getbyidasync((int)id,ct);
            if (trainer == null) return null;
            return _mapper.Map<EditTrainerViewModel>(trainer);
        }

       public async Task<bool> UpdateTrainer(EditTrainerViewModel trainer, CancellationToken ct)
        {
           var mem= await _trainerrepo.Getbyidasync((int)trainer.Id,ct);

          if(await _trainerrepo.getEntityAsync(t=>t.Email==trainer.Email& trainer.Id!=t.Id,ct) !=null) return false;
            if (await _trainerrepo.getEntityAsync(t => t.Phone == trainer.Phone & trainer.Id != t.Id, ct) != null) return false;

            _mapper.Map(trainer, mem);
           await _trainerrepo.UpdateasAsync(ct);
            return true;
        }

       public async Task<DeleteTrainerModelView?> GetTrainerToDelete(int id, CancellationToken ct)
        {
            var trainer = await _trainerrepo.GetTRainerWithSessions(id, ct);
            if (trainer == null) return null;
            var trainerviewmodel=_mapper.Map<DeleteTrainerModelView>(trainer);
            return trainerviewmodel;

        }

       public async Task<bool> DeleteTrainer(DeleteTrainerModelView deletedTrainer, CancellationToken ct)
        {
            var trainer =await _trainerrepo.GetTRainerWithSessions(deletedTrainer.Id, ct);
            if(trainer== null) return false;
            if (trainer.Sessions != null && trainer.Sessions.Any()) return false;
            return await _trainerrepo.DeleteAsync(trainer, ct) > 0;
            

        }
    }
}
