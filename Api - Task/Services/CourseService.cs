using Api___Task.Data;
using Api___Task.DTOs;
using Api___Task.Interfaces;
using Api___Task.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Api___Task.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CourseService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CourseGetDto?> CreateAsync(CourseCreateDto dto)
        {
            if (!await _context.Teachers.AnyAsync(t => t.Id == dto.TeacherId))
                return null;

            var course = _mapper.Map<Course>(dto);
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return _mapper.Map<CourseGetDto>(course);
        }
    }
}