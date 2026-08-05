using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SierraTangoForum.API;
using SierraTangoForum.Components;
using System.Text.Json;


namespace SierraTangoForum.Pages;

public class IndexModel : PageModel
{
    public List<Post> Posts { get; private set; }
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public async Task OnGet()
    {
        Posts = await new PostAPI().Get();
    }
}
