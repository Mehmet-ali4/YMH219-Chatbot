namespace YMH219_Chatbot.Services;

/// <summary>
/// ChatServisi işlemlerinde oluşan ağ, zaman aşımı, JSON veya dosya hatalarını
/// kullanıcıya gösterilebilecek anlaşılır Türkçe mesajlarla üst katmana iletir.
/// </summary>
public class ChatServisiException : Exception
{
    /// <summary>
    /// Belirtilen hata mesajıyla yeni bir ChatServisiException oluşturur.
    /// </summary>
    /// <param name="mesaj">Kullanıcıya gösterilecek açıklayıcı hata mesajı.</param>
    public ChatServisiException(string mesaj)
        : base(mesaj)
    {
    }

    /// <summary>
    /// Belirtilen hata mesajı ve iç istisna ile yeni bir ChatServisiException oluşturur.
    /// </summary>
    /// <param name="mesaj">Kullanıcıya gösterilecek açıklayıcı hata mesajı.</param>
    /// <param name="icIstisna">Hatanın teknik kaynağı olan iç istisna.</param>
    public ChatServisiException(string mesaj, Exception icIstisna)
        : base(mesaj, icIstisna)
    {
    }
}
