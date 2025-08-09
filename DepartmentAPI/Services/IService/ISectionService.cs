using System.Collections.Specialized;
using DepartmentAPI.Models;

namespace DepartmentAPI.Services.IService
{
    public interface ISectionService : IGenericService<Section>
    {
        
        Task Update(Section entity);
      
       
    }
}
