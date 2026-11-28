using Api___Task.DTOs;

namespace Api___Task.Interfaces
{
    public interface IGroupService
    {
        Task<GroupGetDto?> CreateAsync(GroupCreateDto dto);
    }
}