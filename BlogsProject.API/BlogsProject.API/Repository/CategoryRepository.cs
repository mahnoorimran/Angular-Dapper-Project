
using BlogsProject.API.Data;
using BlogsProject.API.Models.Domain;
using Dapper;
using System.Reflection.Metadata;

namespace BlogsProject.API.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            this._context = context;
            
        }
        public async Task<Category> CreateCategory(Category category)
        {
            var sql = "INSERT INTO Category (Name) VALUES (@Name); SELECT SCOPE_IDENTITY();";

            using var connection = _context.CreateConnection();

            // Execute and get the newly inserted Category ID
            var newId = await connection.ExecuteScalarAsync<int>(sql, category);

            category.Id = newId;

            return category;

        }

        public async Task<bool> DeleteCategory(int categoryId)
        {
            //if you want to delete only category
            //var query = "Delete from Category where Id= @id";
            //using var connection = _context.CreateConnection();
            //int rowsAffected = await connection.ExecuteAsync(query, new { id });
            //return rowsAffected > 0;

            //if i remove category than all the related blogposts also deleted..
            using var connection = _context.CreateConnection();
            var deleteBlogquery = "Delete from BlogPost where CategoryId= @categoryId";
            await connection.ExecuteAsync(deleteBlogquery, new {categoryId});
            var categoryDeletequery = "Delete from Category where Id= @categoryId";
            int rowAffected= await connection.ExecuteAsync(categoryDeletequery, new {categoryId});
            return rowAffected > 0;


        }

        public async Task<List<Category>> GetAllCategories()
        {
            var query = "SELECT * FROM Category";
            
            using (var connection = _context.CreateConnection())
            {
                var result = await connection.QueryAsync<Category>(query);
                return result.ToList();
            }
        }

        public async Task<IEnumerable<Category>> GetCategoriesWithBlogPosts()
        {
            var sql = @"
    SELECT 
        c.Id, c.Name, 
        b.Id AS Id, b.Title, b.Description, b.Author, b.CategoryId
    FROM Category c
    LEFT JOIN BlogPost b ON c.Id = b.CategoryId";

            var categoryDictionary = new Dictionary<int, Category>();

            using var connection = _context.CreateConnection();

            var categories = await connection.QueryAsync<Category, BlogPost, Category>(
                sql,
                (category, blogPost) =>
                {
                    if (!categoryDictionary.TryGetValue(category.Id, out var categoryEntry))
                    {
                        categoryEntry = category;
                        categoryEntry.BlogPosts = new List<BlogPost>();
                        categoryDictionary.Add(category.Id, categoryEntry);
                    }

                    if (blogPost != null)
                    {
                        categoryEntry.BlogPosts.Add(blogPost);
                    }

                    return categoryEntry;
                },
                splitOn: "Id"//blogpostId
            );

            return categories.Distinct();
        }

        public async Task<Category> GetCategoryById(int id)
        {
            var query = "Select * from Category where Id= @id";
            using (var connection = _context.CreateConnection())
            {
                var category= await connection.QueryFirstOrDefaultAsync<Category>(query, new {id});
                return category;

            }
        }

        public async Task<Category> UpdateCategory(Category category)
        {
            var sql = "UPDATE Category SET Name = @Name WHERE Id = @Id";

            using var connection = _context.CreateConnection();

            var rowsAffected = await connection.ExecuteAsync(sql,category);

            if (rowsAffected > 0)
            {
                return category; // Return updated category
            }
            else
            {
                return null; // If update fails
            }
        }

        
    }
}
