using System.ComponentModel.DataAnnotations;

public class UpdateStudentDto
{
    [Required]
    [MinLength(3)]
    public string FullName { get; set; }

    [Range(16, 60)]
    public int Age { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    public int GroupId { get; set; }
}