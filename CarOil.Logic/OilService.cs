using CarOil.Shared;
namespace CarOil.Logic
{
    public class OilService : IOilService
    {
        private readonly IRepositoryOil _repositoryOil;

        public OilService(IRepositoryOil repositoryOil)
        {
            _repositoryOil = repositoryOil;
        }
        public bool Add(Oil entity)
        {
            return _repositoryOil.Add(entity);
        }

        public Task AddAsync(Oil entity)
        {
            return _repositoryOil.AddAsync(entity);
        }

        public bool Delete(Oil entity)
        {
            return _repositoryOil.Delete(entity);
        }

        public Task DeleteAsync(Oil entity)
        {
            return _repositoryOil.DeleteAsync(entity);
        }

        public Oil Get(Guid ID)
        {
            return _repositoryOil.Get(ID);
        }

        public ICollection<Oil> GetAll()
        {
            return _repositoryOil.GetAll();
        }

        public Task<ICollection<Oil>> GetAllAsync()
        {
            return _repositoryOil.GetAllAsync();
        }

        public Task<Oil> GetAsync(Guid ID)
        {
            return _repositoryOil.GetAsync(ID);
        }

        public bool Update(Oil entity)
        {
            return _repositoryOil.Update(entity);
        }

        public Task UpdateAsync(Oil entity)
        {
            return _repositoryOil.UpdateAsync(entity);        
        }

        public void UpdateCustomers(IEnumerable<Customer> customers, Oil oil)
        {
           _repositoryOil.UpdateCustomers(customers, oil);
        }
    }
}
