namespace DataAccess.Models
{
    public class AuthorEntity
    {
        public Guid Id {  get; set; }

        public string UserName { get; set; } = String.Empty;

        public Guid CourseId { get; set; }

        public CourseEntity? Course { get; set; }
    }
}
