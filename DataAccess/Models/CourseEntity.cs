namespace DataAccess.Models
{
    public class CourseEntity
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = String.Empty;

        public string Description { get; set; } = String.Empty;

        public decimal Price { get; set; } = 0;

        public Guid AuthorId { get; set; }

        public AuthorEntity? Author { get; set; }

        public List<LessonEntity> Lessons { get; set; } = [];

        public List<StudentEntity> Students { get; set; } = [];
    }
}
