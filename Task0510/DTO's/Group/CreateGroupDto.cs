using System.ComponentModel.DataAnnotations;

public class CreateGroupDto
{
    [Required]
    public string Name { get; set; }
}