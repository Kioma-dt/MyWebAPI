using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public interface IAuthorsRepository
    {
        Task<List<AuthorEntity>> GetAllAsync();
        Task<AuthorEntity> GetByIdAsync(Guid id);
        Task<AuthorEntity> GetByNameAsync(string authorName);
        Task<CourseEntity> GetCourseAsync(Guid authorId);
        Task AddAuthorAsync(AuthorEntity author);
        Task ChangeNameAsync(Guid authorId,string newName);
    }
    public class AuthorsRepository : IAuthorsRepository
    {
        private readonly LearningDbContext _dbContext;

        public AuthorsRepository(LearningDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<AuthorEntity>> GetAllAsync()
        {
            return await _dbContext.Authors
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<AuthorEntity> GetByIdAsync(Guid id)
        {
            var author = await _dbContext.Authors
                .FirstOrDefaultAsync(a => a.Id == id);

            if (author is null)
            {
                throw new ArgumentException($"No Author {id}");
            }

            return author;
        }
        public async Task<AuthorEntity> GetByNameAsync(string authorName)
        {
            var author = await _dbContext.Authors
                .FirstOrDefaultAsync(a => a.UserName == authorName);

            if (author is null)
            {
                throw new ArgumentException($"No Author {authorName}");
            }

            return author;
        }
        public async Task ChangeNameAsync(Guid authorId, string newName)
        {
            var author = await _dbContext.Authors
                .FirstOrDefaultAsync(a => a.Id == authorId);

            if (author is null)
            {
                throw new ArgumentException($"No Author {authorId}");
            }

            author.UserName = newName;
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddAuthorAsync(AuthorEntity author)
        {
            await _dbContext.AddAsync(author);
            await _dbContext.SaveChangesAsync();
        }


        public async Task<CourseEntity> GetCourseAsync(Guid authorId)
        {
            var author = await _dbContext.Authors
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.Id == authorId);

            if (author is null)
            {
                throw new ArgumentException($"No Author {authorId}");
            }

            if (author.Course is null)
            {

                throw new ArgumentException($"No Course of Author {authorId}");
            }

            return author.Course;
        }
    }
}
