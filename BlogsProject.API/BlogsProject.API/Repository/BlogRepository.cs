using BlogsProject.API.Data;
using BlogsProject.API.Models.Domain;
using Dapper;

namespace BlogsProject.API.Repository
{
    public class BlogRepository : IBlogRepository
    {
        private readonly ApplicationDbContext _context;
        public BlogRepository(ApplicationDbContext context)
        {
            this._context = context;
            
        }

        public async Task<BlogPost> Create(BlogPost blog)
        {
            var sql = @"INSERT INTO BlogPost (Title, Description, Author, CategoryId) 
                OUTPUT INSERTED.Id 
                VALUES (@Title, @Description, @Author, @CategoryId);";  //Id return

            using var connection = _context.CreateConnection();
            var newId = await connection.ExecuteScalarAsync<int>(sql, blog);

            blog.Id = newId;  // Assign the returned Id to the blog object
            return blog;


        }

        public async Task<List<BlogPost>> GetAll()
        {
            var sql = "SELECT * FROM BlogPost";
            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<BlogPost>(sql);
                return result.ToList();
            }


        }

        public async Task<BlogPost> GetById(int id)
        {
            var sql = "SELECT * FROM BlogPost where Id =@id";
            using (var connection = _context.CreateConnection())
            {
                var bloglist = await connection.QueryFirstOrDefaultAsync<BlogPost>(sql, new { id });
                return bloglist;
            }
            
        }

        public async Task<bool> Remove(int id)
        {

            //var sql = "DELETE from BlogPost where Id= @id";
            //using var connection = _context.CreateConnection();
            //int rowsAffected = await connection.ExecuteAsync(sql, new { id });
            //return rowsAffected > 0;

            using var connection = _context.CreateConnection();

            // Step 1: Find the category ID of this blog post
            var categoryIdSql = "SELECT CategoryId FROM BlogPost WHERE Id = @id";
            int? categoryId = await connection.ExecuteScalarAsync<int?>(categoryIdSql, new { id });

            // Step 2: Delete the blog post
            var sql = "DELETE FROM BlogPost WHERE Id = @id";
            int rowsAffected = await connection.ExecuteAsync(sql, new { id });

            // Step 3: Remove blog post from the category's list (if exists)
            if (rowsAffected > 0 && categoryId.HasValue)
            {
                // Fetch the category
                var category = await connection.QueryFirstOrDefaultAsync<Category>(
                    "SELECT * FROM Category WHERE Id = @categoryId", new { categoryId }
                );

                if (category != null)
                {
                    // Remove from the category's BlogPosts list
                    category.BlogPosts?.RemoveAll(b => b.Id == id);
                }
            }

            return rowsAffected > 0;
        }

        

        public async Task<BlogPost> Update(BlogPost blog, int id)
        {
            var sql = @"UPDATE BlogPost 
                    SET Title = @Title, Description = @Description, Author = @Author , CategoryId = @CategoryId
                    WHERE Id = @Id";

            using var connection = _context.CreateConnection();

            var rowsAffected = await connection.ExecuteAsync(sql,new { blog.Title, blog.Description, blog.Author, blog.CategoryId, Id = id });

            return rowsAffected > 0 ? blog : null;
        }
    }
}
