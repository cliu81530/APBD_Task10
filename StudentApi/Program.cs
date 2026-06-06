using StudentApi.Data;
using StudentApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<InMemoryStore>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();

// ── Students ──────────────────────────────────────────────────────────────────

app.MapGet("/api/students", (InMemoryStore store) =>
    Results.Ok(store.Students));

app.MapGet("/api/students/{id:int}", (int id, InMemoryStore store) =>
{
    var student = store.Students.FirstOrDefault(s => s.Id == id);
    return student is null ? Results.NotFound() : Results.Ok(student);
});

app.MapPost("/api/students", (CreateStudentRequest req, InMemoryStore store) =>
{
    if (string.IsNullOrWhiteSpace(req.IndexNumber) ||
        string.IsNullOrWhiteSpace(req.FirstName)   ||
        string.IsNullOrWhiteSpace(req.LastName)    ||
        string.IsNullOrWhiteSpace(req.Email)       ||
        req.Semester is < 1 or > 8)
    {
        return Results.BadRequest("Invalid student data.");
    }

    var student = new StudentDto
    {
        Id          = store.NextStudentId(),
        IndexNumber = req.IndexNumber,
        FirstName   = req.FirstName,
        LastName    = req.LastName,
        Email       = req.Email,
        Semester    = req.Semester,
    };
    store.Students.Add(student);
    return Results.Created($"/api/students/{student.Id}", student);
});

// ── Courses ───────────────────────────────────────────────────────────────────

app.MapGet("/api/courses", (InMemoryStore store) =>
    Results.Ok(store.Courses));

// ── Student courses ───────────────────────────────────────────────────────────

app.MapGet("/api/students/{id:int}/courses", (int id, InMemoryStore store) =>
{
    if (!store.Students.Any(s => s.Id == id))
        return Results.NotFound();

    var courses = store.StudentCourses
        .Where(sc => sc.StudentId == id)
        .ToList();
    return Results.Ok(courses);
});

app.MapPost("/api/students/{id:int}/courses", (int id, AssignCourseRequest req, InMemoryStore store) =>
{
    if (!store.Students.Any(s => s.Id == id))
        return Results.NotFound("Student not found.");

    var course = store.Courses.FirstOrDefault(c => c.Id == req.CourseId);
    if (course is null)
        return Results.BadRequest("Course not found.");

    if (store.StudentCourses.Any(sc => sc.StudentId == id && sc.CourseId == req.CourseId))
        return Results.Conflict("Course already assigned.");

    var entry = new StudentCourseDto
    {
        StudentId  = id,
        CourseId   = req.CourseId,
        AssignedAt = DateTime.UtcNow,
        CourseName = course.Name,
        Ects       = course.Ects,
    };
    store.StudentCourses.Add(entry);
    return Results.Created($"/api/students/{id}/courses", entry);
});

app.Run();