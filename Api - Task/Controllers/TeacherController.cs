using Api___Task.DTOs;
using Api___Task.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api___Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherService _service;

        public TeacherController(ITeacherService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Create(TeacherCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);

            return Ok(result);
        }
    }
}