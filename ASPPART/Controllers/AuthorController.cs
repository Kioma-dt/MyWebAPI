using DataAccess.Models;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ASPPART.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorsController : ControllerBase
    {
        readonly IAuthorsRepository _authorsRepository;

        public AuthorsController(IAuthorsRepository authorsRepository)
        {
            _authorsRepository = authorsRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<AuthorEntity>> GetAll()
        {
            return await _authorsRepository.GetAllAsync();
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                return Ok(await _authorsRepository.GetByIdAsync(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("{id:guid}/course")]
        public async Task<IActionResult> GetCourse(Guid id)
        {
            try
            {
                return Ok(await _authorsRepository.GetCourseAsync(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AuthorEntity author)
        {
            try
            {
                await _authorsRepository.AddAuthorAsync(author);

                return Ok($"Created: {author.Id}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> ChangeName(Guid id, [FromQuery] string authorName)
        {
            try
            {
                await _authorsRepository.ChangeNameAsync(id, authorName);

                return Ok($"Name Author: {id} changed to: {authorName}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
