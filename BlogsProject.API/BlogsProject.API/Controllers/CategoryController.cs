using BlogsProject.API.Models.Domain;
using BlogsProject.API.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BlogsProject.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryController(ICategoryRepository categoryRepository)
        {
            this._categoryRepository = categoryRepository;
            
        }

        [HttpGet("GetAllCategory")]
        public async Task<IActionResult> GetAllCategory()
        {
           var list=await _categoryRepository.GetAllCategories();
           if(list!=null)
            {
                return Ok(list);
            }
            else
            {
                return NotFound();
            }
        }
        [HttpGet("categories-with-posts")]
        public async Task<IActionResult> CategoriesWithBlogPosts()
        {
            var categories=await _categoryRepository.GetCategoriesWithBlogPosts();
            return Ok(categories);
        }
        [HttpGet("GetByCatId/{id}")]
        public async Task<IActionResult> GetByCatId(int id)
        {
            var category = await _categoryRepository.GetCategoryById(id);
            if (category != null)
            {
                return Ok(category);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateCategory([FromBody] Category category)
        {
            var result = await _categoryRepository.CreateCategory(category);
            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return NotFound();
            }

        }
        [HttpPut]
        public async Task<IActionResult> UpdateCategory([FromBody] Category category)
        {
            var result = await _categoryRepository.UpdateCategory(category);
            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return NotFound();
            }
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            bool isDeleted=await _categoryRepository.DeleteCategory(id);
            if (isDeleted)
                return Ok("Category deleted successfully.");

            return NotFound("Category not found.");
        }
    }
}
