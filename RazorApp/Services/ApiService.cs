using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Frontend.Services;

public class ApiService
{
    private readonly HttpClient _client;
    private readonly ILogger<ApiService> _logger;

    public ApiService(HttpClient client, ILogger<ApiService> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<T> GetAsync<T>(string endpoint, string auth_token=null, Dictionary<string, string> queryParams = null)
    {
        var url = BuildUrlWithQuery(endpoint, queryParams);
        if (auth_token != null)
            _client.DefaultRequestHeaders.Add("Authorization", $"Bearer {auth_token}");
        var response = await _client.GetAsync(url);
        return await HandleResponse<T>(response);
    }

    public async Task<T> PostAsync<T>(string endpoint, T body)
    {
        var content = CreateJsonContent(body);
        var response = await _client.PostAsync(endpoint, content);
        return await HandleResponse<T>(response);
    }

    public async Task<string> PostAsync(string endpoint, object body)
    {
        var content = CreateJsonContent(body);
        var response = await _client.PostAsync(endpoint, content);
        return await HandleResponse(response);
    }

    public async Task<T> PutAsync<T>(string endpoint, object body)
    {
        var content = CreateJsonContent(body);
        var response = await _client.PutAsync(endpoint, content);
        return await HandleResponse<T>(response);
    }

    public async Task<string> PutAsync(string endpoint, object body)
    {
        var content = CreateJsonContent(body);
        var response = await _client.PutAsync(endpoint, content);
        return await HandleResponse(response);
    }

    public async Task<TResponse?> PatchAsync<TRequest, TResponse>(string endpoint, TRequest body)
    {
        var content = CreateJsonContent(body);
        var response = await _client.PatchAsync(endpoint, content);
        return await HandleResponse<TResponse>(response);
    }

    public async Task<bool> DeleteAsync(string endpoint)
    {
        var response = await _client.DeleteAsync(endpoint);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteWithBodyAsync<TRequest>(string endpoint, TRequest body)
    {
        var request = new HttpRequestMessage
        {
            Method = HttpMethod.Delete,
            RequestUri = new Uri(_client.BaseAddress!, endpoint),
            Content = CreateJsonContent(body)
        };

        var response = await _client.SendAsync(request);
        return response.IsSuccessStatusCode;
    }

    private StringContent CreateJsonContent<T>(T data)
    {
        var json = JsonSerializer.Serialize(data);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }


    private async Task<string> HandleResponse(HttpResponseMessage response)
    {
        try
        {
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException(errorContent);
            }

            return await response.Content.ReadAsStringAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
     
    }

    private async Task<T> HandleResponse<T>(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException(errorContent,null,response.StatusCode);
        }

        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(content);
    }

    private string BuildUrlWithQuery(string endpoint, Dictionary<string, string>? queryParams)
    {
        if (queryParams == null || queryParams.Count == 0)
            return endpoint;

        var queryString = string.Join("&", queryParams.Select(kvp =>
            $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));

        return $"{endpoint}?{queryString}";
    }
}