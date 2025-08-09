using System.ComponentModel.DataAnnotations;

namespace DepartmentAPI.DTO.Section
{
    public class UpdateSectionDTO
    {
        
        public int Id { get; set; }
        [Required]
        public string SectionName { get; set; }
        [Required]
        public int Totalstrength { get; set; }
        public int DepartmentId { get; set; }
    }
}
