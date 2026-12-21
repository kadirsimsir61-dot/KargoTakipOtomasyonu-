using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KargoTakip
{
    internal static class Tema
    {
        // Koyu lacivert / turuncu palet
        public static readonly Color ArkaPlan = Color.FromArgb(13, 27, 42);
        public static readonly Color Panel = Color.FromArgb(27, 38, 59);
        public static readonly Color PanelAcik = Color.FromArgb(40, 56, 84);
        public static readonly Color Kart = Color.FromArgb(30, 45, 68);
        public static readonly Color Vurgu = Color.FromArgb(242, 140, 40);     // turuncu
        public static readonly Color VurguKoyu = Color.FromArgb(214, 110, 20);
        public static readonly Color Yazi = Color.FromArgb(236, 240, 245);
        public static readonly Color YaziSoluk = Color.FromArgb(170, 182, 198);
        public static readonly Color Basarili = Color.FromArgb(46, 204, 113);
        public static readonly Color Hata = Color.FromArgb(231, 76, 60);
        public static readonly Color Kenarlik = Color.FromArgb(55, 75, 105);

        public static readonly Font BaslikFont = new Font("Segoe UI", 15F, FontStyle.Bold);
        public static readonly Font AltBaslikFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font NormalFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font KucukFont = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        public static readonly Font KpiDegerFont = new Font("Segoe UI", 20F, FontStyle.Bold);
        public static readonly Font KpiBaslikFont = new Font("Segoe UI", 9F, FontStyle.Regular);

        public static void FormAyarla(Form form)
        {
            form.BackColor = ArkaPlan;
            form.ForeColor = Yazi;
            form.Font = NormalFont;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimumSize = new Size(1280, 760);
        }

        public static void PanelAyarla(Panel panel, Color? renk = null)
        {
            panel.BackColor = renk ?? Panel;
            panel.ForeColor = Yazi;
        }

        public static void LabelAyarla(Label lbl, bool baslik = false, bool soluk = false)
        {
            lbl.ForeColor = soluk ? YaziSoluk : Yazi;
            lbl.Font = baslik ? AltBaslikFont : NormalFont;
            lbl.BackColor = Color.Transparent;
        }

        public static void ButtonAyarla(Button btn, bool birincil = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = birincil ? Vurgu : PanelAcik;
            btn.ForeColor = birincil ? Color.FromArgb(20, 20, 20) : Yazi;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Height = 36;
            btn.FlatAppearance.MouseOverBackColor = birincil ? VurguKoyu : Color.FromArgb(55, 75, 110);
        }

        public static void MenuButtonAyarla(Button btn, bool aktif = false)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = aktif ? Vurgu : Color.Transparent;
            btn.ForeColor = aktif ? Color.FromArgb(20, 20, 20) : Yazi;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Height = 44;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(16, 0, 0, 0);
            btn.FlatAppearance.MouseOverBackColor = aktif ? VurguKoyu : PanelAcik;
        }

        public static void TextBoxAyarla(TextBox txt)
        {
            txt.BackColor = Color.FromArgb(20, 33, 52);
            txt.ForeColor = Yazi;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = NormalFont;
        }

        public static void ComboBoxAyarla(ComboBox cmb)
        {
            cmb.BackColor = Color.FromArgb(20, 33, 52);
            cmb.ForeColor = Yazi;
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.Font = NormalFont;
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public static void GridAyarla(DataGridView grid)
        {
            grid.BackgroundColor = Panel;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Kenarlik;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoGenerateColumns = true;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 33, 52);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Vurgu;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(20, 33, 52);
            grid.ColumnHeadersHeight = 38;

            grid.DefaultCellStyle.BackColor = Panel;
            grid.DefaultCellStyle.ForeColor = Yazi;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(242, 140, 40);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 20, 20);
            grid.DefaultCellStyle.Font = NormalFont;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(24, 36, 56);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Yazi;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(242, 140, 40);
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(20, 20, 20);
            grid.RowTemplate.Height = 32;
            grid.ColumnHeadersHeight = 36;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        }

        /* Grid sütunlarını orantılı genişlik ve okunabilir hizalama ile ayarlar. */
        public static void KolonAyarla(DataGridViewColumn col, string baslik, float fillWeight, int minWidth, bool sagHizali = false)
        {
            if (col == null) return;

            col.HeaderText = baslik;
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            col.FillWeight = fillWeight;
            col.MinimumWidth = minWidth;

            if (sagHizali)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Padding = new Padding(0, 0, 12, 0);
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.HeaderCell.Style.Padding = new Padding(0, 0, 12, 0);
            }
            else
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
        }

        public static void KartBoya(Panel panel)
        {
            panel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Kenarlik, 1))
                {
                    var rect = panel.ClientRectangle;
                    rect.Width -= 1;
                    rect.Height -= 1;
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };
        }
    }
}
