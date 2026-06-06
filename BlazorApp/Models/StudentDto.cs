using System.ComponentModel.DataAnnotations;

namespace BlazorApp.Models;

public class StudentDto
{
    public int Id { get; set; }
    public string IndexNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Semester { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}
