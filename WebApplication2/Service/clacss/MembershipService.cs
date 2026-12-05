using AutoMapper;
using WebApplication2.ModelViews.MemberShip;
using WebApplication2.reposetaries.interfaces;
using WebApplication2.Service.Intefaces;

namespace WebApplication2.Service.clacss
{
    public class MembershipService : IMembershipService
    {
        private IMembershiprepocs _mebershiprepo;
        private IMapper _mapper;

        public MembershipService(IMembershiprepocs membershiprepo,IMapper mapper)
        {
            _mebershiprepo= membershiprepo;
            _mapper= mapper;
        }
        public async Task<IEnumerable<MembershipViewModel>?> GetallMemberships(CancellationToken ct)
        {
           var members= await _mebershiprepo.GetMemberShipsWithDetaols(ct);
            if (members == null) return null;
            return _mapper.Map<IEnumerable<MembershipViewModel>>(members);
        }
    }
}
