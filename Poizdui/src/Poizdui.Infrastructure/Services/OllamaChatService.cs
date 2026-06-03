using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Poizdui.Domain;
using Poizdui.Infrastructure.Interfaces;
using Poizdui.Infrastructure.Settings;

namespace Poizdui.Infrastructure.Services;

public sealed class OllamaChatService : IChatService
{
    private const string SystemPrompt =
        "Ти AI-помічник застосунку Poizdui — системи бронювання залізничних квитків в Україні. " +
        "Ти допомагаєш пасажирам шукати маршрути, вибирати поїзди та відповідаєш на питання про бронювання квитків. " +
        "Відповідай коротко і по суті. Спілкуйся виключно українською мовою.";

    private readonly HttpClient _http;
    private readonly string _model;

    public OllamaChatService(IHttpClientFactory httpClientFactory, IOptions<OllamaOptions> options)
    {
        var opt = options.Value;
        _http = httpClientFactory.CreateClient("Ollama");
        _http.BaseAddress = new Uri(opt.BaseUrl);
        _model = opt.Model;
    }

    public async Task<ServiceResult<string>> ChatAsync(string message, IEnumerable<ChatMessage> history,
        CancellationToken cancellationToken = default)
    {
        var messages = new List<object> { new { role = "system", content = SystemPrompt } };

        foreach (var h in history)
            messages.Add(new { role = h.Role, content = h.Content });

        messages.Add(new { role = "user", content = message });

        var body = new { model = _model, messages, stream = false };

        try
        {
            using var response = await _http.PostAsJsonAsync("/api/chat", body, cancellationToken);
            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            var reply = doc.RootElement
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;

            return ServiceResult<string>.Success(reply);
        }
        catch (Exception ex)
        {
            return ServiceResult<string>.BadRequest($"AI assistant недоступний: {ex.Message}");
        }
    }
}