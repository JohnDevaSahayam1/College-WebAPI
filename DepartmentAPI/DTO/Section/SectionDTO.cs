using System.ComponentModel.DataAnnotations;

namespace DepartmentAPI.DTO.Section
{
    public class SectionDTO
    {
      
        public int Id { get; set; }
        public string SectionName { get; set; }
        public int Totalstrength { get; set; }
        public int DepartmentId { get; set; }
    }
}
