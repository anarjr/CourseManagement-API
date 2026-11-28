using Api___Task.Data;
using Api___Task.DTOs;
using Api___Task.Interfaces;
using Api___Task.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Api___Task.Services
{
    public class GroupService : IGroupService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public GroupService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<GroupGetDto?> CreateAsync(GroupCreateDto dto)
        {
            if (!await _context.Courses.AnyAsync(c => c.Id == dto.CourseId))
                return null;

            var group = _mapper.Map<Group>(dto);
            _context.Groups.Add(group);
            await _context.SaveChangesAsync();

            return _mapper.Map<GroupGetDto>(group);
        }
    }
}