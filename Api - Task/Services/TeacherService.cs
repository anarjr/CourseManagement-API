using Api___Task.Data;
using Api___Task.DTOs;
using Api___Task.Interfaces;
using Api___Task.Models;
using AutoMapper;

namespace Api___Task.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public TeacherService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<TeacherGetDto> CreateAsync(TeacherCreateDto dto)
        {
            var teacher = _mapper.Map<Teacher>(dto);
            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();

            return _mapper.Map<TeacherGetDto>(teacher);
        }
    }
}