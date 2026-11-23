namespace Lab5.StudentGradesData.Interfaces
{
    public interface IStudentApiClient
    {
        Task<T[]> GetItemsAsync<T>(string url) where T : class;
    }
}
