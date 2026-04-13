using DataAccess.Models;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ASPPART.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        readonly ICoursesRepository _coursesRepository;

        public CoursesController(ICoursesRepository coursesRepository)
        {
            _coursesRepository = coursesRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<CourseEntity>> GetAll()
        {
            return await _coursesRepository.GetAllAsync();
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                return Ok(await _coursesRepository.GetByIdAsync(id));              
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id:guid}/author")]
        public async Task<IActionResult> GetAuthor(Guid id)
        {
            try
            {
                return Ok(await _coursesRepository.GetAuthorAsync(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromBody]CourseEntity course)
        {
            try
            {
                await _coursesRepository.AddCourseAsync(course);

                return Ok($"Created: {course.Id}");
            }
            catch (Exception ex) 
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
