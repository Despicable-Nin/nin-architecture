using System.Net.Http.Json;
using espasyo.API.Data;

namespace espasyo.API.Tests;

public abstract class IntegrationTestBase : IDisposable
{
    protected readonly TestWebApplicationFactory _factory;
    protected readonly HttpClient _client;
    protected readonly ApplicationDbContext _context;

    protected IntegrationTestBase()
    {
        _factory = new TestWebApplicationFactory();
        _client = _factory.CreateClient();
        _context = _factory.CreateContext();
    }

    public void Dispose()
    {
        try
        {
            _context.Database.EnsureDeleted();
        }
        catch
        {
            // Ignore deletion errors
        }
        _factory.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Creates a fresh DbContext scoped to this test to avoid EF tracking conflicts.
    /// </summary>
    protected ApplicationDbContext CreateScopeContext()
    {
        var scope = _factory.CreateContext();
        return scope;
    }

    /// <summary>
    /// Helper to send a JSON POST request and return the response.
    /// </summary>
    protected async Task<HttpResponseMessage> PostJsonAsync<T>(string url, T content)
    {
        return await _client.PostAsJsonAsync(url, content);
    }

    /// <summary>
    /// Helper to send a JSON PUT request and return the response.
    /// </summary>
    protected async Task<HttpResponseMessage> PutJsonAsync<T>(string url, T content)
    {
        return await _client.PutAsJsonAsync(url, content);
    }

    /// <summary>
    /// Helper to send a JSON DELETE request and return the response.
    /// </summary>
    protected async Task<HttpResponseMessage> DeleteAsync(string url)
    {
        return await _client.DeleteAsync(url);
    }

    /// <summary>
    /// Helper to send a GET request and return the response.
    /// </summary>
    protected async Task<HttpResponseMessage> GetAsync(string url)
    {
        return await _client.GetAsync(url);
    }
}
