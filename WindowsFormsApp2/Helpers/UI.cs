using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WindowsFormsApp2.Helpers
{
    /// <summary>Small helpers shared by all forms (messages, grid style, logo). The layout of each form is in its .Designer.cs.</summary>
    public static class UI
    {
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color Surface = Color.FromArgb(243, 246, 251);

        // ---------- messages ----------
        public static void Info(string message)
        {
            MessageBox.Show(message, "University Clubs", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Error(string message)
        {
            MessageBox.Show(message, "University Clubs", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "University Clubs", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>Controllers return null on success or an error text. Shows the error and returns false.</summary>
        public static bool Ok(string error)
        {
            if (error == null) return true;
            Error(error);
            return false;
        }

        // ---------- data grids ----------
        /// <summary>Header colours + hides the technical "Id" column. Call once after InitializeComponent().</summary>
        public static void StyleGrid(DataGridView g)
        {
            g.ColumnHeadersHeight = 34;
            g.ColumnHeadersDefaultCellStyle.BackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primary;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor = Surface;
            g.DataBindingComplete += delegate
            {
                if (g.Columns.Contains("Id")) g.Columns["Id"].Visible = false;
            };
        }

        /// <summary>Returns the value of the hidden "Id" column of the selected row (0 and a message if none).</summary>
        public static int Selected(DataGridView g)
        {
            int id = SelectedOrZero(g);
            if (id == 0) Error("Please select a row first.");
            return id;
        }

        public static int SelectedOrZero(DataGridView g)
        {
            if (g.CurrentRow == null || !g.Columns.Contains("Id")) return 0;
            object v = g.CurrentRow.Cells["Id"].Value;
            if (v == null || v == DBNull.Value) return 0;
            return Convert.ToInt32(v);
        }

        public static string SelectedText(DataGridView g, string column)
        {
            if (g.CurrentRow == null || !g.Columns.Contains(column)) return null;
            object v = g.CurrentRow.Cells[column].Value;
            return (v == null || v == DBNull.Value) ? null : Convert.ToString(v);
        }

        // ---------- logo: the real logo image, embedded in Helpers/LogoData.cs ----------
        static readonly System.Collections.Generic.Dictionary<string, Image> logoCache = new System.Collections.Generic.Dictionary<string, Image>();

        public static void DrawLogoImage(Graphics g, Size size, string fileName, bool inverted)
        {
            Image img;
            if (!logoCache.TryGetValue(fileName, out img))
            {
                try { img = LogoData.Load(fileName == "logo_header.png" ? LogoData.Header : LogoData.Login); }
                catch { img = null; }
                logoCache[fileName] = img;
            }
            if (img == null) { DrawLogo(g, size, inverted); return; }
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.DrawImage(img, new Rectangle(0, 0, size.Width, size.Height));
        }

        // ---------- logo (drawn by code, used when the image is missing) ----------
        public static void DrawLogo(Graphics g, Size size, bool inverted)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            Color fill = inverted ? Color.White : Primary;
            Color text = inverted ? Primary : Color.White;
            using (var b = new SolidBrush(fill))
                g.FillEllipse(b, 1, 1, size.Width - 3, size.Height - 3);
            using (var f = new Font("Segoe UI", size.Height / 3.2f, FontStyle.Bold))
            using (var tb = new SolidBrush(text))
            {
                var sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("UC", f, tb, new RectangleF(0, 0, size.Width, size.Height), sf);
            }
        }
    }
}
