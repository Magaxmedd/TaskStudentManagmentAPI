public class GroupService : IGroupService
{
    private readonly IGroupRepository _repository;

    public GroupService(IGroupRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<GroupGetDto>> GetAllAsync()
    {
        var groups = await _repository.GetAllAsync();
        return groups.Select(g => new GroupGetDto
        {
            Id = g.Id,
            Name = g.Name
        }).ToList();
    }

    public async Task<GroupGetDto?> GetByIdAsync(int id)
    {
        var group = await _repository.GetByIdAsync(id);
        if (group is null) return null;

        return new GroupGetDto
        {
            Id = group.Id,
            Name = group.Name
        };
    }

    public async Task AddAsync(CreateGroupDto dto)
    {
        if (await _repository.NameExistsAsync(dto.Name))
            throw new Exception("Bu adda qrup artıq mövcuddur.");

        var group = new Group { Name = dto.Name };
        await _repository.AddAsync(group);
    }

    public async Task UpdateAsync(int id, UpdateGroupDto dto)
    {
        var group = await _repository.GetByIdAsync(id);
        if (group is null)
            throw new Exception("Qrup tapılmadı.");

        if (await _repository.NameExistsAsync(dto.Name, id))
            throw new Exception("Bu adda qrup artıq mövcuddur.");

        group.Name = dto.Name;
        await _repository.UpdateAsync(group);
    }

    public async Task DeleteAsync(int id)
    {
        var group = await _repository.GetByIdAsync(id);
        if (group is null)
            throw new Exception("Qrup tapılmadı.");

        await _repository.DeleteAsync(group);
    }
}