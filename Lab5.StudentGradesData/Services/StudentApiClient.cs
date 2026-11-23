using Lab5.StudentGradesData.Interfaces;
using System.Text.Json;

namespace Lab5.StudentGradesData.Services
{
    public class StudentApiClient : IStudentApiClient
    {
        private readonly HttpClient _httpClient = new();

        public static string BaseAddress =
            DeviceInfo.Platform == DevicePlatform.Android ? "http://10.0.2.2:5242" : "http://localhost:5242";

        public async Task<T[]> GetItemsAsync<T>(string url) where T : class
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{BaseAddress}/{url}");
            var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var items = JsonSerializer.Deserialize<T[]>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return items ?? Array.Empty<T>();
        }
    }
}
