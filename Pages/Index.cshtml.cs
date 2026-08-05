using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SierraTangoForum.API;
using SierraTangoForum.Components;
using System.Text.Json;


namespace SierraTangoForum.Pages;


public class IndexModel : PageModel
{
    // Properties
    private PostAPI Api = new PostAPI();
    [BindProperty]
    public Post NewPost { get; set; }
    public List<Post> Posts { get; private set; }
    private readonly ILogger<IndexModel> _logger;


    // Constructors
    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }


    // Methods
    public async Task OnGetAsync()
    {
        Posts = await Api.Get() ?? new();
    }

    public async Task OnPostAsync()
    {
        Posts = await Api.Get() ?? new();

        if (await Api.Put(NewPost) is not null)
        {
            Posts.Insert(0, NewPost);
        }
    }
}
