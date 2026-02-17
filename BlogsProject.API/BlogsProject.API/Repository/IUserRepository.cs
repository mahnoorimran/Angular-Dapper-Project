using BlogsProject.API.Models.Domain;

namespace BlogsProject.API.Repository
{
    public interface IUserRepository
    {
        Task<User> GetUserByUsernameOrEmail(string usernameOrEmail);
        Task<int> Register(User user);
    }
}
