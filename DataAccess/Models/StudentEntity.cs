using System.Text.Json.Serialization;

namespace DataAccess.Models
{
    public class StudentEntity
    {
        public Guid Id { get; set; }

        public string UserName { get; set; } = String.Empty;
        [JsonIgnore]
        public List<CourseEntity> Courses { get; set; } = [];
    }
}
