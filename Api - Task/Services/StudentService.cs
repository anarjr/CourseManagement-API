using Api___Task.Data;
using Api___Task.DTOs;
using Api___Task.Interfaces;
using Api___Task.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Api___Task.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public StudentService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<StudentGetDto?> CreateAsync(StudentCreateDto dto)
        {
            if (!await _context.Groups.AnyAsync(g => g.Id == dto.GroupId))
                return null;

            var student = _mapper.Map<Student>(dto);
            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return _mapper.Map<StudentGetDto>(student);
        }
    }
}