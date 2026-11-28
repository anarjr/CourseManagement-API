using Api___Task.DTOs;

namespace Api___Task.Interfaces
{
    public interface ITeacherService
    {
        Task<TeacherGetDto> CreateAsync(TeacherCreateDto dto);
    }
}