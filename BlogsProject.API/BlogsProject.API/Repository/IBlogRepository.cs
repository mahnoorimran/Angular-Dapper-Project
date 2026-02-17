using BlogsProject.API.Models.Domain;

namespace BlogsProject.API.Repository
{
    public interface IBlogRepository
    {
        Task<List<BlogPost>> GetAll();
        Task<BlogPost> GetById(int id);

        Task<BlogPost> Create(BlogPost blog);

        Task<BlogPost> Update(BlogPost blog, int id);
        Task<bool> Remove(int id);
    }
}
