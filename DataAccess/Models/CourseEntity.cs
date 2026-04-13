using System.Text.Json.Serialization;

namespace DataAccess.Models
{
    public class CourseEntity
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = String.Empty;

        public string Description { get; set; } = String.Empty;

        public decimal Price { get; set; } = 0;

        public Guid AuthorId;

        [JsonIgnore]
        public AuthorEntity? Author { get; set; }
        [JsonIgnore]
        public List<LessonEntity> Lessons { get; set; } = [];
        //[JsonIgnore]
        //public List<StudentEntity> Students { get; set; } = [];
        [JsonIgnore]
        public List<EnrollmentEntity> Enrollments { get; set; } = [];
    }
}
