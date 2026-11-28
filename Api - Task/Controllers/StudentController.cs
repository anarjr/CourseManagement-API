using Api___Task.DTOs;
using Api___Task.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api___Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Create(StudentCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            if (result == null) return BadRequest("Belə bir qrup yoxdur.");

            return Ok(result);
        }
    }
}