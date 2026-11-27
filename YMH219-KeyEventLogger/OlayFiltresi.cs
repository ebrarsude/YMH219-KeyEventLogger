using System;
using System.Collections.Generic;
using System.Linq;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Günlükte hangi olayların gösterileceğini belirler: zaman aralığı ve olay türleri.
    /// </summary>
    public sealed class OlayFiltresi
    {
        private readonly HashSet<TusOlayTuru> turler;

        public OlayFiltresi(DateTime? baslangic, DateTime? bitis, IEnumerable<TusOlayTuru> turler)
        {
            if (baslangic.HasValue && bitis.HasValue && baslangic.Value > bitis.Value)
                throw new ArgumentException("Başlangıç zamanı bitiş zamanından sonra olamaz.");

            Baslangic = baslangic;
            Bitis = bitis;
            this.turler = new HashSet<TusOlayTuru>(turler);
        }

        /// <summary>Hiçbir şeyi elemeyen filtre.</summary>
        public static OlayFiltresi Tumu()
        {
            return new OlayFiltresi(null, null, (TusOlayTuru[])Enum.GetValues(typeof(TusOlayTuru)));
        }

        public DateTime? Baslangic { get; }

        public DateTime? Bitis { get; }

        public IReadOnlyCollection<TusOlayTuru> Turler
        {
            get { return turler; }
        }

        public bool ZamanSinirliMi
        {
            get { return Baslangic.HasValue || Bitis.HasValue; }
        }

        public bool Uyuyor(TusOlayi olay)
        {
            if (!turler.Contains(olay.Tur))
                return false;
            if (Baslangic.HasValue && olay.Zaman < Baslangic.Value)
                return false;
            if (Bitis.HasValue && olay.Zaman > Bitis.Value)
                return false;
            return true;
        }

        public List<TusOlayi> Uygula(IEnumerable<TusOlayi> olaylar)
        {
            return olaylar.Where(Uyuyor).ToList();
        }

        /// <summary>Filtrenin kısa açıklaması; durum çubuğunda ve kayıt dosyasının başında kullanılır.</summary>
        public string Aciklama()
        {
            string zaman;
            if (!ZamanSinirliMi)
                zaman = "tüm zamanlar";
            else
                zaman = (Baslangic.HasValue ? Baslangic.Value.ToString("dd.MM.yyyy HH:mm:ss") : "en baştan")
                        + " - " + (Bitis.HasValue ? Bitis.Value.ToString("dd.MM.yyyy HH:mm:ss") : "şimdi");

            string turMetni = turler.Count == 3
                ? "tüm olay türleri"
                : string.Join(", ", turler.OrderBy(t => t).Select(TurAdi));

            return zaman + "; " + (turler.Count == 0 ? "hiçbir olay türü" : turMetni);
        }

        private static string TurAdi(TusOlayTuru tur)
        {
            switch (tur)
            {
                case TusOlayTuru.Basildi:
                    return "Basıldı";
                case TusOlayTuru.Birakildi:
                    return "Bırakıldı";
                default:
                    return "Karakter";
            }
        }
    }
}
