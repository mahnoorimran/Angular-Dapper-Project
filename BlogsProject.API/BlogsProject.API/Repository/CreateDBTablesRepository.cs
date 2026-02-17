
using BlogsProject.API.Data;
using Dapper;

namespace BlogsProject.API.Repository
{
    public class CreateDBTablesRepository : ICreateDBTablesRepository
    {
        private readonly ApplicationDbContext _context;
      
        public CreateDBTablesRepository(ApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task CreateTablesAsync()
        {
            var sql = @"
        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Category')
        BEGIN
            CREATE TABLE Category (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Name NVARCHAR(100) NOT NULL
            );
        END;

        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'BlogPost')
        BEGIN
            CREATE TABLE BlogPost (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Title NVARCHAR(255) NOT NULL,
                Description NVARCHAR(MAX),
                Author NVARCHAR(100),
                CategoryId INT NOT NULL,
                FOREIGN KEY (CategoryId) REFERENCES Category(Id) ON DELETE CASCADE
            );
        END;";

            using var connection = _context.CreateConnection();
            await connection.ExecuteAsync(sql);
        }
    }
}
