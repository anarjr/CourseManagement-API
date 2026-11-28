using Api___Task.DTOs;

namespace Api___Task.Interfaces
{
    public interface IStudentService
    {
        Task<StudentGetDto?> CreateAsync(StudentCreateDto dto);
    }
}