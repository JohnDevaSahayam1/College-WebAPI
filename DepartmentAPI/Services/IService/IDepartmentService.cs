using DepartmentAPI.DTO.Department;
using DepartmentAPI.Models;

namespace DepartmentAPI.Services.IService
{
    public interface IDepartmentService : IGenericService<Department>
    {
        
        Task Update(Department entity);
      

    }
}
