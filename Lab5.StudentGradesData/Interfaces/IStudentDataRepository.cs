using Lab5.StudentGradesData.Models;

namespace Lab5.StudentGradesData.Interfaces
{
    public interface IStudentDataRepository
    {
        Task<Student[]> GetListAsync();

        Task<Grade[]> GetGradesAsync(int studentId);
    }
}
