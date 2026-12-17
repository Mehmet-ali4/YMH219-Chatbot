using System.Text.Json.Serialization;

namespace YMH219_Chatbot.Models;

/// <summary>
/// Sohbet geçmişindeki tek bir mesajı temsil eder.
/// Ollama API'sinin beklediği "role" ve "content" alanlarına serileştirilir.
/// </summary>
public class Mesaj
{
    /// <summary>
    /// Mesajın göndericisini belirtir ("system", "user" veya "assistant").
    /// </summary>
    [JsonPropertyName("role")]
    public string Rol { get; set; } = string.Empty;

    /// <summary>
    /// Mesajın metin içeriği.
    /// </summary>
    [JsonPropertyName("content")]
    public string Icerik { get; set; } = string.Empty;

    /// <summary>
    /// JSON çözümleme (deserialization) için parametresiz yapıcı metot.
    /// </summary>
    public Mesaj()
    {
    }

    /// <summary>
    /// Belirtilen rol ve içerikle yeni bir mesaj oluşturur.
    /// </summary>
    /// <param name="rol">Mesaj rolü ("system", "user" veya "assistant").</param>
    /// <param name="icerik">Mesaj metni.</param>
    public Mesaj(string rol, string icerik)
    {
        Rol = rol;
        Icerik = icerik;
    }
}
