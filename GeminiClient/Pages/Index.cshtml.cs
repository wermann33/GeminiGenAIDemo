using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace GeminiGenAiDemo.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public IndexModel(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        [BindProperty]
        public string Prompt { get; set; } = "Summarize the advantages and disadvantages of GenAI.";

        public string? ResultJson { get; set; }
        public string? ResultJsonPretty { get; set; }
        public string? Error { get; set; }

        public string BackendBaseUrl => _config["GeminiApi:BaseUrl"] ?? "http://geminiserver:8090";

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync(string? demo)
        {
            if (!string.IsNullOrWhiteSpace(demo))
                Prompt = "Summarize the advantages and disadvantages of GenAI.";

            try
            {
                var client = _httpClientFactory.CreateClient("GeminiApi");
                var payload = new { text = Prompt };
                var json = JsonSerializer.Serialize(payload);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");

                var resp = await client.PostAsync("/api/gemini/summarize", content);
                var body = await resp.Content.ReadAsStringAsync();

                if (!resp.IsSuccessStatusCode)
                {
                    Error = $"HTTP {(int)resp.StatusCode} {resp.ReasonPhrase}\n{body}";
                } else
                {
                    ResultJson = body;
                    ResultJsonPretty = MakeHumanReadable(body);
                }
            }
            catch (Exception ex)
            {
                Error = ex.ToString();
            }

            return Page();
        }

        private static string MakeHumanReadable(string body)
        {
            try
            {
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;

                if (root.ValueKind == JsonValueKind.String)
                {
                    var inner = root.GetString() ?? "";
                    return MakeHumanReadable(inner);
                }

                if (TryExtractText(root, out var text))
                {
                    return CleanText(text);
                }

                return JsonSerializer.Serialize(root, new JsonSerializerOptions { WriteIndented = true });
            }
            catch
            {
                return body;
            }
        }

        private static bool TryExtractText(JsonElement root, out string text)
        {
            text = string.Empty;

            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in root.EnumerateObject())
                {
                    if (prop.NameEquals("text"))
                    {
                        text = prop.Value.GetString() ?? "";
                        return true;
                    }

                    if (TryExtractText(prop.Value, out text))
                        return true;
                }
            } else if (root.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in root.EnumerateArray())
                {
                    if (TryExtractText(item, out text))
                        return true;
                }
            }

            return false;
        }

        private static string CleanText(string text)
        {
            text = Regex.Unescape(text);
            text = Regex.Replace(text, @"(\r?\n){3,}", "\n\n");
            text = text.Trim('\"');

            return text.Trim();
        }
    }
}
