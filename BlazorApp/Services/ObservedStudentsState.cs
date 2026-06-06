using BlazorApp.Models;

namespace BlazorApp.Services;

/// <summary>
/// Shared state for observed students.
/// Registered as Scoped – one instance per Blazor Server circuit.
/// Never Singleton, which would share state across all users.
/// </summary>
public class ObservedStudentsState
{
    private readonly List<StudentDto> _observed = [];

    /// <summary>Raised whenever the list changes so subscribed components re-render.</summary>
    public event Action? OnChange;

    public IReadOnlyList<StudentDto> ObservedStudents => _observed.AsReadOnly();
    public int Count => _observed.Count;

    public bool IsObserved(int studentId) => _observed.Any(s => s.Id == studentId);

    public void Add(StudentDto student)
    {
        if (!IsObserved(student.Id))
        {
            _observed.Add(student);
            OnChange?.Invoke();
        }
    }

    public void Remove(int studentId)
    {
        var student = _observed.FirstOrDefault(s => s.Id == studentId);
        if (student is not null)
        {
            _observed.Remove(student);
            OnChange?.Invoke();
        }
    }

    public void Toggle(StudentDto student)
    {
        if (IsObserved(student.Id)) Remove(student.Id);
        else Add(student);
    }
}
