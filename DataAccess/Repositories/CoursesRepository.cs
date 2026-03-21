using DataAccess;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{  
    public class CoursesRepository : ICoursesRepository
    {
        private readonly LearningDbContext _dbContext;

        public CoursesRepository(LearningDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddCourseAsync(CourseEntity course)
        {
            await _dbContext.AddAsync(course);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<CourseEntity>> GetAllAsync()
        {
            return await _dbContext.Courses
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
