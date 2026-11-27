using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Windows Forms'un Keys değerlerini ve KeyPress karakterlerini okunabilir Türkçe adlara çevirir,
    /// klavye olay bilgisinden TusOlayi nesnesi oluşturur.
    /// </summary>
    public static class TusAdlari
    {
        private static readonly Dictionary<Keys, string> OzelAdlar = new Dictionary<Keys, string>
        {
            { Keys.Space, "Boşluk" },
            { Keys.Enter, "Enter" },
            { Keys.Back, "Geri Silme" },
            { Keys.Delete, "Delete" },
            { Keys.Tab, "Tab" },
            { Keys.Escape, "Esc" },
            { Keys.ShiftKey, "Shift" },
            { Keys.LShiftKey, "Sol Shift" },
            { Keys.RShiftKey, "Sağ Shift" },
            { Keys.ControlKey, "Ctrl" },
            { Keys.LControlKey, "Sol Ctrl" },
            { Keys.RControlKey, "Sağ Ctrl" },
            { Keys.Menu, "Alt" },
            { Keys.LMenu, "Sol Alt" },
            { Keys.RMenu, "Sağ Alt" },
            { Keys.Capital, "Caps Lock" },
            { Keys.NumLock, "Num Lock" },
            { Keys.Scroll, "Scroll Lock" },
            { Keys.Left, "Sol Ok" },
            { Keys.Right, "Sağ Ok" },
            { Keys.Up, "Yukarı Ok" },
            { Keys.Down, "Aşağı Ok" },
            { Keys.Home, "Home" },
            { Keys.End, "End" },
            { Keys.PageUp, "Page Up" },
            { Keys.PageDown, "Page Down" },
            { Keys.Insert, "Insert" },
            { Keys.LWin, "Sol Windows" },
            { Keys.RWin, "Sağ Windows" },
            { Keys.Apps, "Menü Tuşu" },
            { Keys.PrintScreen, "Print Screen" },
            { Keys.Pause, "Pause" },
            { Keys.Multiply, "Num *" },
            { Keys.Add, "Num +" },
            { Keys.Subtract, "Num -" },
            { Keys.Divide, "Num /" },
            { Keys.Decimal, "Num ," }
        };

        /// <summary>Bir tuşun okunabilir adı. Değiştirici bitleri (Ctrl, Shift, Alt) yok sayılır.</summary>
        public static string Ad(Keys tus)
        {
            Keys kod = tus & Keys.KeyCode;

            if (OzelAdlar.TryGetValue(kod, out string? ad))
                return ad;

            if (kod >= Keys.D0 && kod <= Keys.D9)
                return ((int)(kod - Keys.D0)).ToString();

            if (kod >= Keys.NumPad0 && kod <= Keys.NumPad9)
                return "Num " + (int)(kod - Keys.NumPad0);

            // A-Z ve F1-F24 adlarıyla aynı kalır; Türkçe klavyedeki ğ, ü, ş gibi tuşlar "Oem" adıyla gelir,
            // bu tuşların karakteri ayrıca KeyPress olayında kaydedilir.
            return kod.ToString();
        }

        /// <summary>KeyPress ile gelen karakterin okunabilir hâli.</summary>
        public static string KarakterAdi(char karakter)
        {
            switch (karakter)
            {
                case ' ':
                    return "' ' (boşluk)";
                case '\r':
                    return "Enter";
                case '\b':
                    return "Geri Silme";
                case '\t':
                    return "Tab";
                case '\u001b':
                    return "Esc";
                default:
                    return char.IsControl(karakter)
                        ? "Kontrol karakteri (" + (int)karakter + ")"
                        : "'" + karakter + "'";
            }
        }

        /// <summary>Olay sırasında basılı olan değiştirici tuşlar. Tuşun kendisi değiştiriciyse tekrar yazılmaz.</summary>
        public static string Degistiriciler(Keys degistiriciler, Keys tus)
        {
            Keys kod = tus & Keys.KeyCode;
            List<string> parcalar = new List<string>();

            if ((degistiriciler & Keys.Control) != 0 && !CtrlTusuMu(kod))
                parcalar.Add("Ctrl");
            if ((degistiriciler & Keys.Shift) != 0 && !ShiftTusuMu(kod))
                parcalar.Add("Shift");
            if ((degistiriciler & Keys.Alt) != 0 && !AltTusuMu(kod))
                parcalar.Add("Alt");

            return string.Join("+", parcalar);
        }

        /// <summary>KeyDown veya KeyUp bilgisinden bir olay kaydı oluşturur.</summary>
        public static TusOlayi TusOlayiOlustur(DateTime zaman, TusOlayTuru tur, KeyEventArgs e)
        {
            return new TusOlayi(zaman, tur, Ad(e.KeyCode), Degistiriciler(e.Modifiers, e.KeyCode));
        }

        /// <summary>KeyPress bilgisinden bir olay kaydı oluşturur.</summary>
        public static TusOlayi KarakterOlayiOlustur(DateTime zaman, char karakter)
        {
            return new TusOlayi(zaman, TusOlayTuru.Karakter, KarakterAdi(karakter), "");
        }

        private static bool CtrlTusuMu(Keys kod)
        {
            return kod == Keys.ControlKey || kod == Keys.LControlKey || kod == Keys.RControlKey;
        }

        private static bool ShiftTusuMu(Keys kod)
        {
            return kod == Keys.ShiftKey || kod == Keys.LShiftKey || kod == Keys.RShiftKey;
        }

        private static bool AltTusuMu(Keys kod)
        {
            return kod == Keys.Menu || kod == Keys.LMenu || kod == Keys.RMenu;
        }
    }
}
