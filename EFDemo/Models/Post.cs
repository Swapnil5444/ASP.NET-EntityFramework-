namespace EFDemo.Models
{
    public class Post
    {
        public int PostId { get; set; } //Primary Key

        public string Title { get; set; }

        public string Content { get; set; }

        //Foreign Key property for related Blog
        public int BlogId { get; set; }

        //Navigation Property:A Post belongs to one Blog.
        public Blog? Blog { get; set; }

    }
}
