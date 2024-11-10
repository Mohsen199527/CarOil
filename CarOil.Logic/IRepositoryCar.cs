using CarOil.Shared;
namespace CarOil.Logic
{
    public interface IRepositoryCar:IUserCase<Car>
    {
        void UpdateCustomers(IEnumerable<Customer> customers , Car car);
    }
}
