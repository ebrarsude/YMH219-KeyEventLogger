using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Olayları ve özet istatistiği düz metin (.txt) dosyasına yazar.
    /// </summary>
    public static class MetinRaporu
    {
        /// <summary>
        /// Dosyayı oluşturur (varsa üzerine yazar). Yazılamazsa IOException veya
        /// UnauthorizedAccessException fırlatır.
        /// </summary>
        public static void Yaz(string dosyaYolu, IReadOnlyList<TusOlayi> olaylar,
                               TusIstatistigi istatistik, string filtreAciklamasi)
        {
            using (StreamWriter yazici = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true)))
            {
                yazici.WriteLine("YMH219 Key Event Logger - Tuş Olayı Kayıtları");
                yazici.WriteLine("Oluşturulma : " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                yazici.WriteLine("Filtre      : " + filtreAciklamasi);
                yazici.WriteLine("Olay sayısı : " + olaylar.Count);
                yazici.WriteLine("Tuş basışı  : " + istatistik.ToplamBasim
                                 + " (farklı tuş: " + istatistik.FarkliTusSayisi
                                 + ", karakter: " + istatistik.KarakterSayisi + ")");

                List<KeyValuePair<string, int>> enSik = istatistik.EnSikKullanilanlar(5);
                if (enSik.Count > 0)
                {
                    List<string> parcalar = new List<string>();
                    foreach (KeyValuePair<string, int> tus in enSik)
                        parcalar.Add(tus.Key + " (" + tus.Value + ")");
                    yazici.WriteLine("En sık      : " + string.Join(", ", parcalar));
                }

                yazici.WriteLine(new string('-', 60));

                foreach (TusOlayi olay in olaylar)
                    yazici.WriteLine(olay.SatirMetni());
            }
        }

        /// <summary>Kaydetme penceresi için önerilen dosya adı, ör. tus-kayitlari_2026-11-27_1430.txt</summary>
        public static string DosyaAdiOner(DateTime zaman)
        {
            return "tus-kayitlari_" + zaman.ToString("yyyy-MM-dd_HHmm") + ".txt";
        }
    }
}
