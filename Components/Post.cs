namespace SierraTangoForum.Components;


public class Post
{
    // Properties
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }


    // Constructors
    public Post()
    {
        // Included to satisfy the property binding for "NewPost"
    }

    public Post(int id, int userId, string title, string body)
    {
        Id = id;
        UserId = userId;
        Title = title;
        Body = body;
    }
}
