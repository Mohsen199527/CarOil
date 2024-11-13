using CarOil.Shared;
namespace CarOil.Logic
{
    public interface IRepositoryCustomer : IUserCase<Customer>
    {
        void UpdateAll();
        Task UpdateAllAsync();
        void AddCar(Guid id, CarDetail carDetail);
        Task AddCarAsync(Guid id, CarDetail carDetail);
    }
}
