using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace KargoTakip
{
    public partial class MainForm
    {
        private bool FormDogrula(bool guncelleme)
        {
            if (cmbSube.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir şube seçin.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbSube.Focus();
                return false;
            }
            if (cmbDurum.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir durum seçin.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDurum.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAlici.Text))
            {
                MessageBox.Show("Alıcı adı boş olamaz.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAlici.Focus();
                return false;
            }

            decimal ucret;
            if (!decimal.TryParse(txtUcret.Text.Trim(), NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out ucret) &&
                !decimal.TryParse(txtUcret.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out ucret))
            {
                MessageBox.Show("Ücret geçerli bir sayı olmalıdır. Örn: 125,50", "Doğrulama",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUcret.Focus();
                return false;
            }
            if (ucret <= 0)
            {
                MessageBox.Show("Ücret 0'dan büyük olmalıdır.", "Doğrulama",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUcret.Focus();
                return false;
            }

            if (guncelleme && !_seciliKargoId.HasValue)
            {
                MessageBox.Show("Güncelleme için listeden bir kayıt seçin.", "Doğrulama",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private decimal UcretOku()
        {
            decimal ucret;
            if (decimal.TryParse(txtUcret.Text.Trim(), NumberStyles.Number, CultureInfo.GetCultureInfo("tr-TR"), out ucret))
                return ucret;
            return decimal.Parse(txtUcret.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture);
        }

        private string AktifSehirFiltresi()
        {
            if (cmbSehir.SelectedValue == null) return null;
            string sehir = cmbSehir.SelectedValue.ToString();
            return sehir == "Tümü" ? null : sehir;
        }

        private void FormuTemizle()
        {
            _seciliKargoId = null;
            txtAlici.Clear();
            txtUcret.Clear();
            if (cmbDurum.Items.Count > 0) cmbDurum.SelectedIndex = 0;
            if (cmbSube.Items.Count > 0) cmbSube.SelectedIndex = 0;
            lblSeciliBilgi.Text = "Seçili Kargo: yok";
            gridKargolar.ClearSelection();
        }

        private void SatirSec(int kargoId)
        {
            foreach (DataGridViewRow row in gridKargolar.Rows)
            {
                if (row.Cells["KargoId"].Value != null && Convert.ToInt32(row.Cells["KargoId"].Value) == kargoId)
                {
                    row.Selected = true;
                    gridKargolar.CurrentCell = row.Cells[GetFirstVisibleColumnIndex()];
                    if (row.Index >= 0)
                        gridKargolar.FirstDisplayedScrollingRowIndex = row.Index;
                    return;
                }
            }
        }

        private int GetFirstVisibleColumnIndex()
        {
            foreach (DataGridViewColumn col in gridKargolar.Columns)
            {
                if (col.Visible) return col.Index;
            }
            return 0;
        }

        private string SeciliTakipNo()
        {
            if (gridKargolar.CurrentRow == null) return null;
            object val = gridKargolar.CurrentRow.Cells["TakipNo"].Value;
            return val == null ? null : val.ToString();
        }

        private string TakipNoUret()
        {
            // Basit ve benzersiz takip no: KT-YYYYMMDD-HHmmss-fff
            return "KT-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
        }

        private void DurumYaz(string mesaj, bool hata)
        {
            lblDurum.Text = mesaj;
            lblDurum.ForeColor = hata ? Tema.Hata : Tema.Basarili;
        }

        private string HataMesaji(Exception ex)
        {
            if (ex == null) return "Bilinmeyen hata.";

            // SQL hata numarasına göre kullanıcı dostu mesajlar
            var sqlEx = ex as System.Data.SqlClient.SqlException;
            if (sqlEx != null)
            {
                // 50001 trigger THROW
                foreach (System.Data.SqlClient.SqlError err in sqlEx.Errors)
                {
                    if (err.Number == 50001)
                        return "Ücret 0 veya negatif olamaz. İşlem geri alındı. (Trigger: trg_Kargolar_Kontrol)";
                    if (err.Number == 2627 || err.Number == 2601)
                        return "Bu takip numarası zaten mevcut. Lütfen farklı bir kayıt deneyin. (UNIQUE ihlali)";
                    if (err.Number == 547)
                        return "İlişkili kayıt hatası: Seçilen şube/durum geçersiz veya ilişkili kayıt var. (FK ihlali)";
                    if (err.Number == 50010)
                        return "Güncellenecek kargo bulunamadı. Listeyi yenileyin.";
                    if (err.Number == 50011)
                        return "Silinecek kargo bulunamadı. Listeyi yenileyin.";
                }
                return "Veritabanı hatası: " + sqlEx.Message;
            }

            return ex.Message;
        }

        private void MenuAktifEt(Button aktif)
        {
            Tema.MenuButtonAyarla(btnMenuKargo, aktif == btnMenuKargo);
            Tema.MenuButtonAyarla(btnMenuLog, aktif == btnMenuLog);
            Tema.MenuButtonAyarla(btnMenuYenile, aktif == btnMenuYenile);
        }
    }
}
