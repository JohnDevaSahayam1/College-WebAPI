using System.ComponentModel.DataAnnotations;

namespace DepartmentAPI.Models
{
    public class Section
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string SectionName { get; set; }
        [Required]  
        public int Totalstrength { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }



    }
}
