using System.Text.Json.Serialization;

namespace YMH219_Chatbot.Models;

/// <summary>
/// Ollama GET /api/tags uç noktasından dönen yüklü model listesini temsil eder.
/// </summary>
public class OllamaModellerYaniti
{
    /// <summary>
    /// Yerel Ollama kurulumunda bulunan modellerin listesi.
    /// </summary>
    [JsonPropertyName("models")]
    public List<OllamaModelBilgisi>? Modeller { get; set; }
}

/// <summary>
/// Ollama'da yüklü tek bir modelin özet bilgisini temsil eder.
/// </summary>
public class OllamaModelBilgisi
{
    /// <summary>
    /// Modelin adı (ör. "llama3.2:latest").
    /// </summary>
    [JsonPropertyName("name")]
    public string Ad { get; set; } = string.Empty;
}
