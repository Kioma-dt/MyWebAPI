using DataAccess.Models;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ASPPART.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        readonly ICoursesRepository _coursesRepository;

        public CourseController(ICoursesRepository coursesRepository)
        {
            _coursesRepository = coursesRepository;
        }

        [HttpGet("api-get-all")]
        public async Task<IEnumerable<CourseEntity>> GetAllAync()
        {
            return await _coursesRepository.GetAllAsync();
        }

        [HttpPost("api-create")]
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
