using CarOil.Shared;
namespace CarOil.Logic
{
    public class CarService : ICarService
    {
        private readonly IRepositoryCar _repositoryCar;

        public CarService(IRepositoryCar repositoryCar)
        {
            _repositoryCar = repositoryCar;
        }
        public bool Add(Car entity)
        {
           return _repositoryCar.Add(entity);
        }

        public Task AddAsync(Car entity)
        {
           return _repositoryCar.AddAsync(entity);
        }

        public bool Delete(Car entity)
        {
            return _repositoryCar.Delete(entity);
        }

        public Task DeleteAsync(Car entity)
        {
            return _repositoryCar.DeleteAsync(entity);
        }

        public ICollection<Car> GetAll()
        {
            return _repositoryCar.GetAll();
        }

        public Task<ICollection<Car>> GetAllAsync()
        {
            return _repositoryCar.GetAllAsync();
        }

        public Car Get(Guid ID)
        {
            return _repositoryCar.Get(ID);
        }

        public Task<Car> GetAsync(Guid ID)
        {
            return _repositoryCar.GetAsync(ID); 
        }

        public bool Update(Car entity)
        {
            return _repositoryCar.Update(entity); 
        }

        public Task UpdateAsync(Car entity)
        {
            return _repositoryCar.UpdateAsync(entity);
        }

        public void UpdateCustomers(IEnumerable<Customer> customers, Car car)
        {
            _repositoryCar.UpdateCustomers(customers, car);
        }
    }
}
