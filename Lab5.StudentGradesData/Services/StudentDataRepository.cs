using Lab5.StudentGradesData.Interfaces;
using Lab5.StudentGradesData.Models;

namespace Lab5.StudentGradesData.Services
{
    public class StudentDataRepository(IStudentApiClient apiClient) : IStudentDataRepository
    {
        private readonly IStudentApiClient _studentApiClient = apiClient;

        public async Task<Student[]> GetListAsync()
        {
            var results = await _studentApiClient.GetItemsAsync<Student>($"{StudentApiConstants.StudentsUrl}");
            return results;
        }

        public async Task<Student[]> SearchAsync(string? code, string? name, string? surname)
        {
            var results = await _studentApiClient.GetItemsAsync<Student>($"{StudentApiConstants.StudentsUrl}/Search?code={code}&name={name}&surname={surname}");
            return results;
        }

        public async Task<Grade[]> GetGradesAsync(int studentId)
        {
            var results = await _studentApiClient.GetItemsAsync<Grade>($"{StudentApiConstants.StudentsUrl}/{studentId}/grades");
            return results;
        }
    }
}
