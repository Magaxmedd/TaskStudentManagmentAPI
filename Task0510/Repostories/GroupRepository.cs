using Microsoft.EntityFrameworkCore;

public class GroupRepository : IGroupRepository
{
    private readonly AppDbContext _context;

    public GroupRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Group>> GetAllAsync()
        => await _context.Groups.ToListAsync();

    public async Task<Group?> GetByIdAsync(int id)
        => await _context.Groups.FindAsync(id);

    public async Task AddAsync(Group group)
    {
        await _context.Groups.AddAsync(group);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Group group)
    {
        _context.Groups.Update(group);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Group group)
    {
        _context.Groups.Remove(group);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
        => await _context.Groups.AnyAsync(g => g.Name == name && g.Id != excludeId);

    public Task GetByIdAsync(object groupId)
    {
        throw new NotImplementedException();
    }
}