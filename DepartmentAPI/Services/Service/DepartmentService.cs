using DepartmentAPI.Data;
using DepartmentAPI.Models;
using DepartmentAPI.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace DepartmentAPI.Services.Service
{
    public class DepartmentService :GenericService<Department> , IDepartmentService
    {
        private readonly ApplicationDbContext _dbContext;

        public DepartmentService(ApplicationDbContext dbContext): base(dbContext)
        {
            _dbContext = dbContext;
        }


       
        public async Task Update(Department entity)
        {
           _dbContext.Department.Update(entity);
            _dbContext.SaveChangesAsync();

        }
    }
}
