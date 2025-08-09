using System.ComponentModel.DataAnnotations;

namespace DepartmentAPI.DTO.Section
{
    public class CreateSectionDTO
    {
        [Required]
        public string SectionName { get; set; }
        [Required]
        public int Totalstrength { get; set; }
        public int DepartmentId { get; set; }
    }
}
