using CarOil.Shared;
namespace CarOil.Logic
{
    public interface ICarService:IUserCase<Car>
    {
        void UpdateCustomers(IEnumerable<Customer> customers, Car car);
    }
}
