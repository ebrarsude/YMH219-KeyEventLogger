using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    /// <summary>Kayıt göstergesi lambasının durumları.</summary>
    public enum LambaDurumu
    {
        /// <summary>Kayıt kapalı: gri.</summary>
        Kapali,

        /// <summary>Kayıt açık ve pencere odakta: yanıp sönen kırmızı.</summary>
        Kayitta,

        /// <summary>Kayıt açık ama pencere odakta değil, tuş yakalanmıyor: turuncu.</summary>
        Beklemede
    }

    /// <summary>
    /// Kayıt durumunu renkli, yuvarlak bir lamba olarak gösteren kontrol. Kayıt sırasında yanıp söner.
    /// </summary>
    public class DurumLambasi : Control
    {
        private readonly System.Windows.Forms.Timer yanipSonmeZamanlayicisi = new System.Windows.Forms.Timer();
        private LambaDurumu durum = LambaDurumu.Kapali;
        private bool parlak = true;

        public DurumLambasi()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            yanipSonmeZamanlayicisi.Interval = 500;
            yanipSonmeZamanlayicisi.Tick += YanipSonmeZamanlayicisi_Tick;
        }

        public LambaDurumu Durum
        {
            get { return durum; }
        }

        public void DurumuAyarla(LambaDurumu yeniDurum)
        {
            durum = yeniDurum;
            parlak = true;
            yanipSonmeZamanlayicisi.Enabled = yeniDurum == LambaDurumu.Kayitta;
            Invalidate();
        }

        private void YanipSonmeZamanlayicisi_Tick(object? sender, EventArgs e)
        {
            parlak = !parlak;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color renk;
            switch (durum)
            {
                case LambaDurumu.Kayitta:
                    renk = parlak ? Color.FromArgb(244, 67, 54) : Color.FromArgb(110, 35, 35);
                    break;
                case LambaDurumu.Beklemede:
                    renk = Color.FromArgb(255, 179, 0);
                    break;
                default:
                    renk = Color.FromArgb(120, 144, 156);
                    break;
            }

            float cap = Math.Min(Width, Height) - 4;
            RectangleF daire = new RectangleF((Width - cap) / 2f, (Height - cap) / 2f, cap, cap);

            using (SolidBrush dolgu = new SolidBrush(renk))
            using (Pen kenar = new Pen(Color.FromArgb(160, 255, 255, 255), 2f))
            using (SolidBrush parilti = new SolidBrush(Color.FromArgb(110, 255, 255, 255)))
            {
                g.FillEllipse(dolgu, daire);
                g.DrawEllipse(kenar, daire);
                g.FillEllipse(parilti, daire.X + cap * 0.22f, daire.Y + cap * 0.15f, cap * 0.32f, cap * 0.22f);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                yanipSonmeZamanlayicisi.Dispose();

            base.Dispose(disposing);
        }
    }
}
