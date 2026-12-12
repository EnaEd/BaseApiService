# BaseApiService

A simple service for making HTTP API requests.

## Installation

Install the package from NuGet:

```shell
dotnet add package BaseApiService --version 1.10.3
```

> Builder-based configuration is available starting with version **1.10.3**.

## Configure the service

Create the service with `CreateBuilder()` and call `Build()` after applying any desired options:

```csharp
using System;
using BaseApiService;

var apiService = BaseApiService.CreateBuilder()
    .WithUrl("https://api.example.com")
    .WithTimeout(TimeSpan.FromSeconds(30))
    .WithHeader("Authorization", "Bearer your-token")
    .Build();
```

All builder options are optional. `WithUrl` sets the base URL, `WithTimeout` sets the HTTP timeout, and `WithHeader` adds a default request header. You can also provide an existing `HttpClient` with `WithHttpClient()` or custom `JsonSerializerOptions` with `WithJsonOptions()`. If no base URL is set, pass an absolute URL to each request method.

## Make requests

Use the generic methods to deserialize JSON responses:

```csharp
MyResponse getResult = await apiService.GetAsync<MyResponse>("users/1");
MyResponse postResult = await apiService.PostAsync<MyResponse>("users", requestModel);
```

Use the `Execute` methods when you need the full `HttpResponseMessage`:

```csharp
using System.Net.Http;

HttpResponseMessage getResponse = await apiService.ExecuteGetAsync("users/1");
HttpResponseMessage postResponse = await apiService.ExecutePostAsync("users", requestModel);
```

## Using versions before 1.10.3

Versions earlier than **1.10.3** do not include the builder. For example, install version `1.10.0` with:

```shell
dotnet add package BaseApiService --version 1.10.0
```

Create the service with a constructor. The base URL and custom `HttpClient` are optional; without a base URL, pass an absolute URL to each request:

```csharp
using System.Net.Http;

var apiService = new BaseApiService.BaseApiService("https://api.example.com");
// Or: var apiService = new BaseApiService.BaseApiService();
// Or: var apiService = new BaseApiService.BaseApiService(httpClient);

MyResponse getResult = await apiService.GetAsync<MyResponse>("users/1");
HttpResponseMessage getResponse = await apiService.ExecuteGetAsync("users/1");

MyResponse postResult = await apiService.PostAsync<MyResponse>("users", requestModel);
HttpResponseMessage postResponse = await apiService.ExecutePostAsync("users", requestModel);
```
