using StudentApi.Models;

namespace StudentApi.Data;

public class InMemoryStore
{
    private int _nextStudentId = 4;
    private int _nextCourseId = 6;

    public List<StudentDto> Students { get; } = new()
    {
        new() { Id = 1, IndexNumber = "s11111", FirstName = "Anna",   LastName = "Kowalska",  Email = "anna.kowalska@uni.edu",  Semester = 3 },
        new() { Id = 2, IndexNumber = "s22222", FirstName = "Marek",  LastName = "Nowak",     Email = "marek.nowak@uni.edu",    Semester = 5 },
        new() { Id = 3, IndexNumber = "s33333", FirstName = "Julia",  LastName = "Wiśniewska",Email = "julia.w@uni.edu",        Semester = 1 },
    };

    public List<CourseDto> Courses { get; } = new()
    {
        new() { Id = 1, Name = "Mathematics",        Ects = 6 },
        new() { Id = 2, Name = "Algorithms",         Ects = 5 },
        new() { Id = 3, Name = "Databases",          Ects = 4 },
        new() { Id = 4, Name = "Operating Systems",  Ects = 4 },
        new() { Id = 5, Name = "Web Technologies",   Ects = 3 },
    };

    public List<StudentCourseDto> StudentCourses { get; } = new()
    {
        new() { StudentId = 1, CourseId = 1, AssignedAt = DateTime.UtcNow.AddDays(-30), CourseName = "Mathematics",      Ects = 6 },
        new() { StudentId = 1, CourseId = 3, AssignedAt = DateTime.UtcNow.AddDays(-20), CourseName = "Databases",        Ects = 4 },
        new() { StudentId = 2, CourseId = 2, AssignedAt = DateTime.UtcNow.AddDays(-15), CourseName = "Algorithms",       Ects = 5 },
        new() { StudentId = 2, CourseId = 5, AssignedAt = DateTime.UtcNow.AddDays(-10), CourseName = "Web Technologies", Ects = 3 },
    };

    public int NextStudentId() => _nextStudentId++;
    public int NextCourseId()  => _nextCourseId++;
}