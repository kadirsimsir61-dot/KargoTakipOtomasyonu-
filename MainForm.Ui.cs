using System;
using System.Drawing;
using System.Windows.Forms;

namespace KargoTakip
{
    public partial class MainForm
    {
        // Root
        private Panel pnlRoot;
        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Panel pnlContent;

        // Sidebar
        private Label lblLogo;
        private Label lblLogoAlt;
        private Button btnMenuKargo;
        private Button btnMenuLog;
        private Button btnMenuRapor;
        private Button btnMenuYenile;
        private Label lblSidebarAlt;

        // Header
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblDurum;

        // KPI (6 kart)
        private Panel pnlKpiBar;
        private Panel pnlKpiSube, pnlKpiDurum, pnlKpiToplam, pnlKpiCiro, pnlKpiUcret, pnlKpiGuncelleme;
        private Label lblKpiSubeBaslik, lblKpiSubeDeger;
        private Label lblKpiDurumBaslik, lblKpiDurumDeger;
        private Label lblKpiToplamBaslik, lblKpiToplamDeger;
        private Label lblKpiCiroBaslik, lblKpiCiroDeger;
        private Label lblKpiUcretBaslik, lblKpiUcretDeger;
        private Label lblKpiGuncellemeBaslik, lblKpiGuncellemeDeger;

        // Form bar
        private Panel pnlForm;
        private Label lblFormBaslik;
        private Label lblSehir;
        private ComboBox cmbSehir;
        private Label lblSube;
        private ComboBox cmbSube;
        private Label lblDurumSec;
        private ComboBox cmbDurum;
        private Label lblAlici;
        private TextBox txtAlici;
        private Label lblUcret;
        private TextBox txtUcret;
        private Label lblDesi;
        private TextBox txtDesi;
        private Label lblOncelik;
        private ComboBox cmbOncelik;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblSeciliBilgi;

        // Filtre bar
        private Panel pnlFiltre;
        private Label lblArama;
        private TextBox txtArama;
        private Button btnAra;
        private Label lblDurumFiltre;
        private ComboBox cmbDurumFiltre;
        private Button btnFiltreSifirla;
        private Button btnCsv;

        // Grid
        private Panel pnlGrid;
        private Label lblGridBaslik;
        private DataGridView gridKargolar;

        // Footer
        private Panel pnlAlt;
        private Label lblSpDurum;
        private Label lblLogSerit;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1360, 860);
            this.Name = "MainForm";
            this.Text = "Kargo ve Teslimat Takip Otomasyonu v2.0";
            this.Load += new EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
        }

        private void UiOlustur()
        {
            pnlRoot = new Panel { Dock = DockStyle.Fill, BackColor = Tema.ArkaPlan };
            this.Controls.Add(pnlRoot);

            // Sol menü
            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Tema.Panel };
            pnlRoot.Controls.Add(pnlSidebar);

            lblLogo = new Label
            {
                Text = "KARGO TAKİP",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Tema.Vurgu,
                AutoSize = false,
                Height = 40,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(16, 0, 0, 0)
            };
            lblLogoAlt = new Label
            {
                Text = "Teslimat Otomasyonu v2.0",
                Font = Tema.KucukFont,
                ForeColor = Tema.YaziSoluk,
                AutoSize = false,
                Height = 30,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.TopLeft,
                Padding = new Padding(18, 0, 0, 0)
            };

            var pnlMenu = new Panel { Dock = DockStyle.Top, Height = 280, Padding = new Padding(10, 20, 10, 10) };
            btnMenuKargo = new Button { Text = "  ⬤  Kargo Ekranı", Dock = DockStyle.Top };
            btnMenuLog = new Button { Text = "  ⬤  SP / Log Özeti", Dock = DockStyle.Top };
            btnMenuRapor = new Button { Text = "  ⬤  Şehir Raporu", Dock = DockStyle.Top };
            btnMenuYenile = new Button { Text = "  ⬤  Yenile", Dock = DockStyle.Top };
            Tema.MenuButtonAyarla(btnMenuKargo, true);
            Tema.MenuButtonAyarla(btnMenuLog, false);
            Tema.MenuButtonAyarla(btnMenuRapor, false);
            Tema.MenuButtonAyarla(btnMenuYenile, false);

            pnlMenu.Controls.Add(btnMenuYenile);
            pnlMenu.Controls.Add(Spacer(8));
            pnlMenu.Controls.Add(btnMenuRapor);
            pnlMenu.Controls.Add(Spacer(8));
            pnlMenu.Controls.Add(btnMenuLog);
            pnlMenu.Controls.Add(Spacer(8));
            pnlMenu.Controls.Add(btnMenuKargo);

            lblSidebarAlt = new Label
            {
                Text = "MSSQL + C# WinForms\n.NET Framework 4.8\n\n© KargoTakipDB v2.0",
                Font = Tema.KucukFont,
                ForeColor = Tema.YaziSoluk,
                Dock = DockStyle.Bottom,
                Height = 90,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(18, 0, 0, 16)
            };

            pnlSidebar.Controls.Add(lblSidebarAlt);
            pnlSidebar.Controls.Add(pnlMenu);
            pnlSidebar.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Tema.Kenarlik });
            pnlSidebar.Controls.Add(lblLogoAlt);
            pnlSidebar.Controls.Add(lblLogo);

            // İçerik
            pnlContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = Tema.ArkaPlan };
            pnlRoot.Controls.Add(pnlContent);
            pnlContent.BringToFront();

            // 1) Başlık: 3 satır (başlık / açıklama / durum) => çakışma yok
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 85, BackColor = Tema.ArkaPlan };
            var headerTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            headerTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            headerTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            headerTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));

            lblBaslik = new Label
            {
                Text = "Kargo ve Teslimat Takip v2.0",
                Font = Tema.BaslikFont,
                ForeColor = Tema.Yazi,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            lblAltBaslik = new Label
            {
                Text = "Şehir raporu, canlı filtre, Desi/Öncelik ve CSV dışa aktarma ile tek ekran operasyon",
                Font = Tema.NormalFont,
                ForeColor = Tema.YaziSoluk,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            lblDurum = new Label
            {
                Text = "Hazır.",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Tema.Basarili,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 4, 0),
                BackColor = Color.Transparent
            };
            headerTable.Controls.Add(lblBaslik, 0, 0);
            headerTable.Controls.Add(lblAltBaslik, 0, 1);
            headerTable.Controls.Add(lblDurum, 0, 2);
            pnlHeader.Controls.Add(headerTable);

            // 2) KPI kartları: 6 kart, dinamik genişlik ve küçültülmüş değer fontları
            pnlKpiBar = new Panel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(0, 6, 0, 6) };
            var kpiTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            for (int i = 0; i < 6; i++)
                kpiTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 6));
            kpiTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlKpiSube = KpiKartOlustur("Aktif Şube Sayısı", out lblKpiSubeBaslik, out lblKpiSubeDeger);
            pnlKpiDurum = KpiKartOlustur("Durum Sayısı", out lblKpiDurumBaslik, out lblKpiDurumDeger);
            pnlKpiToplam = KpiKartOlustur("Toplam Kargo Sayısı", out lblKpiToplamBaslik, out lblKpiToplamDeger, 16F);
            pnlKpiCiro = KpiKartOlustur("Toplam Ciro", out lblKpiCiroBaslik, out lblKpiCiroDeger, 15F);
            pnlKpiUcret = KpiKartOlustur("Ortalama Ücret", out lblKpiUcretBaslik, out lblKpiUcretDeger, 16F);
            pnlKpiGuncelleme = KpiKartOlustur("Son Güncelleme", out lblKpiGuncellemeBaslik, out lblKpiGuncellemeDeger, 14F);

            int k = 0;
            foreach (var kart in new[] { pnlKpiSube, pnlKpiDurum, pnlKpiToplam, pnlKpiCiro, pnlKpiUcret, pnlKpiGuncelleme })
            {
                kart.Dock = DockStyle.Fill;
                kart.Margin = new Padding(k == 0 ? 0 : 5, 0, k == 5 ? 0 : 5, 0);
                kpiTable.Controls.Add(kart, k, 0);
                k++;
            }
            pnlKpiBar.Controls.Add(kpiTable);

            // 3) Kargo işlemleri: 1. satır alanlar, 2. satır bilgi + butonlar (taşma yok)
            pnlForm = new Panel { Dock = DockStyle.Top, Height = 175, BackColor = Tema.Panel, Padding = new Padding(14) };
            Tema.KartBoya(pnlForm);
            lblFormBaslik = new Label { Text = "Kargo İşlemleri", Font = Tema.AltBaslikFont, ForeColor = Tema.Vurgu, AutoSize = true, Location = new Point(14, 6) };
            pnlForm.Controls.Add(lblFormBaslik);

            int topLabel = 32;
            int topInput = 54;
            int x = 14;
            int gap = 12;

            lblSehir = MakeLabel("Şehir / Filtre", x, topLabel);
            cmbSehir = MakeCombo(x, topInput, 130);
            x += 130 + gap;

            lblSube = MakeLabel("Şube", x, topLabel);
            cmbSube = MakeCombo(x, topInput, 175);
            x += 175 + gap;

            lblDurumSec = MakeLabel("Durum", x, topLabel);
            cmbDurum = MakeCombo(x, topInput, 130);
            x += 130 + gap;

            lblAlici = MakeLabel("Alıcı Adı", x, topLabel);
            txtAlici = MakeTextBox(x, topInput, 160);
            x += 160 + gap;

            lblUcret = MakeLabel("Ücret (₺)", x, topLabel);
            txtUcret = MakeTextBox(x, topInput, 95);
            x += 95 + gap;

            lblDesi = MakeLabel("Desi", x, topLabel);
            txtDesi = MakeTextBox(x, topInput, 70);
            txtDesi.Text = "1,00";
            x += 70 + gap;

            lblOncelik = MakeLabel("Öncelik", x, topLabel);
            cmbOncelik = MakeCombo(x, topInput, 120);
            cmbOncelik.Items.AddRange(new object[] { "Standart", "Ekspres", "Kırılabilir" });
            cmbOncelik.SelectedIndex = 0;

            foreach (var c in new Control[] { lblSehir, cmbSehir, lblSube, cmbSube, lblDurumSec, cmbDurum, lblAlici, txtAlici, lblUcret, txtUcret, lblDesi, txtDesi, lblOncelik, cmbOncelik })
                pnlForm.Controls.Add(c);

            var pnlFormAlt = new Panel { Dock = DockStyle.Bottom, Height = 46, BackColor = Color.Transparent };

            btnEkle = MakeButton("Ekle", 0, 0, 80, true);
            btnGuncelle = MakeButton("Güncelle", 0, 0, 90, false);
            btnSil = MakeButton("Sil", 0, 0, 70, false);
            btnSil.BackColor = Color.FromArgb(120, 45, 45);
            btnSil.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 55, 55);
            btnTemizle = MakeButton("Temizle", 0, 0, 85, false);

            var flpIslem = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 345,
                Height = 42,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 3, 0, 0),
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            foreach (var b in new[] { btnEkle, btnGuncelle, btnSil, btnTemizle })
            {
                b.Margin = new Padding(0, 0, 4, 0);
                flpIslem.Controls.Add(b);
            }

            lblSeciliBilgi = new Label
            {
                Text = "Seçili Kargo: yok",
                Font = Tema.KucukFont,
                ForeColor = Tema.YaziSoluk,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };

            pnlFormAlt.Controls.Add(flpIslem);
            pnlFormAlt.Controls.Add(lblSeciliBilgi);
            pnlForm.Controls.Add(pnlFormAlt);

            // 4) Arama / filtre çubuğu: yüksekliği artırıldı, kontroller tam görünür
            pnlFiltre = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Tema.Panel, Padding = new Padding(10) };
            Tema.KartBoya(pnlFiltre);
            lblArama = MakeLabel("Takip No / Alıcı Adı", 14, 12);
            txtArama = MakeTextBox(14, 38, 220);
            btnAra = MakeButton("Ara", 242, 34, 70, false);
            lblDurumFiltre = MakeLabel("Durum Filtresi", 326, 12);
            cmbDurumFiltre = MakeCombo(326, 38, 150);
            btnFiltreSifirla = MakeButton("Filtreleri Sıfırla", 486, 34, 125, false);
            btnCsv = MakeButton("CSV Dışa Aktar", 619, 34, 120, true);
            foreach (var c in new Control[] { lblArama, txtArama, btnAra, lblDurumFiltre, cmbDurumFiltre, btnFiltreSifirla, btnCsv })
                pnlFiltre.Controls.Add(c);

            // 5) Grid
            pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Panel, Padding = new Padding(10) };
            Tema.KartBoya(pnlGrid);
            lblGridBaslik = new Label { Text = "Kargo Listesi (Şube + Durum JOIN)", Font = Tema.AltBaslikFont, ForeColor = Tema.Vurgu, Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleLeft };
            gridKargolar = new DataGridView { Dock = DockStyle.Fill };
            Tema.GridAyarla(gridKargolar);
            pnlGrid.Controls.Add(gridKargolar);
            pnlGrid.Controls.Add(lblGridBaslik);

            // Alt bilgi / log şeridi
            pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 62, BackColor = Tema.Panel, Padding = new Padding(10) };
            Tema.KartBoya(pnlAlt);
            lblSpDurum = new Label
            {
                Text = "SP: sp_KargoListele(@Sehir,@DurumId,@Arama), sp_SehirRaporu, sp_DashboardOzet, sp_LogOzeti  |  Trigger: trg_Kargolar_Kontrol (Ücret>0, Desi>0, Silme logu)  |  View: vw_SehirOzetRaporu",
                Font = Tema.KucukFont,
                ForeColor = Tema.YaziSoluk,
                Dock = DockStyle.Top,
                Height = 22
            };
            lblLogSerit = new Label { Text = "Son log: -", Font = new Font("Segoe UI", 9F), ForeColor = Tema.Yazi, Dock = DockStyle.Fill };
            pnlAlt.Controls.Add(lblLogSerit);
            pnlAlt.Controls.Add(lblSpDurum);

            // Dock sırası: en üstten başlayıp aşağı doğru, grid en sonda Fill kalır.
            pnlContent.Controls.Add(pnlGrid);
            pnlContent.Controls.Add(Spacer(8));
            pnlContent.Controls.Add(pnlAlt);
            pnlContent.Controls.Add(pnlFiltre);
            pnlContent.Controls.Add(Spacer(8));
            pnlContent.Controls.Add(pnlForm);
            pnlContent.Controls.Add(Spacer(8));
            pnlContent.Controls.Add(pnlKpiBar);
            pnlContent.Controls.Add(pnlHeader);
        }

        private Panel Spacer(int height)
        {
            return new Panel { Dock = DockStyle.Top, Height = height, BackColor = Tema.ArkaPlan };
        }

        private Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                ForeColor = Tema.YaziSoluk,
                Font = Tema.KucukFont,
                AutoSize = true,
                Location = new Point(x, y),
                BackColor = Color.Transparent
            };
        }

        private ComboBox MakeCombo(int x, int y, int width)
        {
            var c = new ComboBox { Location = new Point(x, y), Width = width, DropDownStyle = ComboBoxStyle.DropDownList };
            Tema.ComboBoxAyarla(c);
            return c;
        }

        private TextBox MakeTextBox(int x, int y, int width)
        {
            var t = new TextBox { Location = new Point(x, y), Width = width };
            Tema.TextBoxAyarla(t);
            return t;
        }

        private Button MakeButton(string text, int x, int y, int width, bool birincil)
        {
            var b = new Button { Text = text, Location = new Point(x, y), Width = width, Height = 36 };
            Tema.ButtonAyarla(b, birincil);
            return b;
        }

        private Panel KpiKartOlustur(string baslik, out Label lblBaslik, out Label lblDeger, float degerFontBoyutu = 16F)
        {
            var panel = new Panel { BackColor = Tema.Kart, Padding = new Padding(8, 6, 8, 6) };
            Tema.KartBoya(panel);

            var accent = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = Tema.Vurgu };
            panel.Controls.Add(accent);

            var icerik = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = Color.Transparent
            };
            icerik.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            icerik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblBaslik = new Label
            {
                Text = baslik,
                Font = Tema.KpiBaslikFont,
                ForeColor = Tema.YaziSoluk,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            lblDeger = new Label
            {
                Text = "-",
                Font = new Font("Segoe UI", degerFontBoyutu, FontStyle.Bold),
                ForeColor = Tema.Yazi,
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };

            icerik.Controls.Add(lblBaslik, 0, 0);
            icerik.Controls.Add(lblDeger, 0, 1);
            panel.Controls.Add(icerik);
            return panel;
        }
    }
}
