using CarOil.Shared;
namespace CarOil.Logic
{
    public interface ICustomerService:IUserCase<Customer>
    {
        void UpdateAll();
        Task UpdateAllAsync();
    }
}
