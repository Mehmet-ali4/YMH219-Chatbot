using YMH219_Chatbot.Models;
using YMH219_Chatbot.Services;

namespace YMH219_Chatbot.Forms;

/// <summary>
/// Uygulamanın ana sohbet penceresi.
/// HTTP veya JSON kodu içermez; tüm sohbet ve dosya işlemleri için ChatServisi'ni çağırır.
/// </summary>
public partial class AnaForm : Form
{
    private readonly ChatServisi _chatServisi;

    /// <summary>
    /// AnaForm örneğini başlatır ve ChatServisi nesnesini oluşturur.
    /// </summary>
    public AnaForm()
    {
        InitializeComponent();
        _chatServisi = new ChatServisi();
    }

    /// <summary>
    /// Form yüklendiğinde Ollama'daki modelleri getirir ve karşılama bilgisini gösterir.
    /// </summary>
    private async void AnaForm_Load(object? sender, EventArgs e)
    {
        await ModelleriYukleAsync();
        BilgiMesajiEkle(
            $"Merhaba! Ders asistanı hazır (Model: {_chatServisi.ModelAdi}). " +
            "Sohbete başlamak için aşağıya mesajınızı yazabilirsiniz.");
        txtMesaj.Focus();
    }

    /// <summary>
    /// Form kapatıldığında ChatServisi kaynaklarını serbest bırakır.
    /// </summary>
    private void AnaForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        _chatServisi.Dispose();
    }

    /// <summary>
    /// Gönder butonuna tıklandığında kullanıcı mesajını asenkron olarak bota iletir.
    /// </summary>
    private async void btnGonder_Click(object? sender, EventArgs e)
    {
        await MesajGonderAsync();
    }

    /// <summary>
    /// Mesaj kutusunda Enter tuşuna basıldığında mesaj gönderir (Shift+Enter yeni satır ekler).
    /// </summary>
    private async void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            await MesajGonderAsync();
        }
    }

    /// <summary>
    /// Model listesini Ollama'dan yeniden çeker.
    /// </summary>
    private async void btnModelleriYenile_Click(object? sender, EventArgs e)
    {
        await ModelleriYukleAsync();
    }

    /// <summary>
    /// Seçilen model değiştiğinde ChatServisi üzerindeki aktif modeli günceller.
    /// </summary>
    private void cmbModeller_SelectedIndexChanged(object? sender, EventArgs e)
    {
        AktifModeliGuncelle();
    }

    /// <summary>
    /// Kullanıcı model adını elle yazdığında ChatServisi üzerindeki aktif modeli günceller.
    /// </summary>
    private void cmbModeller_TextChanged(object? sender, EventArgs e)
    {
        AktifModeliGuncelle();
    }

    /// <summary>
    /// Hem ekrandaki sohbet alanını hem de ChatServisi içindeki konuşma geçmişini sıfırlar.
    /// </summary>
    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        _chatServisi.GecmisiTemizle();
        rtbSohbet.Clear();
        BilgiMesajiEkle("Sohbet geçmişi temizlendi. Yeni bir konuşma başlatabilirsiniz.");
        lblDurum.Text = "Sohbet geçmişi temizlendi.";
        txtMesaj.Focus();
    }

    /// <summary>
    /// Mevcut sohbet geçmişini JSON dosyası olarak diske kaydeder.
    /// </summary>
    private async void btnKaydet_Click(object? sender, EventArgs e)
    {
        using var kaydetDiyalog = new SaveFileDialog
        {
            Title = "Sohbet Geçmişini Kaydet",
            Filter = "JSON Dosyası (*.json)|*.json",
            DefaultExt = "json",
            FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.json"
        };

        if (kaydetDiyalog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            ArayuzDurumunuAyarla(true, "Sohbet geçmişi kaydediliyor...");
            await _chatServisi.GecmisiKaydetAsync(kaydetDiyalog.FileName);
            lblDurum.Text = $"Sohbet kaydedildi: {Path.GetFileName(kaydetDiyalog.FileName)}";
        }
        catch (ChatServisiException ex)
        {
            HataMesajiGoster(ex.Message);
        }
        finally
        {
            ArayuzDurumunuAyarla(false);
        }
    }

    /// <summary>
    /// Daha önce kaydedilmiş bir JSON sohbet geçmişini dosyadan yükler ve ekrana yansıtır.
    /// </summary>
    private async void btnYukle_Click(object? sender, EventArgs e)
    {
        using var acDiyalog = new OpenFileDialog
        {
            Title = "Sohbet Geçmişi Yükle",
            Filter = "JSON Dosyası (*.json)|*.json"
        };

        if (acDiyalog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            ArayuzDurumunuAyarla(true, "Sohbet geçmişi yükleniyor...");
            await _chatServisi.GecmisiYukleAsync(acDiyalog.FileName);
            GecmisiEkranaYansit();
            lblDurum.Text = $"Sohbet yüklendi: {Path.GetFileName(acDiyalog.FileName)}";
        }
        catch (ChatServisiException ex)
        {
            HataMesajiGoster(ex.Message);
        }
        finally
        {
            ArayuzDurumunuAyarla(false);
        }
    }

    /// <summary>
    /// Kullanıcının mesajını servise gönderir, arayüzü kilitler ve yanıtı ekrana yazar.
    /// </summary>
    private async Task MesajGonderAsync()
    {
        string kullaniciMesaji = txtMesaj.Text.Trim();
        if (string.IsNullOrEmpty(kullaniciMesaji))
        {
            return;
        }

        AktifModeliGuncelle();
        txtMesaj.Clear();
        SohbeteMesajEkle("Sen:", kullaniciMesaji, Color.RoyalBlue);

        try
        {
            ArayuzDurumunuAyarla(true, "Bot yazıyor...");
            string botYaniti = await _chatServisi.MesajGonderAsync(kullaniciMesaji);
            SohbeteMesajEkle("Bot:", botYaniti, Color.ForestGreen);
            lblDurum.Text = $"Hazır — Model: {_chatServisi.ModelAdi}";
        }
        catch (ChatServisiException ex)
        {
            SohbeteMesajEkle("Hata:", ex.Message, Color.Firebrick);
            lblDurum.Text = "Hata oluştu. Ayrıntı için sohbet penceresine bakın.";
        }
        catch (Exception ex)
        {
            string mesaj = $"Beklenmeyen bir hata oluştu: {ex.Message}";
            SohbeteMesajEkle("Hata:", mesaj, Color.Firebrick);
            lblDurum.Text = "Beklenmeyen bir hata oluştu.";
        }
        finally
        {
            ArayuzDurumunuAyarla(false);
            txtMesaj.Focus();
        }
    }

    /// <summary>
    /// Ollama'da yüklü modelleri servis üzerinden çeker ve ComboBox'ı doldurur.
    /// </summary>
    private async Task ModelleriYukleAsync()
    {
        try
        {
            ArayuzDurumunuAyarla(true, "Ollama modelleri kontrol ediliyor...");
            List<string> modeller = await _chatServisi.ModelleriGetirAsync();

            string oncekiSecim = cmbModeller.Text.Trim();
            cmbModeller.Items.Clear();

            foreach (string model in modeller)
            {
                cmbModeller.Items.Add(model);
            }

            if (!string.IsNullOrEmpty(oncekiSecim) && modeller.Contains(oncekiSecim))
            {
                cmbModeller.SelectedItem = oncekiSecim;
            }
            else if (cmbModeller.Items.Count > 0)
            {
                cmbModeller.SelectedIndex = 0;
            }

            AktifModeliGuncelle();
            lblDurum.Text = $"Hazır — Model: {_chatServisi.ModelAdi}";
        }
        finally
        {
            ArayuzDurumunuAyarla(false);
        }
    }

    /// <summary>
    /// ComboBox'taki mevcut metni ChatServisi.ModelAdi özelliğine aktarır.
    /// </summary>
    private void AktifModeliGuncelle()
    {
        string seciliModel = cmbModeller.Text.Trim();
        if (!string.IsNullOrEmpty(seciliModel))
        {
            _chatServisi.ModelAdi = seciliModel;
        }
    }

    /// <summary>
    /// Asenkron işlem sürerken arayüz kontrollerini devre dışı bırakır, bitince tekrar etkinleştirir.
    /// </summary>
    private void ArayuzDurumunuAyarla(bool mesgul, string? durumMetni = null)
    {
        txtMesaj.Enabled = !mesgul;
        btnGonder.Enabled = !mesgul;
        cmbModeller.Enabled = !mesgul;
        btnModelleriYenile.Enabled = !mesgul;
        btnTemizle.Enabled = !mesgul;
        btnKaydet.Enabled = !mesgul;
        btnYukle.Enabled = !mesgul;
        Cursor = mesgul ? Cursors.WaitCursor : Cursors.Default;

        if (!string.IsNullOrWhiteSpace(durumMetni))
        {
            lblDurum.Text = durumMetni;
        }
    }

    /// <summary>
    /// Sohbet alanına renkli başlık ve mesaj metni ekler.
    /// </summary>
    private void SohbeteMesajEkle(string gonderen, string metin, Color baslikRengi)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionLength = 0;

        rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Bold);
        rtbSohbet.SelectionColor = baslikRengi;
        rtbSohbet.AppendText($"{gonderen} ");

        rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Regular);
        rtbSohbet.SelectionColor = Color.FromArgb(30, 30, 30);
        rtbSohbet.AppendText($"{metin}{Environment.NewLine}{Environment.NewLine}");

        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.ScrollToCaret();
    }

    /// <summary>
    /// Sohbet alanına italik sistem/bilgi notu ekler.
    /// </summary>
    private void BilgiMesajiEkle(string metin)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionLength = 0;

        rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Italic);
        rtbSohbet.SelectionColor = Color.DimGray;
        rtbSohbet.AppendText($"[Bilgi] {metin}{Environment.NewLine}{Environment.NewLine}");

        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.ScrollToCaret();
    }

    /// <summary>
    /// ChatServisi geçmişindeki kullanıcı ve asistan mesajlarını ekrana yeniden çizer.
    /// </summary>
    private void GecmisiEkranaYansit()
    {
        rtbSohbet.Clear();

        foreach (Mesaj mesaj in _chatServisi.Gecmis)
        {
            if (string.Equals(mesaj.Rol, "user", StringComparison.OrdinalIgnoreCase))
            {
                SohbeteMesajEkle("Sen:", mesaj.Icerik, Color.RoyalBlue);
            }
            else if (string.Equals(mesaj.Rol, "assistant", StringComparison.OrdinalIgnoreCase))
            {
                SohbeteMesajEkle("Bot:", mesaj.Icerik, Color.ForestGreen);
            }
        }
    }

    /// <summary>
    /// Dosya vb. işlemlerde kullanıcıya anlaşılır hata penceresi gösterir.
    /// </summary>
    private void HataMesajiGoster(string mesaj)
    {
        lblDurum.Text = mesaj;
        MessageBox.Show(this, mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
