using BlogsProject.API.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlogsProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CreateTablesController : ControllerBase
    {
        private readonly ICreateDBTablesRepository _dbTablesRepository;
        public CreateTablesController(ICreateDBTablesRepository dBTablesRepository)
        {
            _dbTablesRepository = dBTablesRepository;
            
        }
        [HttpPost("initialize")]
        public async Task<IActionResult> InitializeDatabase()
        {
            await _dbTablesRepository.CreateTablesAsync();
            return Ok("Tables created successfully!");
        }
    }
}
