namespace StudentApi.Models;

public class StudentCourseDto
{
    public int StudentId{get;set;}
    public int CourseId{get;set;}
    public DateTime AssignedAt{get;set;}

    public string CourseName{get;set;} = string.Empty;

    public int Ects{get;set;}
}

public class AssignCourseRequest
{
    public int CourseId{get;set;}
}