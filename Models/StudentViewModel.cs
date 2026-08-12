using System.ComponentModel.DataAnnotations;

namespace mvc_pattern.Models;

public class StudentViewModel
{
    [Key]
    public int Id {get; set;}

    [Required (ErrorMessage = "FullName Required.")]
    public string? Name {get; set;}

    [Required (ErrorMessage = "Email Required.")]
    public string? Email {get; set;}
}
