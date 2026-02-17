using BlogsProject.API.Models.Domain;

namespace BlogsProject.API.Repository
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetAllCategories();
        Task<IEnumerable<Category>> GetCategoriesWithBlogPosts();
        Task <Category> GetCategoryById(int id);
        Task<Category> CreateCategory(Category category);
        Task<Category> UpdateCategory(Category category);
        Task<bool> DeleteCategory(int id);
    }
}
