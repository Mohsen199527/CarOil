using CarOil.Shared;
namespace CarOil.Logic
{
    public interface IRepositoryGuidness : IUserCase<Guidness>
    {
        ICollection<Guidness> CustomerGuidness(Guid ID);
    }
}
