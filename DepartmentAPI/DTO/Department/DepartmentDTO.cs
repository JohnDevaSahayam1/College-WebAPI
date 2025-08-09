using System.ComponentModel.DataAnnotations;

namespace DepartmentAPI.DTO.Department
{
    public class DepartmentDTO
    {
       
        public int Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Departmentcode { get; set; }
    }
}
