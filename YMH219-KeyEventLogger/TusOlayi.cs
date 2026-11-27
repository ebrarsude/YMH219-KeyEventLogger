using System;

namespace YMH219_KeyEventLogger
{
    /// <summary>Kaydedilen klavye olayının türü.</summary>
    public enum TusOlayTuru
    {
        /// <summary>KeyDown: tuşa basıldı.</summary>
        Basildi,

        /// <summary>KeyUp: tuş bırakıldı.</summary>
        Birakildi,

        /// <summary>KeyPress: bir karakter üretildi.</summary>
        Karakter
    }

    /// <summary>
    /// Tek bir klavye olayının kaydı: ne zaman, hangi tuş, hangi olay ve hangi değiştirici tuşlarla.
    /// Nesne oluşturulduktan sonra değişmez.
    /// </summary>
    public sealed class TusOlayi
    {
        public TusOlayi(DateTime zaman, TusOlayTuru tur, string tusAdi, string degistiriciler)
        {
            Zaman = zaman;
            Tur = tur;
            TusAdi = tusAdi;
            Degistiriciler = degistiriciler;
        }

        public DateTime Zaman { get; }

        public TusOlayTuru Tur { get; }

        /// <summary>Tuşun ya da karakterin okunabilir adı (ör. "A", "Boşluk", "'ş'").</summary>
        public string TusAdi { get; }

        /// <summary>Olay sırasında basılı olan Ctrl/Shift/Alt tuşları (ör. "Ctrl+Shift"); yoksa boş metin.</summary>
        public string Degistiriciler { get; }

        public string TurAdi
        {
            get
            {
                switch (Tur)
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

        public string ZamanMetni
        {
            get { return Zaman.ToString("HH:mm:ss.fff"); }
        }

        /// <summary>Olayın dosyaya yazılan tek satırlık hâli.</summary>
        public string SatirMetni()
        {
            string satir = ZamanMetni + "  " + TurAdi.PadRight(10) + TusAdi;
            if (Degistiriciler.Length > 0)
                satir += "  [" + Degistiriciler + "]";
            return satir;
        }

        public override string ToString()
        {
            return SatirMetni();
        }
    }
}
