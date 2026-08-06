namespace SierraTangoForum.Components;


public class Post
{
	// Public properties
	public string Body { get; set; }
	public int Id { get; set; }
    public string Title { get; set; }
	public int UserId { get; set; }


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
