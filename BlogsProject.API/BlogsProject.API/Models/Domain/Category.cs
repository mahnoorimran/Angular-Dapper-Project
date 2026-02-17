using System.ComponentModel.DataAnnotations.Schema;

namespace BlogsProject.API.Models.Domain
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<BlogPost> BlogPosts { get; set; }= new List<BlogPost>();
        

    }
}
