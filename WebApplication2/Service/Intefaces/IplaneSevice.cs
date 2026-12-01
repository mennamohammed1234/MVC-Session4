using WebApplication2.ModelViews;
using WebApplication2.ModelViews.plane;

namespace WebApplication2.Service.Intefaces
{
    public interface IplaneSevice
    {

        Task<IEnumerable<PlaneViewModel>>  GetPlanesAsync(CancellationToken ct);
        Task<UpdatplanViewModel>EditForm(int id,CancellationToken ct);
        Task<bool> EditForm(int id,UpdatplanViewModel planeView, CancellationToken ct);
        Task<bool> activaeandDeactivate(int id,CancellationToken ct);


    }
}
