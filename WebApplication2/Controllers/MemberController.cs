using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication2.ModelViews.Member;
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
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var member = await _memberservice.GetMembertoupdate(id, ct);
            if(member==null)
            {
                TempData["ErrorMessage"] = "member cant updated ";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateMemberViewModel member, CancellationToken ct)
        {
            
            if (!ModelState.IsValid)
            {
               
                return View(member);
            }
           

            if( !await _memberservice.UpdateMember(member, ct))
            {
             
                return View(member);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct)
        {
            var member= await _memberservice.GetMembertoDelete(id, ct);
            return View(member);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> Deletepost( int id, CancellationToken ct)
        {
            if(!await _memberservice.DeleteMember(id, ct))
            {
                TempData["ErrorMessage"] = "member cant deleted ";
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        
        [HttpGet]
        public async Task<IActionResult> Create( CancellationToken ct)
        {
            return View();
        }


        [HttpPost]
        
        public async Task<IActionResult> Create(CreateMemberViewModel memberViewModel ,   CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(memberViewModel);
            }
           

            if(!await _memberservice.AddMember(memberViewModel, ct))
            {
                return View();
            }
           
            return RedirectToAction($"{nameof(Index)}");
        }
    }
}
