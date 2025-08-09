
using System.Linq.Expressions;
using DepartmentAPI.Models;

namespace DepartmentAPI.Services.IService
{
    public interface IGenericService<T> where T : class
    {
        Task<List<T>> GetAll();
        Task<T> Get(int id);
        Task Create(T entity);
      
        Task Delete(T entity);
        Task save();
        bool IsRecordExists(Expression<Func<T,bool>>Condition);
    }
   
}
