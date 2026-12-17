# YMH219-Chatbot — Yerel Ollama ile LLM Sohbet Botu

Üniversite **Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında C# ve .NET 8 Windows Forms (WinForms) kullanılarak geliştirilmiş masaüstü sohbet botu uygulamasıdır. Uygulama, yerel makinede çalışan **Ollama** sunucusunun `POST /api/chat` uç noktasına asenkron HTTP istekleri göndererek bağlamı koruyan (çok turlu) bir sohbet deneyimi sunar.

---

## 1. Proje Özeti ve Mimari

Uygulama, arayüz ve iş mantığını birbirinden ayıran sade bir nesne tabanlı mimariye sahiptir:

- **`Models/Mesaj.cs`**: Konuşma geçmişindeki her bir mesajı (`role`: `system`/`user`/`assistant`, `content`) temsil eder.
- **`Models/ChatIstegi.cs` & `Models/ChatYaniti.cs`**: Ollama `POST /api/chat` JSON istek ve yanıt gövdelerini temsil eden DTO sınıflarıdır (`stream: false`).
- **`Models/OllamaModellerYaniti.cs`**: Ollama `GET /api/tags` yanıtını çözümleyen DTO sınıflarıdır.
- **`Services/ChatServisi.cs`**: Tek bir `HttpClient` örneği ile HTTP iletişimini, JSON serileştirmeyi, konuşma geçmişini (`List<Mesaj>`), sistem talimatını, model listelemeyi, JSON kaydet/yükle işlemlerini ve hata yönetimini kapsüller.
- **`Services/ChatServisiException.cs`**: Ağ, zaman aşımı, HTTP durum kodu, JSON ve dosya hatalarını anlaşılır Türkçe mesajlarla üst katmana ileten özel istisna sınıfıdır.
- **`Forms/AnaForm.cs`**: Yalnızca kullanıcı arayüzünü yönetir; içinde hiçbir HTTP veya JSON kodu bulunmaz.

---

## 2. Kullanılan Teknolojiler ve NuGet Paketleri

- **Dil & Platform**: C#, .NET 8 (`net8.0-windows`), Windows Forms (WinForms)
- **IDE**: Visual Studio 2022 (veya .NET 8 SDK)
- **LLM Sağlayıcısı**: **Yerel Ollama** (`http://localhost:11434`) — tamamen ücretsiz, yerel bilgisayarda çalışır ve API anahtarı gerektirmez.
- **Ek NuGet Paketi**: **Yoktur.** Yalnızca .NET 8 ile yerleşik gelen `System.Net.Http.HttpClient` ve `System.Text.Json` kütüphaneleri kullanılmıştır.

> **Güvenlik Notu (API Anahtarları):** Yerel Ollama kullandığı için kodun içinde hiçbir API anahtarı yoktur. Proje ileride OpenAI, Gemini veya benzeri bir bulut LLM API'sine geçirilirse, API anahtarı kesinlikle kaynak koda gömülmemeli; `.gitignore` dosyası ile hariç tutulan yerel bir yapılandırma dosyasından (`appsettings.Secret.json` veya `.env`) ya da ortam değişkenlerinden okunmalıdır.

---

## 3. Kurulum ve Çalıştırma Adımları

### Adım 1: Ollama Kurulumu
1. [ollama.com](https://ollama.com) adresinden işletim sisteminize uygun Ollama kurulum dosyasını indirip kurun.
2. Kurulumun başarılı olduğunu doğrulamak için terminalde (PowerShell / Komut İstemi) çalıştırın:
   ```powershell
   ollama --version
   ```

### Adım 2: Model İndirme ve Sunucuyu Başlatma
1. Kullanmak istediğiniz modeli indirin (ör. `llama3.2`):
   ```powershell
   ollama pull llama3.2
   ```
2. Ollama servisini başlatın (Windows'ta kurulum sonrası arka planda otomatik çalışır; çalışmıyorsa aşağıdaki komutla başlatabilirsiniz):
   ```powershell
   ollama serve
   ```
3. Ollama'nın varsayılan olarak `http://localhost:11434` adresinde yanıt verdiğinden emin olun.

### Adım 3: Projeyi Visual Studio'da Açma ve Çalıştırma
1. Depoyu klonlayın veya indirin:
   ```powershell
   git clone https://github.com/<kullanici-adi>/YMH219-Chatbot.git
   ```
2. `YMH219-Chatbot.sln` çözüm dosyasını Visual Studio 2022 ile açın.
3. **F5** (veya üst menüden **Start**) tuşuna basarak uygulamayı çalıştırın.
   - Alternatif olarak terminalden:
     ```powershell
     dotnet run --project YMH219-Chatbot.csproj
     ```

---

## 4. Uygulamanın Temel Özellikleri

- **Asenkron Sohbet (`async`/`await`)**: Yanıt beklenirken arayüz donmaz; kontroller geçici olarak devre dışı bırakılır ve durum çubuğunda `"Bot yazıyor..."` bilgisi gösterilir.
- **Görsel Mesaj Ayrımı**: `RichTextBox` üzerinde kullanıcı mesajları mavi **"Sen:"**, bot yanıtları yeşil **"Bot:"**, hatalar kırmızı **"Hata:"** başlığıyla renklendirilir. `Enter` tuşu ile mesaj gönderilebilir (`Shift+Enter` yeni satır ekler).
- **Bağlam Yönetimi (Konuşma Geçmişi)**: Önceki tüm mesajlar `List<Mesaj>` içinde tutulur ve her istekte Ollama'ya `"messages"` dizisi olarak gönderilir. Örneğin *"Adım Ali"* dedikten sonra *"Adım ne?"* sorusuna doğru yanıt verir.
- **Sistem Talimatı (Rol Tanımı)**: Geçmişin ilk mesajı `role: "system"` olarak eklenir (*"Sen bir ders asistanısın, kısa ve net Türkçe cevap ver."*).
- **Kapsamlı Hata Yönetimi**: Ollama kapalıysa (`HttpRequestException`), istek zaman aşımına uğrarsa (`TaskCanceledException`), seçili model yüklü değilse (`404 Not Found`), bozuk JSON gelirse (`JsonException`) veya başka bir HTTP hatası dönerse uygulama çökmez; anlaşılır Türkçe uyarı verir ve son kullanıcı mesajını geçmişten geri alarak tutarlılığı korur.
- **Model Seçimi**: Üst çubuktaki açılır liste (`ComboBox`), `GET /api/tags` ile Ollama'daki yüklü modelleri otomatik listeler; erişilemezse varsayılan `llama3.2` modelini kullanır.
- **Geçmişi Temizle**: Tek tıkla hem sohbet ekranını hem de `ChatServisi` geçmişini sıfırlar (sistem talimatını korur).
- **Sohbeti JSON Olarak Kaydet / Yükle**: Konuşma geçmişini diske `.json` dosyası olarak kaydedebilir ve daha sonra yükleyip kaldığınız yerden devam edebilirsiniz.

---

## 5. Ekran Görüntüleri

> Ekran görüntülerini uygulamayı çalıştırdıktan sonra `docs/ekran1.png` ve `docs/ekran2.png` olarak bu klasöre ekleyin.

### Ana Sohbet Ekranı ve Bağlam Koruma
![Ana Sohbet Ekranı ve Bağlam Koruma](docs/ekran1.png)

### Model Seçimi, Hata Yönetimi ve Kaydet/Yükle
![Model Seçimi ve Hata Yönetimi](docs/ekran2.png)

---

## 6. Bilinen Sınırlamalar ve Geliştirme Notları

- **Akış (Streaming) Kapalıdır**: Kodun sade ve anlaşılır kalması için isteklerde `"stream": false` kullanılmıştır; bot yanıtı tamamen üretildikten sonra ekrana tek parça olarak yansıtılır.
- **Donanım Bağımlılığı**: Yanıt hızı, yerel bilgisayardaki RAM/GPU kapasitesine ve seçilen Ollama modelinin boyutuna bağlıdır. Büyük modellerde ilk yanıtın gelmesi 10–30 saniye sürebilir (zaman aşımı 120 saniye olarak ayarlanmıştır).
- **Bağlam Penceresi**: Çok uzun konuşmalarda tüm geçmiş her istekte gönderildiği için modelin bağlam penceresi (context window) sınırına yaklaşılabilir; yeni konular için **"Geçmişi Temizle"** butonunun kullanılması önerilir.

---

## 7. Öğrenci Bilgileri

- **Ad Soyad — Öğrenci No**: Mehmet Ali KIRAÇÇAKALI — 250541069
- **Ders**: YMH 219 — Nesne Tabanlı Programlama
