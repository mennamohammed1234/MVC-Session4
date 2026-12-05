using Microsoft.AspNetCore.Mvc;
using WebApplication2.Service.Intefaces;

namespace WebApplication2.Controllers
{
    public class MembershipController : Controller
    {
        private IMembershipService _membershipservice;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipservice = membershipService;
        }

        public async Task<IActionResult>   Index(CancellationToken ct)                                                                       
        {
            var memberships = await _membershipservice.GetallMemberships(ct);
            return View(memberships);
        }
    }
}
