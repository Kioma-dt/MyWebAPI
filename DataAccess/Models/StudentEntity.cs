namespace DataAccess.Models
{
    public class StudentEntity
    {
        public Guid Id { get; set; }

        public string UserName { get; set; } = String.Empty;

        public List<CourseEntity> Courses { get; set; } = [];
    }
}
