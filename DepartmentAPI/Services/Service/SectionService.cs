using DepartmentAPI.Data;
using DepartmentAPI.Models;
using DepartmentAPI.Services.IService;
using Microsoft.EntityFrameworkCore;

namespace DepartmentAPI.Services.Service
{
    public class SectionService : GenericService<Section> , ISectionService
    {
        private readonly ApplicationDbContext _dbContext;
        public SectionService(ApplicationDbContext dbContext):base(dbContext) 
        {
            _dbContext = dbContext;
        }
       
      
        public async Task Update(Section entity)
        {
            _dbContext.Section.Update(entity);
            _dbContext.SaveChangesAsync();
        }
    }
}
