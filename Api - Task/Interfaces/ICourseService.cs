using Api___Task.DTOs;

namespace Api___Task.Interfaces
{
    public interface ICourseService
    {
        Task<CourseGetDto?> CreateAsync(CourseCreateDto dto);
    }
}