using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219_Chatbot.Models;

namespace YMH219_Chatbot.Services;

/// <summary>
/// Yerel Ollama sunucusu ile HTTP/JSON iletişimini ve sohbet geçmişini kapsülleyen servis sınıfı.
/// Arayüz (Form) katmanı HTTP veya JSON ayrıntılarını bilmeden yalnızca bu sınıfı kullanır.
/// </summary>
public class ChatServisi : IDisposable
{
    /// <summary>
    /// Yerel Ollama sunucusunun varsayılan adresi.
    /// </summary>
    public const string VarsayilanAdres = "http://localhost:11434";

    /// <summary>
    /// Ollama'dan model listesi alınamadığında kullanılacak varsayılan model adı.
    /// </summary>
    public const string VarsayilanModel = "llama3.2";

    /// <summary>
    /// Bota rolünü tanımlayan varsayılan sistem talimatı.
    /// </summary>
    public const string VarsayilanSistemTalimati =
        "Sen bir ders asistanısın, kısa ve net Türkçe cevap ver.";

    private readonly HttpClient _httpClient;
    private readonly List<Mesaj> _gecmis = new();
    private readonly JsonSerializerOptions _jsonAyarlari;
    private bool _disposed;

    /// <summary>
    /// İsteklerde kullanılacak aktif Ollama model adı.
    /// </summary>
    public string ModelAdi { get; set; }

    /// <summary>
    /// Konuşma başında modele gönderilen sistem talimatı.
    /// </summary>
    public string SistemTalimati { get; }

    /// <summary>
    /// Konuşma geçmişini dışarıya salt-okunur (kapsüllenmiş) olarak sunar.
    /// </summary>
    public IReadOnlyList<Mesaj> Gecmis => _gecmis.AsReadOnly();

    /// <summary>
    /// Yeni bir ChatServisi örneği oluşturur ve tek bir HttpClient nesnesi yapılandırır.
    /// </summary>
    /// <param name="modelAdi">Kullanılacak Ollama model adı.</param>
    /// <param name="tabanAdres">Ollama sunucusunun temel URL adresi.</param>
    /// <param name="sistemTalimati">Bota verilecek sistem rolü talimatı.</param>
    /// <param name="zamanAsimi">HTTP istekleri için zaman aşımı süresi (varsayılan 120 saniye).</param>
    /// <param name="httpHandler">İsteğe bağlı özel HTTP işleyicisi (test amaçlı kullanılabilir).</param>
    public ChatServisi(
        string modelAdi = VarsayilanModel,
        string tabanAdres = VarsayilanAdres,
        string sistemTalimati = VarsayilanSistemTalimati,
        TimeSpan? zamanAsimi = null,
        HttpMessageHandler? httpHandler = null)
    {
        ModelAdi = string.IsNullOrWhiteSpace(modelAdi) ? VarsayilanModel : modelAdi.Trim();
        SistemTalimati = string.IsNullOrWhiteSpace(sistemTalimati)
            ? VarsayilanSistemTalimati
            : sistemTalimati.Trim();

        _httpClient = httpHandler is null
            ? new HttpClient()
            : new HttpClient(httpHandler);

        _httpClient.BaseAddress = new Uri(tabanAdres);
        _httpClient.Timeout = zamanAsimi ?? TimeSpan.FromSeconds(120);

        _jsonAyarlari = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        SistemTalimatiniEkle();
    }

    /// <summary>
    /// Kullanıcı mesajını geçmişe ekler, tüm geçmişle birlikte Ollama'ya POST isteği gönderir,
    /// yanıtı çözümler ve asistan cevabını döndürür. Hata durumunda eklenen kullanıcı mesajı geri alınır.
    /// </summary>
    /// <param name="kullaniciMesaji">Kullanıcının yazdığı mesaj metni.</param>
    /// <returns>Asistanın ürettiği yanıt metni.</returns>
    /// <exception cref="ChatServisiException">Ağ, zaman aşımı, HTTP durum kodu veya JSON hatası oluştuğunda fırlatılır.</exception>
    public async Task<string> MesajGonderAsync(string kullaniciMesaji)
    {
        if (string.IsNullOrWhiteSpace(kullaniciMesaji))
        {
            throw new ChatServisiException("Lütfen boş olmayan bir mesaj yazın.");
        }

        if (string.IsNullOrWhiteSpace(ModelAdi))
        {
            throw new ChatServisiException("Lütfen geçerli bir model adı seçin.");
        }

        // Kullanıcı mesajını geçmişe ekle (hata olursa geri alınacak).
        var yeniKullaniciMesaji = new Mesaj("user", kullaniciMesaji.Trim());
        _gecmis.Add(yeniKullaniciMesaji);

        try
        {
            var istekNesnesi = new ChatIstegi
            {
                Model = ModelAdi,
                Mesajlar = _gecmis,
                Stream = false
            };

            string istekJson = JsonSerializer.Serialize(istekNesnesi, _jsonAyarlari);
            using var icerik = new StringContent(istekJson, Encoding.UTF8, "application/json");
            using HttpResponseMessage yanit = await _httpClient.PostAsync("/api/chat", icerik);

            string yanitJson = await yanit.Content.ReadAsStringAsync();

            if (!yanit.IsSuccessStatusCode)
            {
                if (yanit.StatusCode == HttpStatusCode.NotFound)
                {
                    throw new ChatServisiException(
                        $"Seçili model ('{ModelAdi}') Ollama'da bulunamadı. " +
                        $"Terminalde 'ollama pull {ModelAdi}' komutunu çalıştırın.");
                }

                string sunucuHatasi = HataDetayiCikar(yanitJson);
                string detay = string.IsNullOrWhiteSpace(sunucuHatasi)
                    ? string.Empty
                    : $" Detay: {sunucuHatasi}";

                throw new ChatServisiException(
                    $"Ollama sunucusu hata döndürdü (HTTP {(int)yanit.StatusCode} - {yanit.ReasonPhrase}).{detay}");
            }

            ChatYaniti? chatYaniti = JsonSerializer.Deserialize<ChatYaniti>(yanitJson, _jsonAyarlari);

            if (chatYaniti?.Mesaj == null || string.IsNullOrWhiteSpace(chatYaniti.Mesaj.Icerik))
            {
                throw new ChatServisiException(
                    "Ollama'dan boş veya beklenmeyen biçimde bir yanıt alındı.");
            }

            string asistanCevabi = chatYaniti.Mesaj.Icerik.Trim();
            _gecmis.Add(new Mesaj("assistant", asistanCevabi));

            return asistanCevabi;
        }
        catch (ChatServisiException)
        {
            SonKullaniciMesajiniGeriAl(yeniKullaniciMesaji);
            throw;
        }
        catch (HttpRequestException ex)
        {
            SonKullaniciMesajiniGeriAl(yeniKullaniciMesaji);
            throw new ChatServisiException(
                "Ollama'ya ulaşılamadı. Ollama'nın çalıştığından ve modelin yüklü olduğundan emin olun.",
                ex);
        }
        catch (TaskCanceledException ex)
        {
            SonKullaniciMesajiniGeriAl(yeniKullaniciMesaji);
            throw new ChatServisiException(
                "İstek zaman aşımına uğradı. Model yanıt üretirken çok uzun sürdü; lütfen tekrar deneyin.",
                ex);
        }
        catch (JsonException ex)
        {
            SonKullaniciMesajiniGeriAl(yeniKullaniciMesaji);
            throw new ChatServisiException(
                "Ollama'dan gelen yanıt çözümlenemedi (geçersiz JSON formatı).",
                ex);
        }
    }

    /// <summary>
    /// Konuşma geçmişini temizler ve sistem talimatını yeniden başa ekler.
    /// </summary>
    public void GecmisiTemizle()
    {
        _gecmis.Clear();
        SistemTalimatiniEkle();
    }

    /// <summary>
    /// Yerel Ollama sunucusundan yüklü modellerin listesini GET /api/tags ile çeker.
    /// Sunucuya ulaşılamazsa veya liste boşsa varsayılan model adını döndürür.
    /// </summary>
    /// <returns>Kullanılabilir model adlarının listesi.</returns>
    public async Task<List<string>> ModelleriGetirAsync()
    {
        try
        {
            using HttpResponseMessage yanit = await _httpClient.GetAsync("/api/tags");
            if (!yanit.IsSuccessStatusCode)
            {
                return new List<string> { VarsayilanModel };
            }

            string json = await yanit.Content.ReadAsStringAsync();
            OllamaModellerYaniti? sonuc = JsonSerializer.Deserialize<OllamaModellerYaniti>(json, _jsonAyarlari);

            List<string> modeller = sonuc?.Modeller?
                .Where(m => !string.IsNullOrWhiteSpace(m.Ad))
                .Select(m => m.Ad)
                .Distinct()
                .ToList() ?? new List<string>();

            return modeller.Count > 0 ? modeller : new List<string> { VarsayilanModel };
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return new List<string> { VarsayilanModel };
        }
    }

    /// <summary>
    /// Mevcut sohbet geçmişini belirtilen JSON dosyasına kaydeder.
    /// </summary>
    /// <param name="dosyaYolu">Kaydedilecek JSON dosyasının tam yolu.</param>
    /// <exception cref="ChatServisiException">Dosya yazma hatası oluştuğunda fırlatılır.</exception>
    public async Task GecmisiKaydetAsync(string dosyaYolu)
    {
        try
        {
            string json = JsonSerializer.Serialize(_gecmis, _jsonAyarlari);
            await File.WriteAllTextAsync(dosyaYolu, json, Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ChatServisiException(
                "Sohbet geçmişi dosyaya kaydedilemedi. Dosya yolunu ve yazma izinlerini kontrol edin.",
                ex);
        }
    }

    /// <summary>
    /// Belirtilen JSON dosyasından sohbet geçmişini yükler ve mevcut geçmişin yerine koyar.
    /// </summary>
    /// <param name="dosyaYolu">Yüklenecek JSON dosyasının tam yolu.</param>
    /// <exception cref="ChatServisiException">Dosya okuma veya geçersiz JSON hatası oluştuğunda fırlatılır.</exception>
    public async Task GecmisiYukleAsync(string dosyaYolu)
    {
        try
        {
            string json = await File.ReadAllTextAsync(dosyaYolu, Encoding.UTF8);
            List<Mesaj>? yuklenenMesajlar = JsonSerializer.Deserialize<List<Mesaj>>(json, _jsonAyarlari);

            if (yuklenenMesajlar == null)
            {
                throw new ChatServisiException("Seçilen dosya geçerli bir sohbet geçmişi içermiyor.");
            }

            _gecmis.Clear();

            bool sistemMesajiVarMi = yuklenenMesajlar.Any(m =>
                string.Equals(m.Rol, "system", StringComparison.OrdinalIgnoreCase));

            if (!sistemMesajiVarMi)
            {
                SistemTalimatiniEkle();
            }

            foreach (Mesaj mesaj in yuklenenMesajlar)
            {
                if (!string.IsNullOrWhiteSpace(mesaj.Rol) && !string.IsNullOrWhiteSpace(mesaj.Icerik))
                {
                    _gecmis.Add(new Mesaj(mesaj.Rol.Trim(), mesaj.Icerik.Trim()));
                }
            }
        }
        catch (ChatServisiException)
        {
            throw;
        }
        catch (JsonException ex)
        {
            throw new ChatServisiException(
                "Seçilen JSON dosyası okunamadı. Dosya formatı bozuk olabilir.",
                ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ChatServisiException(
                "Sohbet geçmişi dosyası okunamadı. Dosyanın mevcut ve erişilebilir olduğundan emin olun.",
                ex);
        }
    }

    /// <summary>
    /// HttpClient kaynağını serbest bırakır.
    /// </summary>
    public void Dispose()
    {
        if (!_disposed)
        {
            _httpClient.Dispose();
            _disposed = true;
        }
    }

    private void SistemTalimatiniEkle()
    {
        _gecmis.Add(new Mesaj("system", SistemTalimati));
    }

    private void SonKullaniciMesajiniGeriAl(Mesaj eklenenMesaj)
    {
        if (_gecmis.Count > 0 && ReferenceEquals(_gecmis[^1], eklenenMesaj))
        {
            _gecmis.RemoveAt(_gecmis.Count - 1);
        }
    }

    private string HataDetayiCikar(string yanitJson)
    {
        if (string.IsNullOrWhiteSpace(yanitJson))
        {
            return string.Empty;
        }

        try
        {
            ChatYaniti? hataYaniti = JsonSerializer.Deserialize<ChatYaniti>(yanitJson, _jsonAyarlari);
            return hataYaniti?.Hata ?? string.Empty;
        }
        catch (JsonException)
        {
            return string.Empty;
        }
    }
}
