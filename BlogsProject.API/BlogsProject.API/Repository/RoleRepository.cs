using BlogsProject.API.Models.Domain;
using Dapper;
using System.Data;

namespace BlogsProject.API.Repository
{
    public class RoleRepository : IRoleRepository
    {
        private readonly IDbConnection _db;

        public RoleRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<Role> GetRoleByName(string roleName)
        {
            string sql = "SELECT * FROM Roles WHERE Name = @Name";
            return await _db.QueryFirstOrDefaultAsync<Role>(sql, new { Name = roleName });
        }

        public async Task AssignRoleToUser(int userId, int roleId)
        {
            string sql = "INSERT INTO UserRoles (UserId, RoleId) VALUES (@UserId, @RoleId)";
            await _db.ExecuteAsync(sql, new { UserId = userId, RoleId = roleId });
        }

        public async Task<IEnumerable<string>> GetUserRoles(int userId)
        {
            string sql = @"SELECT r.Name FROM Roles r
                       INNER JOIN UserRoles ur ON r.Id = ur.RoleId
                       WHERE ur.UserId = @UserId";

            return await _db.QueryAsync<string>(sql, new { UserId = userId });
        }
    }

}
