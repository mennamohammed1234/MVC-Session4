using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication2.Service.Intefaces;

namespace WebApplication2.Controllers
{
    public class MemberController : Controller
    {
        private IMemberService _memberservice;

        public MemberController(IMemberService memberService) { 
        _memberservice=memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct,bool tracked= false)
        {
            var members=await _memberservice.indexmember(tracked, ct);
            return View(members);
        }
        public async Task<IActionResult> Details(int id,CancellationToken ct)
        {
            var member =await _memberservice.MemberDetails(id, ct);
            return View(member);
        }
    }
}
