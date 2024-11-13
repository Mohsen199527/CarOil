using CarOil.Shared;
namespace CarOil.Logic
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepositoryCustomer _repositoryJson;

        public CustomerService(IRepositoryCustomer repositoryJson)
        {
            _repositoryJson = repositoryJson;
        }
        public bool Add(Customer customer)
        {
            return _repositoryJson.Add(customer);
        }

        public async Task AddAsync(Customer customer)
        {
            await _repositoryJson.AddAsync(customer);
        }

        public bool Delete(Customer customer)
        {
             return _repositoryJson.Delete(customer);
        }

        public async Task DeleteAsync(Customer customer)
        {
             await _repositoryJson.DeleteAsync(customer);
        }

        public ICollection<Customer> GetAll()
        {
            return  _repositoryJson.GetAll();
        }

        public async Task<ICollection<Customer>> GetAllAsync()
        {
           return await _repositoryJson.GetAllAsync();
        }

        public Customer Get(Guid ID)
        {
            return _repositoryJson.Get(ID);
        }

        public async Task<Customer> GetAsync(Guid ID)
        {
           return await _repositoryJson.GetAsync(ID);
        }

        public bool Update(Customer customer)
        {
               return _repositoryJson.Update(customer);
        }

        public async Task UpdateAsync(Customer customer)
        {
            await _repositoryJson.UpdateAsync(customer);
        }

        public void UpdateAll()
        {
            _repositoryJson.UpdateAll();
        }

        public Task UpdateAllAsync()
        {
            return _repositoryJson.UpdateAllAsync();
        }

        public void AddCar(Guid id, CarDetail carDetail)
        {
            _repositoryJson.AddCar(id, carDetail);
        }

        public Task AddCarAsync(Guid id, CarDetail carDetail)
        {
            return _repositoryJson.AddCarAsync(id, carDetail);
        }
    }
}
