using CarOil.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarOil.Logic
{
    public class GuidnessService : IGuidnessService
    {
        private readonly IRepositoryGuidness _repository;

        public GuidnessService(IRepositoryGuidness repository)
        {
            _repository = repository;
        }
        public bool Add(Guidness entity)
        {
           return _repository.Add(entity);
        }

        public Task AddAsync(Guidness entity)
        {
            return _repository.AddAsync(entity);
        }

        public ICollection<Guidness> CustomerGuidness(Guid ID)
        {
            return _repository.CustomerGuidness(ID);
        }

        public bool Delete(Guidness entity)
        {
            return _repository.Delete(entity);
        }

        public Task DeleteAsync(Guidness entity)
        {
            return _repository.DeleteAsync(entity);
        }

        public Guidness Get(Guid ID)
        {
            return _repository.Get(ID);
        }

        public ICollection<Guidness> GetAll()
        {
            return _repository.GetAll();
        }

        public Task<ICollection<Guidness>> GetAllAsync()
        {
            return _repository.GetAllAsync();
        }

        public Task<Guidness> GetAsync(Guid ID)
        {
            return _repository.GetAsync(ID);
        }

        public bool Update(Guidness entity)
        {
            return _repository.Update(entity);
        }

        public Task UpdateAsync(Guidness entity)
        {
            return _repository.UpdateAsync(entity);
        }
    }
}
