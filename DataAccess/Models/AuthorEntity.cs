using System.Text.Json.Serialization;

namespace DataAccess.Models
{
    public class AuthorEntity
    {
        public Guid Id {  get; set; }

        public string UserName { get; set; } = String.Empty;

        [JsonIgnore]
        public CourseEntity? Course { get; set; }
    }
}
