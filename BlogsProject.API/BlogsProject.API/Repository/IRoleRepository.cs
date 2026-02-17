using BlogsProject.API.Models.Domain;

namespace BlogsProject.API.Repository
{
    public interface IRoleRepository
    {
        Task<Role> GetRoleByName(string roleName);
        Task AssignRoleToUser(int userId, int roleId);
        Task<IEnumerable<string>> GetUserRoles(int userId);
    }
}
