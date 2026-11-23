using System.Text.Json.Serialization;

namespace Lab5.StudentGradesData.Models
{
    public class Subject
    {
        [JsonPropertyName("id")]

        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }
}
