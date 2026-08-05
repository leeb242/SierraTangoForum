using Microsoft.Extensions.Hosting;
using SierraTangoForum.Components;
using System.Text.Json;


namespace SierraTangoForum.API;


public class PostAPI
{
    private readonly HttpClient httpClient;

    public PostAPI()
    {
        httpClient = new();
    }

    public async Task<List<Post>>Get()
    {
        List<Post> output = new();
        HttpResponseMessage httpResponse = await httpClient.GetAsync("https://jsonplaceholder.typicode.com/posts");


        if ((int)httpResponse.StatusCode == 200)
        {
            output = JsonSerializer.Deserialize<List<Post>>(
                await httpResponse.Content.ReadAsStringAsync(),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
        }

        return output;
    }
}
