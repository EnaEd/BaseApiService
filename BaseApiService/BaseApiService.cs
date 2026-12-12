using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BaseApiService;

public sealed class BaseApiService
{
    /// <summary>
    /// http client
    /// </summary>
    private readonly HttpClient _httpClient;

    /// <summary>
    /// json serializer options
    /// </summary>
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// ctor available only for builder
    /// </summary>
    internal BaseApiService(HttpClient httpClient, JsonSerializerOptions jsonOptions)
    {
        _httpClient = httpClient;
        _jsonOptions = jsonOptions;
    }

    /// <summary>
    /// create builder for service setup
    /// </summary>
    public static BaseApiServiceBuilder CreateBuilder() => new();

    /// <summary>
    /// get deserilized data from "GET" request
    /// </summary>
    public async Task<T> GetAsync<T>(string pathToEndpoint)
    {
        HttpResponseMessage responseMessage = await _httpClient.GetAsync(pathToEndpoint);
        responseMessage.EnsureSuccessStatusCode();
        string responseResult = await responseMessage.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(responseResult, _jsonOptions);
    }

    /// <summary>
    /// get full response message from "GET" request
    /// </summary>
    public Task<HttpResponseMessage> ExecuteGetAsync(string pathToEndpoint) => _httpClient.GetAsync(pathToEndpoint);

    /// <summary>
    /// get deserilized data from "POST" request
    /// </summary>
    public async Task<T> PostAsync<T>(string pathToEndpoint, object data)
    {
        HttpResponseMessage responseMessage = await ExecutePostAsync(pathToEndpoint, data);
        responseMessage.EnsureSuccessStatusCode();
        string responseResult = await responseMessage.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(responseResult, _jsonOptions);
    }

    /// <summary>
    /// get full response message from "POST" request
    /// </summary>
    public Task<HttpResponseMessage> ExecutePostAsync(string pathToEndpoint, object data)
    {
        var content = JsonSerializer.Serialize(data, _jsonOptions);
        return _httpClient.PostAsync(pathToEndpoint, new StringContent(content, Encoding.UTF8, "application/json"));
    }
}
