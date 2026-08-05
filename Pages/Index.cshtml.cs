using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace SierraTangoForum.Pages
{
    public class IndexModel : PageModel
    {
        static readonly HttpClient httpClient = new();
        public List<string> Posts { get; private set; }
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public async Task OnGet()
        {
            Posts = await GetPosts();
        }

        public async Task<List<string>> GetPosts()
        {
            List<string> posts = new();
            HttpResponseMessage httpResponse = await httpClient.GetAsync("https://jsonplaceholder.typicode.com/posts");
            
            if ((int)httpResponse.StatusCode == 200)
            {
                JsonElement jsonRoot = JsonDocument.Parse(await httpResponse.Content.ReadAsStringAsync()).RootElement;

                foreach (var thing in jsonRoot.EnumerateArray())
                {
                    posts.Add(thing.ToString());
                }
            }

            return posts;
        }
    }
}
