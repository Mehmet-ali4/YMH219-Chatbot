#nullable enable
namespace YMH219_Chatbot.Forms;

partial class AnaForm
{
    /// <summary>
    /// Gerekli tasarımcı değişkeni.
    /// </summary>
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpUst = null!;
    private Label lblModel = null!;
    private ComboBox cmbModeller = null!;
    private Button btnModelleriYenile = null!;
    private Button btnTemizle = null!;
    private Button btnKaydet = null!;
    private Button btnYukle = null!;
    private RichTextBox rtbSohbet = null!;
    private TableLayoutPanel tlpAlt = null!;
    private TextBox txtMesaj = null!;
    private Button btnGonder = null!;
    private Label lblDurum = null!;

    /// <summary>
    /// Kullanılan kaynakları temizler.
    /// </summary>
    /// <param name="disposing">Yönetilen kaynakların temizlenip temizlenmeyeceği.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tlpUst = new TableLayoutPanel();
        lblModel = new Label();
        cmbModeller = new ComboBox();
        btnModelleriYenile = new Button();
        btnTemizle = new Button();
        btnKaydet = new Button();
        btnYukle = new Button();
        rtbSohbet = new RichTextBox();
        tlpAlt = new TableLayoutPanel();
        txtMesaj = new TextBox();
        btnGonder = new Button();
        lblDurum = new Label();

        tlpUst.SuspendLayout();
        tlpAlt.SuspendLayout();
        SuspendLayout();

        // tlpUst (Üst araç çubuğu — DPI ve yeniden boyutlandırmaya tam uyumlu)
        tlpUst.BackColor = Color.FromArgb(245, 247, 250);
        tlpUst.Dock = DockStyle.Top;
        tlpUst.Height = 52;
        tlpUst.Padding = new Padding(10, 8, 10, 8);
        tlpUst.RowCount = 1;
        tlpUst.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpUst.ColumnCount = 7;
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // lblModel
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F)); // cmbModeller
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // btnModelleriYenile
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));  // esnek boşluk
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // btnTemizle
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // btnKaydet
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));       // btnYukle

        // lblModel
        lblModel.Anchor = AnchorStyles.Left;
        lblModel.AutoSize = true;
        lblModel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblModel.Margin = new Padding(0, 0, 6, 0);
        lblModel.Name = "lblModel";
        lblModel.Text = "Model:";

        // cmbModeller
        cmbModeller.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbModeller.DropDownStyle = ComboBoxStyle.DropDown;
        cmbModeller.Font = new Font("Segoe UI", 9.5F);
        cmbModeller.Margin = new Padding(0, 0, 6, 0);
        cmbModeller.Name = "cmbModeller";
        cmbModeller.SelectedIndexChanged += cmbModeller_SelectedIndexChanged;
        cmbModeller.TextChanged += cmbModeller_TextChanged;

        // btnModelleriYenile
        btnModelleriYenile.Anchor = AnchorStyles.Left;
        btnModelleriYenile.AutoSize = true;
        btnModelleriYenile.Font = new Font("Segoe UI", 9F);
        btnModelleriYenile.Margin = new Padding(0, 0, 6, 0);
        btnModelleriYenile.MinimumSize = new Size(68, 30);
        btnModelleriYenile.Name = "btnModelleriYenile";
        btnModelleriYenile.Text = "Yenile";
        btnModelleriYenile.UseVisualStyleBackColor = true;
        btnModelleriYenile.Click += btnModelleriYenile_Click;

        // btnTemizle
        btnTemizle.Anchor = AnchorStyles.Right;
        btnTemizle.AutoSize = true;
        btnTemizle.Font = new Font("Segoe UI", 9F);
        btnTemizle.Margin = new Padding(6, 0, 6, 0);
        btnTemizle.MinimumSize = new Size(116, 30);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Text = "Geçmişi Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;

        // btnKaydet
        btnKaydet.Anchor = AnchorStyles.Right;
        btnKaydet.AutoSize = true;
        btnKaydet.Font = new Font("Segoe UI", 9F);
        btnKaydet.Margin = new Padding(0, 0, 6, 0);
        btnKaydet.MinimumSize = new Size(100, 30);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Text = "Kaydet (JSON)";
        btnKaydet.UseVisualStyleBackColor = true;
        btnKaydet.Click += btnKaydet_Click;

        // btnYukle
        btnYukle.Anchor = AnchorStyles.Right;
        btnYukle.AutoSize = true;
        btnYukle.Font = new Font("Segoe UI", 9F);
        btnYukle.Margin = new Padding(0);
        btnYukle.MinimumSize = new Size(96, 30);
        btnYukle.Name = "btnYukle";
        btnYukle.Text = "Yükle (JSON)";
        btnYukle.UseVisualStyleBackColor = true;
        btnYukle.Click += btnYukle_Click;

        tlpUst.Controls.Add(lblModel, 0, 0);
        tlpUst.Controls.Add(cmbModeller, 1, 0);
        tlpUst.Controls.Add(btnModelleriYenile, 2, 0);
        tlpUst.Controls.Add(btnTemizle, 4, 0);
        tlpUst.Controls.Add(btnKaydet, 5, 0);
        tlpUst.Controls.Add(btnYukle, 6, 0);

        // rtbSohbet
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.BorderStyle = BorderStyle.FixedSingle;
        rtbSohbet.Dock = DockStyle.Fill;
        rtbSohbet.Font = new Font("Segoe UI", 10F);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.ScrollBars = RichTextBoxScrollBars.Vertical;

        // tlpAlt (Alt mesaj giriş ve durum çubuğu)
        tlpAlt.BackColor = Color.FromArgb(245, 247, 250);
        tlpAlt.Dock = DockStyle.Bottom;
        tlpAlt.Height = 96;
        tlpAlt.Padding = new Padding(10, 8, 10, 6);
        tlpAlt.ColumnCount = 2;
        tlpAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        tlpAlt.RowCount = 2;
        tlpAlt.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpAlt.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));

        // txtMesaj
        txtMesaj.Dock = DockStyle.Fill;
        txtMesaj.Font = new Font("Segoe UI", 10F);
        txtMesaj.Margin = new Padding(0, 0, 8, 4);
        txtMesaj.Multiline = true;
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı yazın ve Enter'a basın (Yeni satır: Shift+Enter)...";
        txtMesaj.ScrollBars = ScrollBars.Vertical;
        txtMesaj.KeyDown += txtMesaj_KeyDown;

        // btnGonder
        btnGonder.BackColor = Color.RoyalBlue;
        btnGonder.Dock = DockStyle.Fill;
        btnGonder.FlatStyle = FlatStyle.Flat;
        btnGonder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGonder.ForeColor = Color.White;
        btnGonder.Margin = new Padding(0, 0, 0, 4);
        btnGonder.Name = "btnGonder";
        btnGonder.Text = "Gönder";
        btnGonder.UseVisualStyleBackColor = false;
        btnGonder.Click += btnGonder_Click;

        // lblDurum
        lblDurum.AutoEllipsis = true;
        lblDurum.Dock = DockStyle.Fill;
        lblDurum.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
        lblDurum.ForeColor = Color.DimGray;
        lblDurum.Margin = new Padding(0);
        lblDurum.Name = "lblDurum";
        lblDurum.Text = "Hazır — Yerel Ollama (http://localhost:11434)";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;

        tlpAlt.Controls.Add(txtMesaj, 0, 0);
        tlpAlt.Controls.Add(btnGonder, 1, 0);
        tlpAlt.Controls.Add(lblDurum, 0, 1);
        tlpAlt.SetColumnSpan(lblDurum, 2);

        // AnaForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(840, 580);
        MinimumSize = new Size(760, 460);
        Controls.Add(rtbSohbet);
        Controls.Add(tlpUst);
        Controls.Add(tlpAlt);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 - LLM Sohbet Botu (Ollama)";
        Load += AnaForm_Load;
        FormClosed += AnaForm_FormClosed;

        tlpUst.ResumeLayout(false);
        tlpUst.PerformLayout();
        tlpAlt.ResumeLayout(false);
        tlpAlt.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
