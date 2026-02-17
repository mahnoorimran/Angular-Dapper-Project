

using Microsoft.Data.SqlClient;
using System.Data;

namespace BlogsProject.API.Data
{
    public class ApplicationDbContext
    {
        private readonly IConfiguration _configuration;
        private readonly string connectionString;
        public ApplicationDbContext(IConfiguration configuration)
        {
            this._configuration = configuration;
            this.connectionString = this._configuration.GetConnectionString("DefaultConnectionString");

        }
        public IDbConnection CreateConnection()=> new SqlConnection(connectionString);
        
    }
}
