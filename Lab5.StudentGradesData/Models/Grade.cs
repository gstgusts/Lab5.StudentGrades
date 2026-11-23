using System.Text.Json.Serialization;

namespace Lab5.StudentGradesData.Models
{
    public class Grade
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("value")]
        public int? Value { get; set; }

        [JsonPropertyName("comment")]
        public string? Comment { get; set; }

        [JsonPropertyName("date")]
        public DateTime? Date { get; set; }

        [JsonPropertyName("subject")]
        public Subject? Subject { get; set; }
    }
}
