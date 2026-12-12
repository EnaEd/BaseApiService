using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace BaseApiService;

public sealed class BaseApiServiceBuilder
{
    private HttpClient? _httpClient;
    private string? _baseUrl;
    private TimeSpan? _timeout;
    private readonly Dictionary<string, string> _headers = [];
    private JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    internal BaseApiServiceBuilder() { }

    public static BaseApiServiceBuilder Init() => new();

    public BaseApiServiceBuilder WithHttpClient(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        return this;
    }

    public BaseApiServiceBuilder WithUrl(string url)
    {
        _baseUrl = url;
        return this;
    }

    public BaseApiServiceBuilder WithTimeout(TimeSpan timeout)
    {
        _timeout = timeout;
        return this;
    }

    public BaseApiServiceBuilder WithHeader(string name, string value)
    {
        _headers[name] = value;
        return this;
    }

    public BaseApiServiceBuilder WithJsonOptions(JsonSerializerOptions options)
    {
        _jsonOptions = options ?? throw new ArgumentNullException(nameof(options));
        return this;
    }

    public BaseApiService Build()
    {
        var client = _httpClient ?? new HttpClient();
        if (!string.IsNullOrWhiteSpace(_baseUrl))
        {
            client.BaseAddress = new Uri(_baseUrl);
        }
        if (_timeout is { } timeout)
        {
            client.Timeout = timeout;
        }
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        foreach (var (name, value) in _headers)
        {
            client.DefaultRequestHeaders.TryAddWithoutValidation(name, value);
        }

        return new BaseApiService(client, _jsonOptions);
    }
}
