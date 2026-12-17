using YMH219_Chatbot.Forms;

namespace YMH219_Chatbot;

/// <summary>
/// Uygulamanın başlangıç noktasını içerir.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Uygulamanın ana giriş noktası.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new AnaForm());
    }
}
