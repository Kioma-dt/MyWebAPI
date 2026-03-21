using DataAccess.Models;

namespace DataAccess.Repositories
{
    public interface IAuthorsRepository
    {
        Task<List<AuthorEntity>> GetAllAsync();
        Task AddAuthorAsync(AuthorEntity author);
    }

    public interface ICoursesRepository
    {
        Task<List<CourseEntity>> GetAllAsync();
        Task AddCourseAsync(CourseEntity course);
    }
}
