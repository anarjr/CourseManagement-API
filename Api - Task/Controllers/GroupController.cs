using Api___Task.DTOs;
using Api___Task.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Api___Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly IGroupService _service;

        public GroupController(IGroupService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Create(GroupCreateDto dto)
        {
            var result = await _service.CreateAsync(dto);
            if (result == null) return BadRequest("Belə bir kurs yoxdur.");

            return Ok(result);
        }
    }
}