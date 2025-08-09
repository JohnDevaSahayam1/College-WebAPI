using System.ComponentModel.DataAnnotations;

namespace DepartmentAPI.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        [Required]
        [MaxLength(5)]
        public string ShortName { get; set; }

        [Required]
        [MaxLength(10)]
        public string  Departmentcode { get; set; }

    }
}
