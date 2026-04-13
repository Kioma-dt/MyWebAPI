using DataAccess;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public interface ICoursesRepository
    {
        Task<List<CourseEntity>> GetAllAsync();
        Task<CourseEntity> GetByIdAsync(Guid id);
        Task<AuthorEntity> GetAuthorAsync(Guid id);
        Task AddCourseAsync(CourseEntity course);
        //Task AddStudent(Guid id, Guid studentId);
    }
    public class CoursesRepository : ICoursesRepository
    {
        private readonly LearningDbContext _dbContext;

        public CoursesRepository(LearningDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<CourseEntity>> GetAllAsync()
        {
            return await _dbContext.Courses
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<CourseEntity> GetByIdAsync(Guid id)
        {
            var course = await _dbContext.Courses
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course is null)
            {
                throw new ArgumentException($"No Course {id}");
            }

            return course;
        }

        public async Task<AuthorEntity> GetAuthorAsync(Guid courseId)
        {
            var course = await _dbContext.Courses
                .Include(c => c.Author)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course is null)
            {
                throw new ArgumentException($"No Course {courseId}");
            }
            
            if (course.Author is null)
            {
                throw new ArgumentException($"No Author of Course {courseId}");
            }
            return course.Author;
        }

        public async Task AddCourseAsync(CourseEntity course)
        {
            //var author = await _dbContext.Authors
            //    .FirstOrDefaultAsync(a => a.Id == course.AuthorId);

            //if (author is null)
            //{
            //    throw new ArgumentException($"No Author {course.AuthorId}");
            //}

            await _dbContext.AddAsync(course);         

            //author.CourseId = course.Id;
            await _dbContext.SaveChangesAsync();
        }

        //public async Task AddStudent(Guid id, Guid studentId)
        //{
        //    var course = await _dbContext.Courses
        //        .FirstOrDefaultAsync(c => c.Id == id);

        //    if (course is null)
        //    {
        //        throw new ArgumentException($"No Course {id}");
        //    }

        //    var student = await _dbContext.Students
        //        .FirstOrDefaultAsync(s => s.Id == studentId);

        //    if (student is null)
        //    {
        //        throw new ArgumentException($"No Student {studentId}");
        //    }

        //    course.Students.Add(student);
        //    student.Courses.Add(course);
        //    await _dbContext.SaveChangesAsync();
        //}
    }
}
