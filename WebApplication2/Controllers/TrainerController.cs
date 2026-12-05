using Microsoft.AspNetCore.Mvc;
using WebApplication2.ModelViews.Trainer;
using WebApplication2.Service.Intefaces;

namespace WebApplication2.Controllers
{
    public class TrainerController : Controller
    {
        private ITrainerService _trainerservice;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerservice= trainerService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerservice.getindextrainers(ct);
            return View(trainers);
        }
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel createDTrainerViewModel ,  CancellationToken ct)
        {
            if(!ModelState.IsValid) return View(createDTrainerViewModel);
            if(!await  _trainerservice.AddTrainer(createDTrainerViewModel , ct)) return View(createDTrainerViewModel);
            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Details( int id, CancellationToken ct)
        {
            var trainers = await _trainerservice.getDetailstrainers(id,  ct);
            return View(trainers);
        }

        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await _trainerservice.getTrainerToUpdate(id, ct);
            return View(trainer);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(EditTrainerViewModel updatedtrainer,    CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedtrainer);
            var trainer = await _trainerservice.UpdateTrainer(updatedtrainer, ct);
            if(!trainer) return View(updatedtrainer);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer =await _trainerservice.GetTrainerToDelete(id, ct);
            return View(trainer);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(DeleteTrainerModelView deletedTrainer, CancellationToken ct)
        {
            if(! await  _trainerservice.DeleteTrainer(deletedTrainer, ct)) TempData["ErrorMessage"] = "Trainer cant be Edited";
        



            return RedirectToAction(nameof(Index));
        }
    }
}
