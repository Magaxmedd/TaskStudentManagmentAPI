public interface IGroupService
{
    Task<List<GroupGetDto>> GetAllAsync();
    Task<GroupGetDto?> GetByIdAsync(int id);
    Task AddAsync(CreateGroupDto dto);
    Task UpdateAsync(int id, UpdateGroupDto dto);
    Task DeleteAsync(int id);
}