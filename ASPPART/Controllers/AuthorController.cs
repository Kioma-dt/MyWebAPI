using DataAccess.Models;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ASPPART.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorController : ControllerBase
    {
        readonly IAuthorsRepository _authorsRepository;

        public AuthorController(IAuthorsRepository authorsRepository)
        {
            _authorsRepository = authorsRepository;
        }

        [HttpGet("api-get-all")]
        public async Task<IEnumerable<AuthorEntity>> GetAllAync()
        {
            return await _authorsRepository.GetAllAsync();
        }

        [HttpPost("api-create")]
        public async Task<IActionResult> CreateCourse([FromBody] AuthorEntity author)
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
    }
}
