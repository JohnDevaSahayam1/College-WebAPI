using System.ComponentModel.DataAnnotations;

namespace DepartmentAPI.DTO.Department
{
    public class UpdateDepartmentDTO
    {

        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        [Required]
        [MaxLength(5)]
        public string ShortName { get; set; }

        [Required]
        [MaxLength(10)]
        public string Departmentcode { get; set; }

    }
}
