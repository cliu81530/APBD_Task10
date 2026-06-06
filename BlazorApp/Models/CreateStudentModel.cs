using System.ComponentModel.DataAnnotations;

namespace BlazorApp.Models;

/// <summary>Form model for EditForm – has Data Annotations for client-side validation.</summary>
public class CreateStudentModel
{
    [Required(ErrorMessage = "Index number is required.")]
    [StringLength(10, MinimumLength = 2, ErrorMessage = "Index number must be 2–10 characters.")]
    public string IndexNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "First name is required.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8.")]
    public int Semester { get; set; } = 1;
}
