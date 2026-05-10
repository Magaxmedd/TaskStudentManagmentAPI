

public interface IStudentService
{
    Task<List<StudentGetDto>> GetAllAsync(string? search, int page, int pageSize);
    Task<StudentGetDto?> GetByIdAsync(int id);
    Task AddAsync(CreateStudentDto dto);
    Task UpdateAsync(int id, UpdateStudentDto dto);
    Task DeleteAsync(int id);
}