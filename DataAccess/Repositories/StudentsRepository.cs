using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public interface IStudentsRepository
    {
        Task<IEnumerable<StudentEntity>> GetAllAsync();
        Task<StudentEntity> GetByIdAsync(Guid id);
        Task Add(StudentEntity student);
        //Task<IEnumerable<CourseEntity>> GetCoursesAsync(Guid id);
    }
    public class StudentsRepository : IStudentsRepository
    {
        readonly LearningDbContext _dbContext;

        public StudentsRepository (LearningDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task Add(StudentEntity student)
        {
            await _dbContext.Students
                .AddAsync(student);

            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<StudentEntity>> GetAllAsync()
        {
            return await _dbContext.Students
                .ToListAsync();
        }

        public async Task<StudentEntity> GetByIdAsync(Guid id)
        {
            var student = await _dbContext.Students
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student is null)
            {
                throw new ArgumentException($"No Student {id}");
            }

            return student;
        }

        //public async Task<IEnumerable<CourseEntity>> GetCoursesAsync(Guid id)
        //{
        //    var student = await _dbContext.Students
        //        .FirstOrDefaultAsync(s => s.Id == id);

        //    if (student is null)
        //    {
        //        throw new ArgumentException($"No Student {id}");
        //    }

        //    return student.Courses;
        //}
    }
}
