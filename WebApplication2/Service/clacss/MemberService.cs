using AutoMapper;
using System.Collections;
using WebApplication2.Entites;
using WebApplication2.ModelViews.Member;
using WebApplication2.reposetaries.interfaces;
using WebApplication2.Service.Intefaces;

namespace WebApplication2.Service.clacss
{
    public class MemberService:IMemberService
    {
        private IMapper _mapper;
        private IMemberRepo _memberRepo;

        public MemberService(IMemberRepo memberRepo , IMapper mapper) {

            _mapper=mapper;
            _memberRepo=memberRepo;
        }

        public async Task<IEnumerable<MemberIIndexModelView>> indexmember(bool tracked, CancellationToken ct)
        {
           var members=await _memberRepo.getAllmembersAsync(tracked, ct);
            if (members == null)
            {
                return null;
            }
           var memermodelvie =  _mapper.Map<IEnumerable<MemberIIndexModelView>>(members);
            return memermodelvie;

        }

       public async Task<MemberdetailModelView> MemberDetails(int id, CancellationToken ct)
        {
            var member = await _memberRepo.getmemberAsync(m => m.Id == id, ct);
            if (member == null) return null;
            var memberviewmodel = _mapper.Map<MemberdetailModelView>(member);
            return memberviewmodel;
        }
    }
}
