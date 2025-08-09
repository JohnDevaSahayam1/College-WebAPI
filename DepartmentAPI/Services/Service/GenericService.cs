using System.Linq.Expressions;
using DepartmentAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace DepartmentAPI.Services.IService
{
    public class GenericService<T> : IGenericService<T> where T : class
    {
        private readonly ApplicationDbContext _dbContext;
        public GenericService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task Create(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            await save();
        }

        public Task Delete(T entity)
        {
            _dbContext.Set<T>().Remove(entity);
            return save();
        }

        public async Task<T> Get(int id)
        {
           
            return await _dbContext.Set<T>().FindAsync(id);
        }

        public async Task<List<T>> GetAll()
        {
            return await _dbContext.Set<T>().ToListAsync();
        }

        public bool IsRecordExists(Expression<Func<T, bool>> Condition)
        {
            var result= _dbContext.Set<T>().AsQueryable().Where(Condition).Any();
            return result;
        }

        public async Task save()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
