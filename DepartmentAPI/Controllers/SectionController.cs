using AutoMapper;
using DepartmentAPI.DTO.Section;
using DepartmentAPI.Services.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Collections.Specialized.BitVector32;

namespace DepartmentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SectionController : ControllerBase
    { 
        private readonly ISectionService _sectionService;
        private readonly IMapper _mapper;

        public SectionController(ISectionService sectionService, IMapper mapper)
        {
            _sectionService = sectionService;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<SectionDTO>>> GetSections()
        {
            var sections = await _sectionService.GetAll();
            var sectionDTO = _mapper.Map<List<SectionDTO>>(sections);
            if (sections == null || !sections.Any())
            {
                return NoContent();
            }
            return Ok(sectionDTO);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<SectionDTO>> GetSectionById(int id)
        {
            var section = await _sectionService.Get(id);
            var sectionDTO = _mapper.Map<SectionDTO>(section);
            if (section == null)
            {
                return NoContent();
            }
            return Ok(sectionDTO);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CreateSectionDTO>> CreateSection([FromBody] CreateSectionDTO sectionDTO)
        {
            bool exists = _sectionService.IsRecordExists(x=>x.SectionName==sectionDTO.SectionName);
            if (exists)
            {
                return Conflict("Section already exists");
            }

            var section = _mapper.Map<DepartmentAPI.Models.Section>(sectionDTO);
            await _sectionService.Create(section);

            return CreatedAtAction(nameof(GetSectionById), new { id = section.Id }, sectionDTO);
        }
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SectionDTO>> UpdateSection(int id, [FromBody] UpdateSectionDTO sectionDTO)
        {
            if (id != sectionDTO.Id)
                return BadRequest("Section ID mismatch");

            var existingSection = await _sectionService.Get(id);
            if (existingSection == null)
                return NotFound("Section not found");
             
            _mapper.Map(sectionDTO, existingSection);

            await _sectionService.Update(existingSection);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteSection(int id)
        {
            var section = await _sectionService.Get(id);
            if (section == null)
            {
                return NotFound("Section not found");
            }
            await _sectionService.Delete(section);
            return NoContent();
        }
    }
}
