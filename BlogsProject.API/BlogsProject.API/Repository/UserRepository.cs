using BlogsProject.API.Models.Domain;
using Dapper;
using System.Data;

namespace BlogsProject.API.Repository
{
    public class UserRepository: IUserRepository
    {
        private readonly IDbConnection _db;

        public UserRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<User> GetUserByUsernameOrEmail(string usernameOrEmail)
        {
            string sql = "SELECT * FROM Users WHERE Username = @UsernameOrEmail OR Email = @UsernameOrEmail";
            return await _db.QueryFirstOrDefaultAsync<User>(sql, new { UsernameOrEmail = usernameOrEmail });
        }

        public async Task<int> Register(User user)
        {
            string sql = @"INSERT INTO Users (Username, Email, PasswordHash)
                   VALUES (@Username, @Email, @PasswordHash);
                   SELECT CAST(SCOPE_IDENTITY() as int);"; // ✅ This will return inserted Id

            var userId = await _db.QuerySingleAsync<int>(sql, user);
            return userId;
        }

    }

}
