

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly IGroupRepository _groupRepository;

    public StudentService(IStudentRepository studentRepository, IGroupRepository groupRepository)
    {
        _studentRepository = studentRepository;
        _groupRepository = groupRepository;
    }

    public async Task<List<StudentGetDto>> GetAllAsync(string? search, int page, int pageSize)
    {
        var students = await _studentRepository.GetAllAsync(search, page, pageSize);
        return students.Select(s => new StudentGetDto
        {
            Id = s.Id,
            FullName = s.FullName,
            Age = s.Age,
            Email = s.Email,
            GroupId = s.GroupId,
            GroupName = s.Group?.Name
        }).ToList();
    }

    public async Task<StudentGetDto?> GetByIdAsync(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student is null) return null;

        return new StudentGetDto
        {
            Id = student.Id,
            FullName = student.FullName,
            Age = student.Age,
            Email = student.Email,
            GroupId = student.GroupId,
            GroupName = student.Group?.Name
        };
    }

    public async Task AddAsync(CreateStudentDto dto)
    {
        if (await _groupRepository.GetByIdAsync(dto.GroupId) is null)
            throw new Exception("Belə bir qrup mövcud deyil.");

        if (await _studentRepository.EmailExistsAsync(dto.Email))
            throw new Exception("Bu email artıq istifadə olunur.");

        var student = new Student
        {
            FullName = dto.FullName,
            Age = dto.Age,
            Email = dto.Email,
            GroupId = dto.GroupId
        };

        await _studentRepository.AddAsync(student);
    }

    public async Task UpdateAsync(int id, UpdateStudentDto dto)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student is null)
            throw new Exception("Tələbə tapılmadı.");

        if (await _groupRepository.GetByIdAsync(dto.GroupId) is null)
            throw new Exception("Belə bir qrup mövcud deyil.");

        if (await _studentRepository.EmailExistsAsync(dto.Email, id))
            throw new Exception("Bu email artıq istifadə olunur.");

        student.FullName = dto.FullName;
        student.Age = dto.Age;
        student.Email = dto.Email;
        student.GroupId = dto.GroupId;

        await _studentRepository.UpdateAsync(student);
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student is null)
            throw new Exception("Tələbə tapılmadı.");

        await _studentRepository.DeleteAsync(student);
    }
}