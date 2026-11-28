using Api___Task.DTOs;
using Api___Task.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api___Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _service;

        public CourseController(ICourseService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Create(CourseCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            if (result == null) return BadRequest("Belə bir müəllim yoxdur.");

            return Ok(result);
        }
    }
}