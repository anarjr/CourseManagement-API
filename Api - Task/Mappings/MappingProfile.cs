using Api___Task.DTOs;
using Api___Task.Models;
using AutoMapper;

namespace Api___Task.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<StudentCreateDto, Student>();
            CreateMap<Student, StudentGetDto>();

            CreateMap<GroupCreateDto, Group>();
            CreateMap<Group, GroupGetDto>();

            CreateMap<CourseCreateDto, Course>();
            CreateMap<Course, CourseGetDto>();

            CreateMap<TeacherCreateDto, Teacher>();
            CreateMap<Teacher, TeacherGetDto>();
        }
    }
}