using System.ComponentModel.DataAnnotations;

public class UpdateGroupDto
{
    [Required]
    public string Name { get; set; }
}