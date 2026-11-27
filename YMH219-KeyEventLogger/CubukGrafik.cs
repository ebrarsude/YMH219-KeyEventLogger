using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// En sık kullanılan tuşları yatay çubuklarla gösteren basit grafik kontrolü.
    /// </summary>
    public class CubukGrafik : Control
    {
        private const float EtiketGenisligi = 92f;
        private const float SayiGenisligi = 38f;

        private readonly Font yaziFontu = new Font("Segoe UI", 9f);
        private readonly Font kalinFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        private List<KeyValuePair<string, int>> veriler = new List<KeyValuePair<string, int>>();

        public CubukGrafik()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        /// <summary>Gösterilecek tuşları ve sayılarını verir; grafik yeniden çizilir.</summary>
        public void Guncelle(IEnumerable<KeyValuePair<string, int>> yeniVeriler)
        {
            veriler = yeniVeriler.ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush arkaPlan = new SolidBrush(BackColor))
                g.FillRectangle(arkaPlan, ClientRectangle);

            if (veriler.Count == 0)
            {
                using (StringFormat orta = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (SolidBrush gri = new SolidBrush(Color.FromArgb(144, 164, 174)))
                    g.DrawString("Henüz tuş basışı yok", yaziFontu, gri, ClientRectangle, orta);
                return;
            }

            int enBuyuk = veriler.Max(v => v.Value);
            float satirYuksekligi = Math.Min(24f, Height / (float)Math.Max(veriler.Count, 4));
            float cubukAlani = Math.Max(10f, Width - EtiketGenisligi - SayiGenisligi - 6f);

            using (StringFormat solaYasli = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            using (SolidBrush yazi = new SolidBrush(Color.FromArgb(55, 71, 79)))
            {
                for (int i = 0; i < veriler.Count; i++)
                {
                    float y = i * satirYuksekligi;
                    RectangleF etiket = new RectangleF(0, y, EtiketGenisligi, satirYuksekligi);
                    g.DrawString(veriler[i].Key, yaziFontu, yazi, etiket, solaYasli);

                    float uzunluk = Math.Max(3f, cubukAlani * veriler[i].Value / enBuyuk);
                    RectangleF cubuk = new RectangleF(EtiketGenisligi, y + 4, uzunluk, satirYuksekligi - 8);
                    using (LinearGradientBrush dolgu = new LinearGradientBrush(new RectangleF(cubuk.X, cubuk.Y, cubukAlani, cubuk.Height),
                               Color.FromArgb(92, 107, 192), Color.FromArgb(57, 73, 171), LinearGradientMode.Horizontal))
                        g.FillRectangle(dolgu, cubuk);

                    RectangleF sayi = new RectangleF(cubuk.Right + 6, y, SayiGenisligi, satirYuksekligi);
                    g.DrawString(veriler[i].Value.ToString(), kalinFont, yazi, sayi, solaYasli);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                yaziFontu.Dispose();
                kalinFont.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
