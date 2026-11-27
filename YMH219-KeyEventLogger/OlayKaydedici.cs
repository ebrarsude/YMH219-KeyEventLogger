using System;
using System.Collections.Generic;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Kayıt oturumunu yönetir: kaydın açık/kapalı durumu, kaydedilen olayların listesi ve
    /// listenin dosyaya kaydedilip kaydedilmediği bilgisi.
    /// </summary>
    public class OlayKaydedici
    {
        private readonly List<TusOlayi> olaylar = new List<TusOlayi>();

        public event EventHandler<TusOlayi>? OlayEklendi;

        public event EventHandler? DurumDegisti;

        public event EventHandler? Temizlendi;

        public bool KayitAcik { get; private set; }

        /// <summary>Açık olan kaydın başladığı zaman; kayıt kapalıysa null.</summary>
        public DateTime? KayitBaslangici { get; private set; }

        public IReadOnlyList<TusOlayi> Olaylar
        {
            get { return olaylar; }
        }

        /// <summary>Son dosyaya kaydetmeden sonra yeni olay eklendi mi?</summary>
        public bool KaydedilmemisOlayVar { get; private set; }

        public void Baslat()
        {
            if (KayitAcik)
                return;

            KayitAcik = true;
            KayitBaslangici = DateTime.Now;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        public void Durdur()
        {
            if (!KayitAcik)
                return;

            KayitAcik = false;
            KayitBaslangici = null;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Kayıt açıksa olayı listeye ekler ve true döner; kapalıysa olayı yok sayar.</summary>
        public bool Ekle(TusOlayi olay)
        {
            if (!KayitAcik)
                return false;

            olaylar.Add(olay);
            KaydedilmemisOlayVar = true;
            OlayEklendi?.Invoke(this, olay);
            return true;
        }

        public void Temizle()
        {
            olaylar.Clear();
            KaydedilmemisOlayVar = false;
            Temizlendi?.Invoke(this, EventArgs.Empty);
        }

        public void KaydedildiOlarakIsaretle()
        {
            KaydedilmemisOlayVar = false;
        }
    }
}
