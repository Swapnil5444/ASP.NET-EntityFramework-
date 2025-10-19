namespace EFDemo.Models
{
    public class Blog
    {
        public int BlogId { get; set; } //Convention:Will be treated as Primary Key

        public string Url { get; set; }

        //Navigation property:A Blog can have many Posts.
        public List<Post> Posts { get; set; } = new List<Post>();
    }
}
