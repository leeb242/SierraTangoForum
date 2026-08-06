using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SierraTangoForum.API;
using SierraTangoForum.Components;
using System.Text.Json;


namespace SierraTangoForum.Pages;


public class IndexModel : PageModel
{
    // Private properties
    private readonly ILogger<IndexModel> _logger;
    private PostAPI Api = new PostAPI();


    // Public properties
    [BindProperty] public Post NewPost { get; set; }
    public List<Post> Posts { get; private set; }
    

    // Constructors
    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }


    // Public methods
    public async Task OnGetAsync()
    {
        Posts = await Api.GetAsync() ?? new();
    }

    public async Task OnPostAsync()
    {
        Posts = await Api.GetAsync() ?? new();

        if (await Api.PutAsync(NewPost) is not null)
        {
            Posts.Insert(0, NewPost);
        }
    }
}
