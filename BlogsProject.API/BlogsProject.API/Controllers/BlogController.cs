using BlogsProject.API.Models.Domain;
using BlogsProject.API.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlogsProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogController : ControllerBase
    {
        private readonly IBlogRepository _blog;
        public BlogController(IBlogRepository blog)
        {
            this._blog = blog;
            
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll() { 
            var blogslist = await _blog.GetAll();
            if (blogslist != null)
            {
                return Ok(blogslist);
            }
            else
            {
                return NotFound();
            }

            

        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id) {
            var blog = await _blog.GetById(id);
            if (blog != null)
            {
                return Ok(blog);
            }
            else {
                return NotFound();
            }


        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] BlogPost blog)
        {
            var result = await _blog.Create(blog);
            if(result !=null)
            {
                return Ok("Blog Created");
            }
            else
            {
                return BadRequest("Unable to create");
            }



        }
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(BlogPost blog, int id)
        {
            var result = await _blog.Update(blog, id);
            if (result != null)
            {
                return Ok("Blog Updated Successfully!");
            }
            else
            {
                return BadRequest("Unable to Update");
            }
        }

        [HttpDelete("Remove")]
        public async Task<IActionResult> Remove(int id) 
        {
            bool isDeleted = await _blog.Remove(id);

            if (isDeleted)
                return Ok("Blog deleted successfully.");

            return NotFound("Blog not found.");
        }
        

    }
}
