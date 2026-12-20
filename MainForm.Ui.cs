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
        private Button btnMenuYenile;
        private Label lblSidebarAlt;

        // Header
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblDurum;

        // KPI
        private Panel pnlKpiBar;
        private Panel pnlKpiSube;
        private Panel pnlKpiDurum;
        private Panel pnlKpiUcret;
        private Panel pnlKpiGuncelleme;
        private Label lblKpiSubeBaslik;
        private Label lblKpiSubeDeger;
        private Label lblKpiDurumBaslik;
        private Label lblKpiDurumDeger;
        private Label lblKpiUcretBaslik;
        private Label lblKpiUcretDeger;
        private Label lblKpiGuncellemeBaslik;
        private Label lblKpiGuncellemeDeger;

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
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblSeciliBilgi;

        // Grid
        private Panel pnlGrid;
        private Label lblGridBaslik;
        private DataGridView gridKargolar;

        // Footer / log strip
        private Panel pnlAlt;
        private Label lblSpDurum;
        private Label lblLogSerit;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1360, 800);
            this.Name = "MainForm";
            this.Text = "Kargo ve Teslimat Takip Otomasyonu";
            this.Load += new EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
        }

        private void UiOlustur()
        {
            // Root
            pnlRoot = new Panel { Dock = DockStyle.Fill, BackColor = Tema.ArkaPlan };
            this.Controls.Add(pnlRoot);

            // Sidebar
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
                Text = "Teslimat Otomasyonu",
                Font = Tema.KucukFont,
                ForeColor = Tema.YaziSoluk,
                AutoSize = false,
                Height = 30,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.TopLeft,
                Padding = new Padding(18, 0, 0, 0)
            };

            var pnlMenu = new Panel { Dock = DockStyle.Top, Height = 220, Padding = new Padding(10, 20, 10, 10) };
            btnMenuKargo = new Button { Text = "  ⬤  Kargo Ekranı", Dock = DockStyle.Top };
            btnMenuLog = new Button { Text = "  ⬤  SP / Log Özeti", Dock = DockStyle.Top };
            btnMenuYenile = new Button { Text = "  ⬤  Yenile", Dock = DockStyle.Top };
            Tema.MenuButtonAyarla(btnMenuKargo, true);
            Tema.MenuButtonAyarla(btnMenuLog, false);
            Tema.MenuButtonAyarla(btnMenuYenile, false);

            // Add in reverse for Dock Top order
            pnlMenu.Controls.Add(btnMenuYenile);
            pnlMenu.Controls.Add(Spacer(8));
            pnlMenu.Controls.Add(btnMenuLog);
            pnlMenu.Controls.Add(Spacer(8));
            pnlMenu.Controls.Add(btnMenuKargo);

            lblSidebarAlt = new Label
            {
                Text = "MSSQL + C# WinForms\n.NET Framework 4.8\n\n© KargoTakipDB",
                Font = Tema.KucukFont,
                ForeColor = Tema.YaziSoluk,
                Dock = DockStyle.Bottom,
                Height = 90,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(18, 0, 0, 16)
            };

            var pnlSideLine = new Panel { Dock = DockStyle.Top, Height = 1, BackColor = Tema.Kenarlik };

            pnlSidebar.Controls.Add(lblSidebarAlt);
            pnlSidebar.Controls.Add(pnlMenu);
            pnlSidebar.Controls.Add(pnlSideLine);
            pnlSidebar.Controls.Add(lblLogoAlt);
            pnlSidebar.Controls.Add(lblLogo);

            // Content area
            pnlContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = Tema.ArkaPlan };
            pnlRoot.Controls.Add(pnlContent);
            pnlContent.BringToFront();

            // Header
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Tema.ArkaPlan };
            lblBaslik = new Label
            {
                Text = "Kargo ve Teslimat Takip",
                Font = Tema.BaslikFont,
                ForeColor = Tema.Yazi,
                AutoSize = true,
                Location = new Point(0, 5)
            };
            lblAltBaslik = new Label
            {
                Text = "Tek ekrandan kargo yönetimi, filtreleme ve canlı operasyon özeti",
                Font = Tema.NormalFont,
                ForeColor = Tema.YaziSoluk,
                AutoSize = true,
                Location = new Point(2, 40)
            };
            lblDurum = new Label
            {
                Text = "Hazır.",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Tema.Basarili,
                AutoSize = false,
                Height = 24,
                Dock = DockStyle.Bottom,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 4, 0)
            };
            pnlHeader.Controls.Add(lblDurum);
            pnlHeader.Controls.Add(lblAltBaslik);
            pnlHeader.Controls.Add(lblBaslik);

            // KPI bar
            pnlKpiBar = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Tema.ArkaPlan, Padding = new Padding(0, 6, 0, 6) };
            pnlKpiSube = KpiKartOlustur("Aktif Şube Sayısı", out lblKpiSubeBaslik, out lblKpiSubeDeger);
            pnlKpiDurum = KpiKartOlustur("Durum Sayısı", out lblKpiDurumBaslik, out lblKpiDurumDeger);
            pnlKpiUcret = KpiKartOlustur("Ortalama Ücret", out lblKpiUcretBaslik, out lblKpiUcretDeger);
            pnlKpiGuncelleme = KpiKartOlustur("Son Güncelleme", out lblKpiGuncellemeBaslik, out lblKpiGuncellemeDeger);

            var kpiTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Tema.ArkaPlan
            };
            kpiTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            kpiTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlKpiSube.Margin = new Padding(0, 0, 8, 0);
            pnlKpiDurum.Margin = new Padding(8, 0, 8, 0);
            pnlKpiUcret.Margin = new Padding(8, 0, 8, 0);
            pnlKpiGuncelleme.Margin = new Padding(8, 0, 0, 0);
            pnlKpiSube.Dock = DockStyle.Fill;
            pnlKpiDurum.Dock = DockStyle.Fill;
            pnlKpiUcret.Dock = DockStyle.Fill;
            pnlKpiGuncelleme.Dock = DockStyle.Fill;

            kpiTable.Controls.Add(pnlKpiSube, 0, 0);
            kpiTable.Controls.Add(pnlKpiDurum, 1, 0);
            kpiTable.Controls.Add(pnlKpiUcret, 2, 0);
            kpiTable.Controls.Add(pnlKpiGuncelleme, 3, 0);
            pnlKpiBar.Controls.Add(kpiTable);

            // Form panel
            pnlForm = new Panel { Dock = DockStyle.Top, Height = 145, BackColor = Tema.Panel, Padding = new Padding(14) };
            Tema.KartBoya(pnlForm);

            lblFormBaslik = new Label
            {
                Text = "Kargo İşlemleri",
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.Vurgu,
                AutoSize = true,
                Location = new Point(14, 10)
            };

            // Row of inputs
            int topLabel = 40;
            int topInput = 62;
            int x = 14;
            int gap = 14;

            lblSehir = MakeLabel("Şehir / Filtre", x, topLabel);
            cmbSehir = MakeCombo(x, topInput, 150);

            x += 150 + gap;
            lblSube = MakeLabel("Şube", x, topLabel);
            cmbSube = MakeCombo(x, topInput, 200);

            x += 200 + gap;
            lblDurumSec = MakeLabel("Durum", x, topLabel);
            cmbDurum = MakeCombo(x, topInput, 150);

            x += 150 + gap;
            lblAlici = MakeLabel("Alıcı Adı", x, topLabel);
            txtAlici = MakeTextBox(x, topInput, 200);

            x += 200 + gap;
            lblUcret = MakeLabel("Ücret (₺)", x, topLabel);
            txtUcret = MakeTextBox(x, topInput, 110);

            // Buttons
            int btnY = 58;
            btnEkle = MakeButton("Ekle", x + 130, btnY, 90, true);
            btnGuncelle = MakeButton("Güncelle", x + 130 + 98, btnY, 100, false);
            btnSil = MakeButton("Sil", x + 130 + 98 + 108, btnY, 80, false);
            btnTemizle = MakeButton("Temizle", x + 130 + 98 + 108 + 88, btnY, 90, false);
            // Danger-ish accent for Sil
            btnSil.BackColor = Color.FromArgb(120, 45, 45);
            btnSil.FlatAppearance.MouseOverBackColor = Color.FromArgb(150, 55, 55);

            lblSeciliBilgi = new Label
            {
                Text = "Seçili Kargo: yok",
                Font = Tema.KucukFont,
                ForeColor = Tema.YaziSoluk,
                AutoSize = true,
                Location = new Point(14, 112)
            };

            pnlForm.Controls.Add(lblFormBaslik);
            pnlForm.Controls.Add(lblSehir);
            pnlForm.Controls.Add(cmbSehir);
            pnlForm.Controls.Add(lblSube);
            pnlForm.Controls.Add(cmbSube);
            pnlForm.Controls.Add(lblDurumSec);
            pnlForm.Controls.Add(cmbDurum);
            pnlForm.Controls.Add(lblAlici);
            pnlForm.Controls.Add(txtAlici);
            pnlForm.Controls.Add(lblUcret);
            pnlForm.Controls.Add(txtUcret);
            pnlForm.Controls.Add(btnEkle);
            pnlForm.Controls.Add(btnGuncelle);
            pnlForm.Controls.Add(btnSil);
            pnlForm.Controls.Add(btnTemizle);
            pnlForm.Controls.Add(lblSeciliBilgi);

            // Grid panel
            pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Panel, Padding = new Padding(10) };
            Tema.KartBoya(pnlGrid);
            lblGridBaslik = new Label
            {
                Text = "Kargo Listesi (Şube + Durum JOIN)",
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.Vurgu,
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft
            };
            gridKargolar = new DataGridView { Dock = DockStyle.Fill };
            Tema.GridAyarla(gridKargolar);
            pnlGrid.Controls.Add(gridKargolar);
            pnlGrid.Controls.Add(lblGridBaslik);

            // Bottom info strip
            pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 62, BackColor = Tema.Panel, Padding = new Padding(10) };
            Tema.KartBoya(pnlAlt);
            lblSpDurum = new Label
            {
                Text = "SP: sp_SehirListele, sp_SubeListele, sp_DurumListele, sp_KargoListele, sp_KargoEkle, sp_KargoGuncelle, sp_KargoSil, sp_DashboardOzet, sp_LogOzeti  |  Trigger: trg_Kargolar_Kontrol (Ücret > 0 + Log)",
                Font = Tema.KucukFont,
                ForeColor = Tema.YaziSoluk,
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.MiddleLeft
            };
            lblLogSerit = new Label
            {
                Text = "Son log: -",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Tema.Yazi,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlAlt.Controls.Add(lblLogSerit);
            pnlAlt.Controls.Add(lblSpDurum);

            // Spacer between sections
            var sp1 = Spacer(10);
            var sp2 = Spacer(10);
            var sp3 = Spacer(10);

            // Add to content (order matters for Dock)
            pnlContent.Controls.Add(pnlGrid);      // Fill
            pnlContent.Controls.Add(sp3);          // Bottom spacer
            pnlContent.Controls.Add(pnlAlt);       // Bottom
            pnlContent.Controls.Add(sp2);          // spacer
            pnlContent.Controls.Add(pnlForm);      // Top
            pnlContent.Controls.Add(sp1);          // spacer
            pnlContent.Controls.Add(pnlKpiBar);    // Top
            pnlContent.Controls.Add(pnlHeader);    // Top
        }

        private Panel Spacer(int height)
        {
            return new Panel { Dock = DockStyle.Top, Height = height, BackColor = Tema.ArkaPlan };
        }

        private Label MakeLabel(string text, int x, int y)
        {
            var l = new Label
            {
                Text = text,
                ForeColor = Tema.YaziSoluk,
                Font = Tema.KucukFont,
                AutoSize = true,
                Location = new Point(x, y),
                BackColor = Color.Transparent
            };
            return l;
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

        private Panel KpiKartOlustur(string baslik, out Label lblBaslik, out Label lblDeger)
        {
            var panel = new Panel { BackColor = Tema.Kart, Padding = new Padding(12) };
            Tema.KartBoya(panel);

            var accent = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = Tema.Vurgu };
            panel.Controls.Add(accent);

            lblBaslik = new Label
            {
                Text = baslik,
                Font = Tema.KpiBaslikFont,
                ForeColor = Tema.YaziSoluk,
                AutoSize = false,
                Location = new Point(16, 10),
                Size = new Size(260, 20),
                BackColor = Color.Transparent
            };
            lblDeger = new Label
            {
                Text = "-",
                Font = Tema.KpiDegerFont,
                ForeColor = Tema.Yazi,
                AutoSize = false,
                Location = new Point(16, 34),
                Size = new Size(260, 40),
                BackColor = Color.Transparent
            };
            panel.Controls.Add(lblDeger);
            panel.Controls.Add(lblBaslik);
            return panel;
        }
    }
}
