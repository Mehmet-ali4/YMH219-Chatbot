using System.Text.Json.Serialization;

namespace YMH219_Chatbot.Models;

/// <summary>
/// Ollama POST /api/chat uç noktasından dönen JSON yanıtını temsil eder.
/// </summary>
public class ChatYaniti
{
    /// <summary>
    /// Yanıtı üreten modelin adı.
    /// </summary>
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    /// <summary>
    /// Asistanın ürettiği yanıt mesajı.
    /// </summary>
    [JsonPropertyName("message")]
    public Mesaj? Mesaj { get; set; }

    /// <summary>
    /// Yanıt üretiminin tamamlanıp tamamlanmadığını belirtir.
    /// </summary>
    [JsonPropertyName("done")]
    public bool TamamlandiMi { get; set; }

    /// <summary>
    /// Sunucu tarafından döndürülen olası hata mesajı.
    /// </summary>
    [JsonPropertyName("error")]
    public string? Hata { get; set; }
}
