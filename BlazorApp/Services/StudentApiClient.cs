using System.Net.Http.Json;
using BlazorApp.Models;

namespace BlazorApp.Services;


public class StudentApiClient(HttpClient http)
{
    // ── Students ──────────────────────────────────────────────────────────────

    public Task<List<StudentDto>?> GetStudentsAsync() =>
        http.GetFromJsonAsync<List<StudentDto>>("api/students");

    public Task<StudentDto?> GetStudentAsync(int id) =>
        http.GetFromJsonAsync<StudentDto>($"api/students/{id}");

    public async Task<StudentDto> CreateStudentAsync(CreateStudentModel model)
    {
        var response = await http.PostAsJsonAsync("api/students", model);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<StudentDto>())!;
    }

    // ── Courses ───────────────────────────────────────────────────────────────

    public Task<List<CourseDto>?> GetCoursesAsync() =>
        http.GetFromJsonAsync<List<CourseDto>>("api/courses");

    public Task<List<StudentCourseDto>?> GetStudentCoursesAsync(int studentId) =>
        http.GetFromJsonAsync<List<StudentCourseDto>>($"api/students/{studentId}/courses");

    public async Task AssignCourseAsync(int studentId, int courseId)
    {
        var response = await http.PostAsJsonAsync(
            $"api/students/{studentId}/courses",
            new { CourseId = courseId });
        response.EnsureSuccessStatusCode();
    }
}
