using System.Text.Json.Serialization;

namespace DataAccess.Models
{
    public class LessonEntity
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = String.Empty;

        public string Description { get; set; } = String.Empty;

        public string LessonText { get; set; } = String.Empty;

        public Guid CouresId { get; set; }
        [JsonIgnore]
        public CourseEntity? Course { get; set; }

    }
}
