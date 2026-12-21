using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace KargoTakip
{
    public partial class MainForm : Form
    {
        private int? _seciliKargoId = null;
        private bool _yukleniyor = false;
        private string _aktifFiltreSehir = null; // Grid filtresi (Tümü = null)
        private enum AktifTablo { Kargolar, Loglar, SehirRaporu }
        private AktifTablo _aktifTablo = AktifTablo.Kargolar;

        public MainForm()
        {
            InitializeComponent();
            Tema.FormAyarla(this);
            UiOlustur();
            OlaylariBagla();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                TumVerileriYukle();
                DurumYaz("Hazır. Veriler yüklendi.", false);
            }
            catch (Exception ex)
            {
                DurumYaz("Başlangıç hatası: " + HataMesaji(ex), true);
            }
        }

        private void OlaylariBagla()
        {
            btnMenuKargo.Click += (s, e) => { MenuAktifEt(btnMenuKargo); KargoEkraniniGoster(); };
            btnMenuLog.Click += (s, e) => { MenuAktifEt(btnMenuLog); LogEkraniniGoster(); };
            btnMenuRapor.Click += (s, e) => { MenuAktifEt(btnMenuRapor); SehirRaporunuGoster(); };
            btnMenuYenile.Click += (s, e) => { MenuAktifEt(btnMenuKargo); TumVerileriYukle(); KargoEkraniniGoster(); DurumYaz("Tüm veriler yenilendi.", false); };

            cmbSehir.SelectedIndexChanged += CmbSehir_SelectedIndexChanged;
            btnEkle.Click += BtnEkle_Click;
            btnGuncelle.Click += BtnGuncelle_Click;
            btnSil.Click += BtnSil_Click;
            btnTemizle.Click += (s, e) => { FormuTemizle(); DurumYaz("Form temizlendi.", false); };
            gridKargolar.CellClick += GridKargolar_CellClick;
            gridKargolar.CellFormatting += GridKargolar_CellFormatting;

            btnAra.Click += (s, e) => KargolariYukle(_aktifFiltreSehir);
            txtArama.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) KargolariYukle(_aktifFiltreSehir); };
            cmbDurumFiltre.SelectedIndexChanged += (s, e) =>
            {
                if (!_yukleniyor) KargolariYukle(_aktifFiltreSehir);
            };
            btnFiltreSifirla.Click += (s, e) => FiltreleriSifirla();
            btnCsv.Click += BtnCsv_Click;
        }

        private void TumVerileriYukle()
        {
            _yukleniyor = true;
            try
            {
                _aktifFiltreSehir = null;
                SehirleriYukle();
                DurumlariYukle();
                SubeleriYukle(null);
                KargolariYukle(null);
                DashboardYukle();
                LoglariYukle();
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private void SehirleriYukle()
        {
            DataTable dt = Db.Query("sp_SehirListele");
            var secili = cmbSehir.SelectedValue == null ? null : cmbSehir.SelectedValue.ToString();

            DataTable kaynak = dt.Clone();
            DataRow tumu = kaynak.NewRow();
            tumu["Sehir"] = "Tümü";
            kaynak.Rows.Add(tumu);
            foreach (DataRow r in dt.Rows)
            {
                DataRow nr = kaynak.NewRow();
                nr["Sehir"] = r["Sehir"];
                kaynak.Rows.Add(nr);
            }

            cmbSehir.DisplayMember = "Sehir";
            cmbSehir.ValueMember = "Sehir";
            cmbSehir.DataSource = kaynak;

            if (!string.IsNullOrEmpty(secili))
            {
                cmbSehir.SelectedValue = secili;
                if (cmbSehir.SelectedIndex < 0) cmbSehir.SelectedIndex = 0;
            }
            else
            {
                cmbSehir.SelectedIndex = 0;
            }
        }

        private void DurumlariYukle()
        {
            DataTable dt = Db.Query("sp_DurumListele");
            cmbDurum.DisplayMember = "DurumAdi";
            cmbDurum.ValueMember = "DurumId";
            cmbDurum.DataSource = dt;
            if (cmbDurum.Items.Count > 0) cmbDurum.SelectedIndex = 0;

            // Durum filtresi: Tümü + tüm durumlar
            DataTable filtre = dt.Clone();
            DataRow tumu = filtre.NewRow();
            tumu["DurumId"] = 0;
            tumu["DurumAdi"] = "Tümü";
            filtre.Rows.Add(tumu);
            foreach (DataRow r in dt.Rows)
            {
                DataRow nr = filtre.NewRow();
                nr["DurumId"] = r["DurumId"];
                nr["DurumAdi"] = r["DurumAdi"];
                filtre.Rows.Add(nr);
            }
            cmbDurumFiltre.DisplayMember = "DurumAdi";
            cmbDurumFiltre.ValueMember = "DurumId";
            cmbDurumFiltre.DataSource = filtre;
            cmbDurumFiltre.SelectedIndex = 0;
        }

        private void SubeleriYukle(string sehir)
        {
            DataTable dt = Db.Query("sp_SubeListele",
                Db.P("@Sehir", string.IsNullOrWhiteSpace(sehir) || sehir == "Tümü" ? (object)DBNull.Value : sehir));

            cmbSube.DisplayMember = "SubeAdi";
            cmbSube.ValueMember = "SubeId";
            cmbSube.DataSource = dt;
            if (cmbSube.Items.Count > 0) cmbSube.SelectedIndex = 0;
        }

        private void KargolariYukle(string sehir)
        {
            int? seciliId = _seciliKargoId;
            int durumId = cmbDurumFiltre.SelectedValue == null ? 0 : Convert.ToInt32(cmbDurumFiltre.SelectedValue);
            string arama = txtArama.Text.Trim();

            DataTable dt = Db.Query("sp_KargoListele",
                Db.P("@Sehir", string.IsNullOrWhiteSpace(sehir) || sehir == "Tümü" ? (object)DBNull.Value : sehir),
                Db.P("@DurumId", durumId == 0 ? (object)DBNull.Value : durumId),
                Db.P("@Arama", string.IsNullOrWhiteSpace(arama) ? (object)DBNull.Value : arama));

            _aktifTablo = AktifTablo.Kargolar;
            gridKargolar.DataSource = dt;
            GridKolonDuzenle();

            if (seciliId.HasValue)
                SatirSec(seciliId.Value);
        }

        private void GridKolonDuzenle()
        {
            if (gridKargolar.Columns.Contains("KargoId")) gridKargolar.Columns["KargoId"].Visible = false;
            if (gridKargolar.Columns.Contains("SubeId")) gridKargolar.Columns["SubeId"].Visible = false;
            if (gridKargolar.Columns.Contains("DurumId")) gridKargolar.Columns["DurumId"].Visible = false;

            if (gridKargolar.Columns.Contains("TakipNo")) gridKargolar.Columns["TakipNo"].HeaderText = "Takip No";
            if (gridKargolar.Columns.Contains("Sehir")) gridKargolar.Columns["Sehir"].HeaderText = "Şehir";
            if (gridKargolar.Columns.Contains("SubeAdi")) gridKargolar.Columns["SubeAdi"].HeaderText = "Şube";
            if (gridKargolar.Columns.Contains("DurumAdi")) gridKargolar.Columns["DurumAdi"].HeaderText = "Durum";
            if (gridKargolar.Columns.Contains("AliciAd")) gridKargolar.Columns["AliciAd"].HeaderText = "Alıcı";
            if (gridKargolar.Columns.Contains("Ucret"))
            {
                gridKargolar.Columns["Ucret"].HeaderText = "Ücret (₺)";
                gridKargolar.Columns["Ucret"].DefaultCellStyle.Format = "N2";
                gridKargolar.Columns["Ucret"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (gridKargolar.Columns.Contains("Desi"))
            {
                gridKargolar.Columns["Desi"].HeaderText = "Desi";
                gridKargolar.Columns["Desi"].DefaultCellStyle.Format = "N2";
                gridKargolar.Columns["Desi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (gridKargolar.Columns.Contains("Oncelik")) gridKargolar.Columns["Oncelik"].HeaderText = "Öncelik";
            if (gridKargolar.Columns.Contains("GuncellemeTarihi"))
            {
                gridKargolar.Columns["GuncellemeTarihi"].HeaderText = "Güncelleme Tarihi";
                gridKargolar.Columns["GuncellemeTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            }
        }

        private void GridKargolar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (_aktifTablo != AktifTablo.Kargolar) return;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (!gridKargolar.Columns[e.ColumnIndex].Name.Equals("DurumAdi", StringComparison.OrdinalIgnoreCase)) return;
            if (e.Value == null || e.Value == DBNull.Value) return;

            string durum = e.Value.ToString();
            if (durum == "Teslim Edildi") { e.CellStyle.BackColor = Tema.Basarili; e.CellStyle.ForeColor = Color.White; }
            else if (durum == "Dağıtımda") { e.CellStyle.BackColor = Tema.Vurgu; e.CellStyle.ForeColor = Color.FromArgb(20, 20, 20); }
            else if (durum == "Yolda") { e.CellStyle.BackColor = Color.FromArgb(52, 152, 219); e.CellStyle.ForeColor = Color.White; }
            else if (durum == "Şubede") { e.CellStyle.BackColor = Color.FromArgb(241, 196, 15); e.CellStyle.ForeColor = Color.FromArgb(20, 20, 20); }
            else if (durum == "Hazırlanıyor") { e.CellStyle.BackColor = Color.FromArgb(127, 140, 141); e.CellStyle.ForeColor = Color.White; }
        }

        private void DashboardYukle()
        {
            DataTable dt = Db.Query("sp_DashboardOzet");
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            lblKpiSubeDeger.Text = r["AktifSubeSayisi"] == DBNull.Value ? "0" : r["AktifSubeSayisi"].ToString();
            lblKpiDurumDeger.Text = r["DurumSayisi"] == DBNull.Value ? "0" : r["DurumSayisi"].ToString();
            lblKpiToplamDeger.Text = r["ToplamKargoSayisi"] == DBNull.Value ? "0" : r["ToplamKargoSayisi"].ToString();
            lblKpiCiroDeger.Text = r["ToplamCiro"] == DBNull.Value
                ? "0,00 ₺"
                : Convert.ToDecimal(r["ToplamCiro"]).ToString("N2") + " ₺";

            if (r["OrtalamaUcret"] != DBNull.Value)
            {
                decimal ort = Convert.ToDecimal(r["OrtalamaUcret"]);
                lblKpiUcretDeger.Text = ort.ToString("N2") + " ₺";
            }
            else lblKpiUcretDeger.Text = "-";

            if (r["SonGuncelleme"] != DBNull.Value)
                lblKpiGuncellemeDeger.Text = Convert.ToDateTime(r["SonGuncelleme"]).ToString("dd.MM.yyyy HH:mm");
            else
                lblKpiGuncellemeDeger.Text = "-";
        }

        private void LoglariYukle()
        {
            DataTable dt = Db.Query("sp_LogOzeti");
            if (dt.Rows.Count == 0)
            {
                lblLogSerit.Text = "Son log: Kayıt yok.";
                return;
            }

            DataRow r = dt.Rows[0];
            string islem = r["Islem"] == DBNull.Value ? "-" : r["Islem"].ToString();
            string kargoId = r["KargoId"] == DBNull.Value ? "-" : r["KargoId"].ToString();
            string eskiDurum = r["EskiDurum"] == DBNull.Value ? "-" : r["EskiDurum"].ToString();
            string yeniDurum = r["YeniDurum"] == DBNull.Value ? "-" : r["YeniDurum"].ToString();
            string eskiUcret = r["EskiUcret"] == DBNull.Value ? "-" : Convert.ToDecimal(r["EskiUcret"]).ToString("N2") + " ₺";
            string yeniUcret = r["YeniUcret"] == DBNull.Value ? "-" : Convert.ToDecimal(r["YeniUcret"]).ToString("N2") + " ₺";
            string tarih = r["LogTarihi"] == DBNull.Value ? "-" : Convert.ToDateTime(r["LogTarihi"]).ToString("dd.MM.yyyy HH:mm:ss");

            lblLogSerit.Text = string.Format(
                "Son Log #{0} | Kargo:{1} | {2} | Durum: {3} → {4} | Ücret: {5} → {6} | {7}",
                r["LogId"], kargoId, islem, eskiDurum, yeniDurum, eskiUcret, yeniUcret, tarih);

            if (_aktifTablo == AktifTablo.Loglar)
            {
                gridKargolar.DataSource = dt;
                LogGridKolonDuzenle();
            }
        }

        private void LogGridKolonDuzenle()
        {
            if (gridKargolar.Columns.Contains("LogId")) gridKargolar.Columns["LogId"].HeaderText = "Log ID";
            if (gridKargolar.Columns.Contains("KargoId")) gridKargolar.Columns["KargoId"].HeaderText = "Kargo ID";
            if (gridKargolar.Columns.Contains("EskiUcret")) gridKargolar.Columns["EskiUcret"].HeaderText = "Eski Ücret";
            if (gridKargolar.Columns.Contains("YeniUcret")) gridKargolar.Columns["YeniUcret"].HeaderText = "Yeni Ücret";
            if (gridKargolar.Columns.Contains("EskiDurum")) gridKargolar.Columns["EskiDurum"].HeaderText = "Eski Durum";
            if (gridKargolar.Columns.Contains("YeniDurum")) gridKargolar.Columns["YeniDurum"].HeaderText = "Yeni Durum";
            if (gridKargolar.Columns.Contains("Islem")) gridKargolar.Columns["Islem"].HeaderText = "İşlem";
            if (gridKargolar.Columns.Contains("LogTarihi"))
            {
                gridKargolar.Columns["LogTarihi"].HeaderText = "Log Tarihi";
                gridKargolar.Columns["LogTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
            }
        }

        private void KargoEkraniniGoster()
        {
            _aktifTablo = AktifTablo.Kargolar;
            lblGridBaslik.Text = "Kargo Listesi (Şube + Durum JOIN)";
            KargolariYukle(_aktifFiltreSehir);
        }

        private void LogEkraniniGoster()
        {
            _aktifTablo = AktifTablo.Loglar;
            lblGridBaslik.Text = "SP / Log Özeti (sp_LogOzeti - Son 10)";
            LoglariYukle();
            DurumYaz("SP / Log özeti görüntüleniyor.", false);
        }

        private void SehirRaporunuGoster()
        {
            try
            {
                _aktifTablo = AktifTablo.SehirRaporu;
                lblGridBaslik.Text = "Şehir Raporu (vw_SehirOzetRaporu / sp_SehirRaporu)";
                DataTable dt = Db.Query("sp_SehirRaporu");
                gridKargolar.DataSource = dt;
                SehirRaporuKolonDuzenle();
                DurumYaz("Şehir raporu yüklendi.", false);
            }
            catch (Exception ex)
            {
                DurumYaz("Rapor hatası: " + HataMesaji(ex), true);
            }
        }

        private void SehirRaporuKolonDuzenle()
        {
            if (gridKargolar.Columns.Contains("Sehir")) gridKargolar.Columns["Sehir"].HeaderText = "Şehir";
            if (gridKargolar.Columns.Contains("ToplamKargo")) gridKargolar.Columns["ToplamKargo"].HeaderText = "Toplam Kargo";
            if (gridKargolar.Columns.Contains("TeslimEdilen")) gridKargolar.Columns["TeslimEdilen"].HeaderText = "Teslim Edilen";
            if (gridKargolar.Columns.Contains("ToplamCiro"))
            {
                gridKargolar.Columns["ToplamCiro"].HeaderText = "Toplam Ciro (₺)";
                gridKargolar.Columns["ToplamCiro"].DefaultCellStyle.Format = "N2";
            }
            if (gridKargolar.Columns.Contains("OrtalamaUcret"))
            {
                gridKargolar.Columns["OrtalamaUcret"].HeaderText = "Ortalama Ücret (₺)";
                gridKargolar.Columns["OrtalamaUcret"].DefaultCellStyle.Format = "N2";
            }
        }

        private void CmbSehir_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yukleniyor) return;
            string sehir = cmbSehir.SelectedValue == null ? null : cmbSehir.SelectedValue.ToString();
            try
            {
                _aktifFiltreSehir = (sehir == "Tümü") ? null : sehir;
                SubeleriYukle(_aktifFiltreSehir);
                if (_aktifTablo == AktifTablo.Kargolar) KargolariYukle(_aktifFiltreSehir);
                DurumYaz(_aktifFiltreSehir == null ? "Tüm şehirler listeleniyor." : _aktifFiltreSehir + " şehri için filtre uygulandı.", false);
            }
            catch (Exception ex)
            {
                DurumYaz("Filtre hatası: " + HataMesaji(ex), true);
            }
        }

        private void GridKargolar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (_aktifTablo != AktifTablo.Kargolar) return;
            DataGridViewRow row = gridKargolar.Rows[e.RowIndex];
            if (row.Cells["KargoId"].Value == null) return;

            try
            {
                _yukleniyor = true;
                _seciliKargoId = Convert.ToInt32(row.Cells["KargoId"].Value);

                string sehir = row.Cells["Sehir"].Value == null ? "" : row.Cells["Sehir"].Value.ToString();
                int subeId = Convert.ToInt32(row.Cells["SubeId"].Value);
                int durumId = Convert.ToInt32(row.Cells["DurumId"].Value);

                if (_aktifFiltreSehir == null)
                {
                    if (cmbSehir.Items.Count > 0) cmbSehir.SelectedIndex = 0;
                    SubeleriYukle(sehir);
                }
                else
                {
                    cmbSehir.SelectedValue = sehir;
                    SubeleriYukle(_aktifFiltreSehir);
                }

                cmbSube.SelectedValue = subeId;
                if (cmbSube.SelectedIndex < 0 && cmbSube.Items.Count > 0) cmbSube.SelectedIndex = 0;

                cmbDurum.SelectedValue = durumId;
                txtAlici.Text = row.Cells["AliciAd"].Value == null ? "" : row.Cells["AliciAd"].Value.ToString();

                txtUcret.Text = row.Cells["Ucret"].Value == null || row.Cells["Ucret"].Value == DBNull.Value
                    ? ""
                    : Convert.ToDecimal(row.Cells["Ucret"].Value).ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));

                txtDesi.Text = row.Cells["Desi"].Value == null || row.Cells["Desi"].Value == DBNull.Value
                    ? "1,00"
                    : Convert.ToDecimal(row.Cells["Desi"].Value).ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));

                string oncelik = row.Cells["Oncelik"].Value == null || row.Cells["Oncelik"].Value == DBNull.Value
                    ? "Standart"
                    : row.Cells["Oncelik"].Value.ToString();
                cmbOncelik.SelectedItem = oncelik;

                lblSeciliBilgi.Text = "Seçili Kargo: #" + _seciliKargoId + " | " + (row.Cells["TakipNo"].Value ?? "");
                DurumYaz("Kayıt seçildi. Güncelleme veya silme yapabilirsiniz.", false);
            }
            catch (Exception ex)
            {
                DurumYaz("Seçim hatası: " + HataMesaji(ex), true);
            }
            finally
            {
                _yukleniyor = false;
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            if (!FormDogrula(false)) return;
            try
            {
                string takipNo = TakipNoUret();
                decimal ucret = UcretOku();
                decimal desi = DesiOku();
                string oncelik = cmbOncelik.SelectedItem == null ? "Standart" : cmbOncelik.SelectedItem.ToString();

                Db.Execute("sp_KargoEkle",
                    Db.P("@TakipNo", takipNo),
                    Db.P("@SubeId", Convert.ToInt32(cmbSube.SelectedValue)),
                    Db.P("@DurumId", Convert.ToInt32(cmbDurum.SelectedValue)),
                    Db.P("@AliciAd", txtAlici.Text.Trim()),
                    Db.P("@Ucret", ucret),
                    Db.P("@Desi", desi),
                    Db.P("@Oncelik", oncelik));

                KargolariYukle(_aktifFiltreSehir);
                DashboardYukle();
                LoglariYukle();
                FormuTemizle();
                DurumYaz("Kargo eklendi. Takip No: " + takipNo, false);
            }
            catch (Exception ex)
            {
                DurumYaz("Ekleme hatası: " + HataMesaji(ex), true);
            }
        }

        private void BtnGuncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliKargoId.HasValue)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir kargo seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!FormDogrula(true)) return;

            try
            {
                string takipNo = SeciliTakipNo();
                if (string.IsNullOrWhiteSpace(takipNo)) takipNo = TakipNoUret();

                decimal ucret = UcretOku();
                decimal desi = DesiOku();
                string oncelik = cmbOncelik.SelectedItem == null ? "Standart" : cmbOncelik.SelectedItem.ToString();

                Db.Execute("sp_KargoGuncelle",
                    Db.P("@KargoId", _seciliKargoId.Value),
                    Db.P("@TakipNo", takipNo),
                    Db.P("@SubeId", Convert.ToInt32(cmbSube.SelectedValue)),
                    Db.P("@DurumId", Convert.ToInt32(cmbDurum.SelectedValue)),
                    Db.P("@AliciAd", txtAlici.Text.Trim()),
                    Db.P("@Ucret", ucret),
                    Db.P("@Desi", desi),
                    Db.P("@Oncelik", oncelik));

                KargolariYukle(_aktifFiltreSehir);
                DashboardYukle();
                LoglariYukle();
                DurumYaz("Kargo güncellendi. (ID: " + _seciliKargoId.Value + ")", false);
            }
            catch (Exception ex)
            {
                DurumYaz("Güncelleme hatası: " + HataMesaji(ex), true);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (!_seciliKargoId.HasValue)
            {
                MessageBox.Show("Lütfen silmek için listeden bir kargo seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show(
                "Seçili kargo silinsin mi?\n\nKargo ID: " + _seciliKargoId.Value +
                "\nBu işlem geri alınamaz. (Log kaydı korunur.)",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (onay != DialogResult.Yes) return;

            try
            {
                int silinenId = _seciliKargoId.Value;
                Db.Execute("sp_KargoSil", Db.P("@KargoId", silinenId));
                FormuTemizle();
                KargolariYukle(_aktifFiltreSehir);
                DashboardYukle();
                LoglariYukle();
                DurumYaz("Kargo silindi. (ID: " + silinenId + ")", false);
            }
            catch (Exception ex)
            {
                DurumYaz("Silme hatası: " + HataMesaji(ex), true);
            }
        }

        private void FiltreleriSifirla()
        {
            _yukleniyor = true;
            try
            {
                txtArama.Clear();
                if (cmbDurumFiltre.Items.Count > 0) cmbDurumFiltre.SelectedIndex = 0;
            }
            finally { _yukleniyor = false; }

            if (_aktifTablo == AktifTablo.Kargolar) KargolariYukle(_aktifFiltreSehir);
            DurumYaz("Arama ve durum filtreleri sıfırlandı.", false);
        }

        private void BtnCsv_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = gridKargolar.DataSource as DataTable;
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Dışa aktarılacak veri yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "CSV dosyası (*.csv)|*.csv";
                    sfd.FileName = (_aktifTablo == AktifTablo.Kargolar ? "Kargolar" :
                                    _aktifTablo == AktifTablo.Loglar ? "Loglar" : "SehirRaporu") +
                                   "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    var sb = new StringBuilder();
                    foreach (DataColumn col in dt.Columns)
                        sb.Append(CsvCell(col.ColumnName)).Append(',');
                    sb.Length--;
                    sb.AppendLine();

                    foreach (DataRow row in dt.Rows)
                    {
                        foreach (DataColumn col in dt.Columns)
                            sb.Append(CsvCell(row[col] == DBNull.Value ? "" : row[col].ToString())).Append(',');
                        sb.Length--;
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    DurumYaz("CSV dışa aktarıldı: " + sfd.FileName, false);
                }
            }
            catch (Exception ex)
            {
                DurumYaz("CSV hatası: " + HataMesaji(ex), true);
            }
        }

        private string CsvCell(string value)
        {
            string v = value == null ? "" : value.Replace("\r", " ").Replace("\n", " ");
            if (v.Contains(",") || v.Contains("\"") || v.Contains(";"))
                v = "\"" + v.Replace("\"", "\"\"") + "\"";
            return v;
        }
    }
}
