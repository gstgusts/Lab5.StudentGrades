using Lab5.StudentGradesData.Models;

namespace Lab5.StudentGradesData.Interfaces
{
    public interface IStudentDataRepository
    {
        Task<Student[]> GetListAsync();

        Task<Student[]> SearchAsync(string? code, string? name, string? surname);

        Task<Grade[]> GetGradesAsync(int studentId);
    }
}
