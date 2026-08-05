using Microsoft.Extensions.Hosting;
using SierraTangoForum.Components;
using System.Text;
using System.Text.Json;
using System.Linq;


namespace SierraTangoForum.API;


public class PostAPI
{
    // Properties
    private readonly HttpClient httpClient;


    // Constructors
    public PostAPI()
    {
        httpClient = new();
    }


    // Methods
    public async Task<List<Post>>Get()
    {
        List<Post> output = new();
        HttpResponseMessage httpResponse = await httpClient.GetAsync("https://jsonplaceholder.typicode.com/posts");


        httpResponse.EnsureSuccessStatusCode();
        output = JsonSerializer.Deserialize<List<Post>>(
            await httpResponse.Content.ReadAsStringAsync(),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return output.OrderByDescending(o => o.Id).ToList();
    }

    public async Task<Post?> Put(Post post)
    {
        HttpResponseMessage httpResponse = await httpClient.PostAsJsonAsync("https://jsonplaceholder.typicode.com/posts", post);
        httpResponse.EnsureSuccessStatusCode();
        return await httpResponse.Content.ReadFromJsonAsync<Post>();
    }
}