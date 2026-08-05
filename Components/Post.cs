namespace SierraTangoForum.Components;


public class Post
{
    // Properties
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public string Title { get; private set; }
    public string Body { get; private set; }


    // Constructors
    public Post(int id, int userId, string title, string body)
    {
        Id = id;
        UserId = userId;
        Title = title;
        Body = body;
    }
}
