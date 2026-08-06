using Microsoft.Extensions.Hosting;
using SierraTangoForum.Components;
using System.Linq;
using System.Text;
using System.Text.Json;


namespace SierraTangoForum.API;


public class PostAPI
{
    // Private properties
    private readonly HttpClient httpClient;


    // Constructors
    public PostAPI()
    {
        httpClient = new();
    }


    // Public methods
    public async Task<List<Post>>GetAsync()
    {
        HttpResponseMessage httpResponse = await httpClient.GetAsync("https://jsonplaceholder.typicode.com/posts");
        httpResponse.EnsureSuccessStatusCode();

        List<Post> output = JsonSerializer.Deserialize<List<Post>>(
            await httpResponse.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        ) ?? new List<Post>();


        return output.OrderByDescending(o => o.Id).ToList();
    }

    public async Task<Post?> PutAsync(Post post)
    {
        HttpResponseMessage httpResponse = await httpClient.PostAsJsonAsync("https://jsonplaceholder.typicode.com/posts", post);
        httpResponse.EnsureSuccessStatusCode();
        Post? output = await httpResponse.Content.ReadFromJsonAsync<Post>();


        return output;
    }
}