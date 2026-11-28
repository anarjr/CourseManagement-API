using Api___Task.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Api___Task.Models;

namespace Api___Task.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GroupController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(Group group)
        {
            _context.Groups.Add(group);
            _context.SaveChanges();

            return Ok(group);
        }
    }
}

