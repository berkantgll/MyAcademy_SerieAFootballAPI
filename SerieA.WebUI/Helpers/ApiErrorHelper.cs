using System.Text.Json;

namespace SerieA.WebUI.Helpers
{
    public static class ApiErrorHelper
    {
        public static async Task<string> GetErrorMessageAsync(
            HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
            {
                return $"İşlem başarısız. Hata kodu: {(int)response.StatusCode}";
            }

            try
            {
                using var document = JsonDocument.Parse(content);

                var root = document.RootElement;

                if (root.ValueKind == JsonValueKind.String)
                {
                    return root.GetString() ?? "İşlem başarısız.";
                }

                if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty("errors", out var errors) &&
                        errors.ValueKind == JsonValueKind.Object)
                    {
                        var messages = new List<string>();

                        foreach (var error in errors.EnumerateObject())
                        {
                            if (error.Value.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var message in error.Value.EnumerateArray())
                                {
                                    messages.Add(message.ToString());
                                }
                            }
                        }

                        if (messages.Any())
                        {
                            return string.Join(" ", messages);
                        }
                    }

                    if (root.TryGetProperty("detail", out var detail) &&
                        detail.ValueKind == JsonValueKind.String)
                    {
                        return detail.GetString() ?? "İşlem başarısız.";
                    }

                    if (root.TryGetProperty("title", out var title) &&
                        title.ValueKind == JsonValueKind.String)
                    {
                        return title.GetString() ?? "İşlem başarısız.";
                    }
                }
            }
            catch (JsonException)
            {
                return content;
            }

            return $"İşlem başarısız. Hata kodu: {(int)response.StatusCode}";
        }
    }
}