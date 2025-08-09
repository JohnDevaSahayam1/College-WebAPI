using AutoMapper;
using DepartmentAPI.DTO.Department;
using DepartmentAPI.DTO.Section;
using DepartmentAPI.Models;

namespace DepartmentAPI.Common
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            //source to Destination

            //Department Mapping
            CreateMap<Department, CreateDepartmentDTO>().ReverseMap();
            CreateMap<Department, DepartmentDTO>().ReverseMap();
            CreateMap<Department, UpdateDepartmentDTO>().ReverseMap();

            //section Mapping
            CreateMap<Section, CreateSectionDTO>().ReverseMap();
            CreateMap<Section, SectionDTO>().ReverseMap();
            CreateMap<Section, UpdateSectionDTO>().ReverseMap();
        }
    }
}
