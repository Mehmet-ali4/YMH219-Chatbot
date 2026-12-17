using System.Text.Json.Serialization;

namespace YMH219_Chatbot.Models;

/// <summary>
/// Ollama POST /api/chat uç noktasına gönderilen JSON istek gövdesini temsil eder.
/// </summary>
public class ChatIstegi
{
    /// <summary>
    /// Kullanılacak Ollama model adı (ör. "llama3.2").
    /// </summary>
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Bağlamı korumak için gönderilen tüm konuşma geçmişi.
    /// </summary>
    [JsonPropertyName("messages")]
    public List<Mesaj> Mesajlar { get; set; } = new();

    /// <summary>
    /// Yanıtın tek parça halinde gelmesi için false olarak gönderilir.
    /// </summary>
    [JsonPropertyName("stream")]
    public bool Stream { get; set; } = false;
}
