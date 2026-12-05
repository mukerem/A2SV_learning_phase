class Program
{
    static void Main(string[] args)
    {
        using (var context = new ApplicationDbContext())
        {
            var postService = new PostService(context);
            var commentService = new CommentService(context);

            var post = new Post { Title = "My First Post", Content = "This is the content of my first post" };
            postService.AddPost(post);

            var comment = new Comment { Text = "This is a comment", PostId = post.Id };
            commentService.AddComment(comment);
            
            // More logic for interacting with posts and comments...
        }
    }
}
