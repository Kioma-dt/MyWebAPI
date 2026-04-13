using System.Text.Json.Serialization;

namespace DataAccess.Models
{
    public class EnrollmentEntity
    {
        public Guid Id { get; set; } 
        public Guid StudentId { get; set; }
        [JsonIgnore]
        public StudentEntity? Student { get; set; }

        public Guid CourseId { get; set; }
        [JsonIgnore] 
        public CourseEntity? Course { get; set; }

        public List<int> Marks { get; set; } = [];
        public double Progress { get; set; } = 0;
    }
}
