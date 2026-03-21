using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class AuthorsRepository : IAuthorsRepository
    {
        private readonly LearningDbContext _dbContext;

        public AuthorsRepository(LearningDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAuthorAsync(AuthorEntity author)
        {
            await _dbContext.AddAsync(author);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<AuthorEntity>> GetAllAsync()
        {
            return await _dbContext.Authors
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
