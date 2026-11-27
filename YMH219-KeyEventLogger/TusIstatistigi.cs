using System;
using System.Collections.Generic;
using System.Linq;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Olaylardan istatistik çıkarır: toplam tuş basışı, farklı tuş sayısı, üretilen karakter sayısı
    /// ve en sık kullanılan tuşlar. Yalnızca "Basıldı" olayları tuş sayımına girer.
    /// </summary>
    public class TusIstatistigi
    {
        private readonly Dictionary<string, int> tusSayilari = new Dictionary<string, int>();

        public int ToplamBasim { get; private set; }

        public int KarakterSayisi { get; private set; }

        public int FarkliTusSayisi
        {
            get { return tusSayilari.Count; }
        }

        public static TusIstatistigi Hesapla(IEnumerable<TusOlayi> olaylar)
        {
            TusIstatistigi istatistik = new TusIstatistigi();
            foreach (TusOlayi olay in olaylar)
                istatistik.Ekle(olay);
            return istatistik;
        }

        public void Ekle(TusOlayi olay)
        {
            if (olay.Tur == TusOlayTuru.Basildi)
            {
                ToplamBasim++;
                tusSayilari.TryGetValue(olay.TusAdi, out int sayi);
                tusSayilari[olay.TusAdi] = sayi + 1;
            }
            else if (olay.Tur == TusOlayTuru.Karakter)
            {
                KarakterSayisi++;
            }
        }

        public void Sifirla()
        {
            tusSayilari.Clear();
            ToplamBasim = 0;
            KarakterSayisi = 0;
        }

        /// <summary>En çok basılan tuşlar; eşit sayıda basılanlar ada göre sıralanır.</summary>
        public List<KeyValuePair<string, int>> EnSikKullanilanlar(int adet)
        {
            return tusSayilari
                .OrderByDescending(p => p.Value)
                .ThenBy(p => p.Key, StringComparer.CurrentCulture)
                .Take(adet)
                .ToList();
        }
    }
}
