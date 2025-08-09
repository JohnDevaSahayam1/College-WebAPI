using AutoMapper;
using DepartmentAPI.Data;
using DepartmentAPI.DTO.Department;
using DepartmentAPI.Models;
using DepartmentAPI.Services.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DepartmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        private readonly IMapper _mapper;
        public DepartmentController(IDepartmentService departmentService, IMapper mapper)
        {
            _departmentService = departmentService;
            _mapper = mapper; 

        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task< ActionResult<IEnumerable<DepartmentDTO>>> GetDepartments()
        {
            var departments =await _departmentService.GetAll();
            var departmentDTO = _mapper.Map<List<DepartmentDTO>>(departments);

            if (departments == null)
            {
                return NoContent();
            }
            return Ok(departmentDTO);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task< ActionResult<DepartmentDTO>> GetDepartmentById(int id)
        {
            var Department = await _departmentService.Get(id);
            var departmentDTO = _mapper.Map<DepartmentDTO>(Department);
            if (Department == null)
            {
                return NoContent();
            }

            return Ok(departmentDTO);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CreateDepartmentDTO>> CreateDepartment([FromBody] CreateDepartmentDTO departmentDTO)
        {
            bool exists = _departmentService.IsRecordExists(x=>x.Name==departmentDTO.Name);

            if (exists)
            {
                return BadRequest("Department name already exists.");
            }

            var department = _mapper.Map<Department>(departmentDTO);

            await _departmentService.Create(department);

            return CreatedAtAction("GetDepartmentById", new { id = department.Id }, department);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task< ActionResult<Department?>> UpdateDepartment(int id,[FromBody] UpdateDepartmentDTO departmentdto)
        {
            if(departmentdto == null || id != departmentdto.Id)
            {
                return BadRequest();
            } 
            var Department=_mapper.Map<Department>(departmentdto);

            //var  departmentfromDb=_dbContext.Department.Find(id);
            //if (departmentfromDb == null)
            //{
            //    return NotFound();
            //}
           
            //departmentfromDb.Name=department.Name;
            //departmentfromDb.ShortName=department.ShortName;
            //departmentfromDb.Departmentcode = department.Departmentcode;

            await _departmentService.Update(Department);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task< ActionResult> DeleteDepartment(int id)
        {
            if(id== 0)
            {
                return BadRequest("Invalid department ID.");
            }
            var department =await _departmentService.Get(id);
            if (department == null)
            {
                return NotFound();
            }
           _departmentService.Delete(department);
            return NoContent();
        }
    }


}  
