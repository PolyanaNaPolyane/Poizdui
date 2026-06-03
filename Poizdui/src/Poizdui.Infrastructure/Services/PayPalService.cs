using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Poizdui.Infrastructure.Interfaces;
using Poizdui.Infrastructure.Settings;

namespace Poizdui.Infrastructure.Services;

public class PayPalService : IPayPalService
{
    private readonly HttpClient _http;
    private readonly string _clientId;
    private readonly string _clientSecret;

    public PayPalService(IHttpClientFactory httpClientFactory, IOptions<PayPalOptions> options)
    {
        var opt = options.Value;
        ArgumentException.ThrowIfNullOrEmpty(opt.ClientId, "PayPal:ClientId");
        ArgumentException.ThrowIfNullOrEmpty(opt.ClientSecret, "PayPal:ClientSecret");
        ArgumentException.ThrowIfNullOrEmpty(opt.BaseUrl, "PayPal:BaseUrl");

        _clientId = opt.ClientId;
        _clientSecret = opt.ClientSecret;
        _http = httpClientFactory.CreateClient("PayPal");
        _http.BaseAddress = new Uri(opt.BaseUrl);
    }

    private async Task<string> GetAccessTokenAsync()
    {
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"));
        var request = new HttpRequestMessage(HttpMethod.Post, "/v1/oauth2/token");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        request.Content = new FormUrlEncodedContent([new("grant_type", "client_credentials")]);

        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(json);
        return doc.RootElement.GetProperty("access_token").GetString()!;
    }

    public async Task<string> CreateOrderAsync(decimal amount, string currency = "USD")
    {
        var token = await GetAccessTokenAsync();

        var body = new
        {
            intent = "CAPTURE",
            purchase_units = new[]
            {
                new
                {
                    amount = new
                    {
                        currency_code = currency,
                        value = amount.ToString("F2", CultureInfo.InvariantCulture)
                    }
                }
            }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "/v2/checkout/orders");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(json);
        var orderId = doc.RootElement.GetProperty("id").GetString()!;

        return orderId;
    }

    public async Task CaptureOrderAsync(string orderId)
    {
        var token = await GetAccessTokenAsync();

        var request = new HttpRequestMessage(HttpMethod.Post, $"/v2/checkout/orders/{orderId}/capture");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();
    }
}