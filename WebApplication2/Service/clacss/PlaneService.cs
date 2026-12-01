using WebApplication2.ModelViews;
using WebApplication2.ModelViews.plane;
using WebApplication2.reposetaries.interfaces;
using WebApplication2.Service.Intefaces;

namespace WebApplication2.Service.clacss
{
    public class PlaneService:IplaneSevice
    {
        private Iplan _planrepo;
        private IMembershiprepocs _membershiprepo;

        public PlaneService(Iplan planrepo, IMembershiprepocs membershiprepo)
        {
            _planrepo = planrepo;
            _membershiprepo = membershiprepo;
        }

        public async Task<bool>  activaeandDeactivate(int id, CancellationToken ct)
        {
           var plan= await _planrepo.GetPlanebyidasync(id,ct);
            if (plan == null )
            {

                return false;
            }

            var membership = await _membershiprepo.inMembership(plan => plan.Id == id & plan.EndDate > DateTime.Now, ct);

            if ( plan.IsActive & membership)
            {
                return false;
            }
            plan.IsActive = !plan.IsActive;
            if (await _planrepo.UpdateasAsync(ct) == 0) return false;
            return true;
         
        }

        public async Task<UpdatplanViewModel?>  EditForm(int id, CancellationToken ct)
        {
            var plan = await _planrepo.GetPlanebyidasync(id, ct);

            if (plan == null | plan.IsActive == false)
            {

                return null;
            }

            var membership = await _membershiprepo.inMembership(plan => plan.Id == id & plan.EndDate > DateTime.Now, ct);

            if (membership)
            {
                return null;
            }
            var viewmodel = new UpdatplanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays,

            };

            return viewmodel;
        }

        public async Task<bool> EditForm(int id,  UpdatplanViewModel planeView, CancellationToken ct)
        {
            var plan = await _planrepo.GetPlanebyidasync(id, ct);
            if (plan == null | plan.IsActive == false)
            {
                return false;
            }

            var membership = await _membershiprepo.inMembership(plan => plan.Id == plan.Id & plan.EndDate > DateTime.Now, ct);

            if (membership)
            {
                return   false;
            }

            plan.DurationDays = planeView.DurationDays;
            plan.Description = planeView.Description;
            plan.Price = planeView.Price;

            return await _planrepo.UpdateasAsync(ct) > 0;

                
        }

        public async Task<IEnumerable<PlaneViewModel>> GetPlanesAsync(CancellationToken ct)
        {
            var plans=await _planrepo.GetPlanesAsync(ct);
            var planviewmodel = plans.Select(p => new PlaneViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,

            });
            return planviewmodel;
        }
    }
}
