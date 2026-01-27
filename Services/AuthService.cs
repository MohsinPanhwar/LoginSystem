using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

public class AuthService
{
    private readonly HttpClient _client;

    public AuthService(IHttpClientFactory httpClientFactory)
    {
        _client = httpClientFactory.CreateClient("TaskFlowApi");
    }

    public async Task<string?> LoginAsync(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("api/auth/login", new
        {
            Email = email,
            Password = password
        });

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadAsStringAsync();
    }

    public async Task<bool> RegisterAsync(string name, string email, string password)
    {
        var registerData = new
        {
            Name = name,
            Email = email,
            Password = password
        };

        var response = await _client.PostAsJsonAsync("api/auth/register", registerData);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception(error);
        }

        return true;
    }
}
