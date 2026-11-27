using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    /// <summary>
    /// Ana pencere. Form.KeyPreview açık olduğu için bu pencere odaktayken basılan her tuş önce
    /// formun KeyDown, KeyPress ve KeyUp olaylarına gelir. Pencere odakta değilken hiçbir tuş yakalanmaz:
    /// uygulama sistem genelinde klavye kancası (global hook) kullanmaz, arka planda çalışmaz.
    /// </summary>
    public partial class KayitFormu : Form
    {
        private const int GrafikteGosterilecekTus = 5;

        private static readonly Color KapaliRenk = Color.FromArgb(38, 50, 56);
        private static readonly Color KayitRengi = Color.FromArgb(92, 22, 22);
        private static readonly Color BeklemeRengi = Color.FromArgb(78, 58, 18);

        private readonly OlayKaydedici kaydedici = new OlayKaydedici();
        private TusIstatistigi gorunenIstatistik = new TusIstatistigi();

        // Uygulanan zaman filtresi (null: sınır yok)
        private DateTime? filtreBaslangici;
        private DateTime? filtreBitisi;

        private bool pencereOdakta = true;

        /// <summary>Günlükte şu an görünen (filtreye uyan) olay sayısı.</summary>
        private int gorunenOlaySayisi;

        private readonly Font kalinGunlukFontu;

        public KayitFormu()
        {
            InitializeComponent();

            kalinGunlukFontu = new Font(rtbGunluk.Font, FontStyle.Bold);

            kaydedici.OlayEklendi += Kaydedici_OlayEklendi;
            kaydedici.DurumDegisti += Kaydedici_DurumDegisti;
            kaydedici.Temizlendi += Kaydedici_Temizlendi;

            cmbZamanAraligi.Items.AddRange(new object[]
            {
                "Tüm kayıtlar", "Son 1 dakika", "Son 5 dakika", "Son 15 dakika", "Son 1 saat", "Özel aralık"
            });
        }

        private void KayitFormu_Load(object sender, EventArgs e)
        {
            cmbZamanAraligi.SelectedIndex = 0;
            dtpBaslangic.Value = DateTime.Now;
            dtpBitis.Value = DateTime.Now;

            ArayuzuGuncelle();
            IstatistigiGoster();
            OlaySayisiniGoster();
        }

        // ------------------------------------------------------------------
        //  Klavye olayları (yalnızca bu pencere odaktayken gelir)
        // ------------------------------------------------------------------

        private void KayitFormu_KeyDown(object sender, KeyEventArgs e)
        {
            kaydedici.Ekle(TusAdlari.TusOlayiOlustur(DateTime.Now, TusOlayTuru.Basildi, e));
        }

        private void KayitFormu_KeyUp(object sender, KeyEventArgs e)
        {
            kaydedici.Ekle(TusAdlari.TusOlayiOlustur(DateTime.Now, TusOlayTuru.Birakildi, e));
        }

        private void KayitFormu_KeyPress(object sender, KeyPressEventArgs e)
        {
            kaydedici.Ekle(TusAdlari.KarakterOlayiOlustur(DateTime.Now, e.KeyChar));
        }

        private void KayitFormu_Activated(object sender, EventArgs e)
        {
            pencereOdakta = true;
            ArayuzuGuncelle();
        }

        private void KayitFormu_Deactivate(object sender, EventArgs e)
        {
            // Başka bir pencereye geçildi: Windows tuşları artık bu uygulamaya göndermez.
            pencereOdakta = false;
            ArayuzuGuncelle();
        }

        // ------------------------------------------------------------------
        //  Kaydedicinin olayları
        // ------------------------------------------------------------------

        private void Kaydedici_OlayEklendi(object? sender, TusOlayi olay)
        {
            if (AktifFiltre().Uyuyor(olay))
            {
                GunlugeYaz(olay);
                gorunenOlaySayisi++;
                gorunenIstatistik.Ekle(olay);
                IstatistigiGoster();
            }

            OlaySayisiniGoster();
        }

        private void Kaydedici_DurumDegisti(object? sender, EventArgs e)
        {
            ArayuzuGuncelle();

            if (kaydedici.KayitAcik)
            {
                DurumYaz("Kayıt başladı. Deneme alanına yazabilirsiniz.");
            }
            else
            {
                DurumYaz("Kayıt durduruldu. Toplam " + kaydedici.Olaylar.Count + " olay var.");

                // Özel aralık seçilirse varsayılan olarak ilk ve son olayın zamanı gelsin.
                if (kaydedici.Olaylar.Count > 0)
                {
                    dtpBaslangic.Value = kaydedici.Olaylar[0].Zaman.AddSeconds(-1);
                    dtpBitis.Value = kaydedici.Olaylar[kaydedici.Olaylar.Count - 1].Zaman.AddSeconds(1);
                }
            }
        }

        private void Kaydedici_Temizlendi(object? sender, EventArgs e)
        {
            GunluguYenidenOlustur();
            DurumYaz("Kayıtlar temizlendi.");
        }

        // ------------------------------------------------------------------
        //  Düğmeler
        // ------------------------------------------------------------------

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            // Yeni kayıt sırasında bütün olaylar görünsün.
            if (filtreBaslangici.HasValue || filtreBitisi.HasValue)
            {
                cmbZamanAraligi.SelectedIndex = 0;
                filtreBaslangici = null;
                filtreBitisi = null;
                GunluguYenidenOlustur();
            }

            kaydedici.Baslat();
            OdagiDenemeAlaninaVer();
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            kaydedici.Durdur();
            OdagiDenemeAlaninaVer();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            if (kaydedici.Olaylar.Count == 0 && txtDeneme.TextLength == 0)
            {
                DurumYaz("Temizlenecek kayıt yok.");
                OdagiDenemeAlaninaVer();
                return;
            }

            if (kaydedici.KaydedilmemisOlayVar)
            {
                DialogResult cevap = MessageBox.Show(this,
                    kaydedici.Olaylar.Count + " olay henüz dosyaya kaydedilmedi.\nYine de silinsin mi?",
                    "Kayıtları temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

                if (cevap != DialogResult.Yes)
                {
                    OdagiDenemeAlaninaVer();
                    return;
                }
            }

            kaydedici.Temizle();
            txtDeneme.Clear();
            OdagiDenemeAlaninaVer();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            DosyayaKaydet();
            OdagiDenemeAlaninaVer();
        }

        /// <summary>
        /// Günlükte görünen olayları .txt dosyasına yazar. Kaydedildiyse true döner.
        /// </summary>
        private bool DosyayaKaydet()
        {
            OlayFiltresi filtre = AktifFiltre();
            List<TusOlayi> kaydedilecekler = filtre.Uygula(kaydedici.Olaylar);

            if (kaydedilecekler.Count == 0)
            {
                MessageBox.Show(this, "Kaydedilecek olay yok.", "Kaydet", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            using (SaveFileDialog pencere = new SaveFileDialog())
            {
                pencere.Title = "Tuş kayıtlarını kaydet";
                pencere.Filter = "Metin dosyası (*.txt)|*.txt";
                pencere.DefaultExt = "txt";
                pencere.FileName = MetinRaporu.DosyaAdiOner(DateTime.Now);

                if (pencere.ShowDialog(this) != DialogResult.OK)
                    return false;

                try
                {
                    MetinRaporu.Yaz(pencere.FileName, kaydedilecekler,
                                    TusIstatistigi.Hesapla(kaydedilecekler), filtre.Aciklama());
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, "Dosya kaydedilemedi.\n\nAyrıntı: " + ex.Message, "Hata",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DurumYaz("Dosya kaydedilemedi.");
                    return false;
                }

                // Yalnızca bütün olaylar yazıldıysa "kaydedilmemiş olay" uyarısı kalkar.
                if (kaydedilecekler.Count == kaydedici.Olaylar.Count)
                    kaydedici.KaydedildiOlarakIsaretle();

                DurumYaz(kaydedilecekler.Count + " olay kaydedildi: " + pencere.FileName);
                return true;
            }
        }

        // ------------------------------------------------------------------
        //  Filtreler
        // ------------------------------------------------------------------

        private void cmbZamanAraligi_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool ozelAralik = cmbZamanAraligi.SelectedIndex == cmbZamanAraligi.Items.Count - 1;
            dtpBaslangic.Enabled = ozelAralik;
            dtpBitis.Enabled = ozelAralik;
        }

        private void btnFiltreUygula_Click(object sender, EventArgs e)
        {
            DateTime simdi = DateTime.Now;

            switch (cmbZamanAraligi.SelectedIndex)
            {
                case 1:
                    ZamanFiltresiniAyarla(simdi.AddMinutes(-1), null);
                    break;
                case 2:
                    ZamanFiltresiniAyarla(simdi.AddMinutes(-5), null);
                    break;
                case 3:
                    ZamanFiltresiniAyarla(simdi.AddMinutes(-15), null);
                    break;
                case 4:
                    ZamanFiltresiniAyarla(simdi.AddHours(-1), null);
                    break;
                case 5:
                    if (dtpBaslangic.Value > dtpBitis.Value)
                    {
                        MessageBox.Show(this, "Başlangıç zamanı bitiş zamanından sonra olamaz.", "Geçersiz aralık",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    ZamanFiltresiniAyarla(dtpBaslangic.Value, dtpBitis.Value);
                    break;
                default:
                    ZamanFiltresiniAyarla(null, null);
                    break;
            }

            DurumYaz("Filtre uygulandı: " + AktifFiltre().Aciklama());
        }

        private void btnFiltreKaldir_Click(object sender, EventArgs e)
        {
            cmbZamanAraligi.SelectedIndex = 0;
            ZamanFiltresiniAyarla(null, null);
            DurumYaz("Filtre kaldırıldı; bütün kayıtlar gösteriliyor.");
        }

        private void TurSecimi_Degisti(object? sender, EventArgs e)
        {
            GunluguYenidenOlustur();
        }

        private void ZamanFiltresiniAyarla(DateTime? baslangic, DateTime? bitis)
        {
            filtreBaslangici = baslangic;
            filtreBitisi = bitis;
            GunluguYenidenOlustur();
        }

        /// <summary>Zaman aralığı ve araç çubuğundaki olay türü seçimlerinden filtreyi oluşturur.</summary>
        private OlayFiltresi AktifFiltre()
        {
            List<TusOlayTuru> turler = new List<TusOlayTuru>();
            if (tsbBasildi.Checked)
                turler.Add(TusOlayTuru.Basildi);
            if (tsbBirakildi.Checked)
                turler.Add(TusOlayTuru.Birakildi);
            if (tsbKarakter.Checked)
                turler.Add(TusOlayTuru.Karakter);

            return new OlayFiltresi(filtreBaslangici, filtreBitisi, turler);
        }

        // ------------------------------------------------------------------
        //  Günlük ve istatistik görünümü
        // ------------------------------------------------------------------

        private void GunluguYenidenOlustur()
        {
            List<TusOlayi> gorunenler = AktifFiltre().Uygula(kaydedici.Olaylar);

            rtbGunluk.Clear();
            foreach (TusOlayi olay in gorunenler)
                GunlugeYaz(olay);

            gorunenOlaySayisi = gorunenler.Count;
            gorunenIstatistik = TusIstatistigi.Hesapla(gorunenler);
            IstatistigiGoster();
            OlaySayisiniGoster();
        }

        /// <summary>Bir olayı günlüğe renkli olarak ekler: zaman gri, olay türü renkli, tuş adı kalın.</summary>
        private void GunlugeYaz(TusOlayi olay)
        {
            RenkliYaz(olay.ZamanMetni + "  ", Color.FromArgb(120, 144, 156), rtbGunluk.Font);
            RenkliYaz(olay.TurAdi.PadRight(10), TurRengi(olay.Tur), rtbGunluk.Font);
            RenkliYaz(olay.TusAdi, Color.FromArgb(33, 33, 33), kalinGunlukFontu);

            if (olay.Degistiriciler.Length > 0)
                RenkliYaz("  [" + olay.Degistiriciler + "]", Color.FromArgb(230, 81, 0), rtbGunluk.Font);

            RenkliYaz(Environment.NewLine, Color.Black, rtbGunluk.Font);
            rtbGunluk.ScrollToCaret();
        }

        private void RenkliYaz(string metin, Color renk, Font yazi)
        {
            rtbGunluk.SelectionStart = rtbGunluk.TextLength;
            rtbGunluk.SelectionLength = 0;
            rtbGunluk.SelectionColor = renk;
            rtbGunluk.SelectionFont = yazi;
            rtbGunluk.SelectedText = metin;
        }

        private static Color TurRengi(TusOlayTuru tur)
        {
            switch (tur)
            {
                case TusOlayTuru.Basildi:
                    return Color.FromArgb(46, 125, 50);
                case TusOlayTuru.Birakildi:
                    return Color.FromArgb(21, 101, 192);
                default:
                    return Color.FromArgb(123, 31, 162);
            }
        }

        private void IstatistigiGoster()
        {
            lblToplamBasim.Text = gorunenIstatistik.ToplamBasim.ToString();
            lblFarkliTus.Text = gorunenIstatistik.FarkliTusSayisi.ToString();
            lblKarakterSayisi.Text = gorunenIstatistik.KarakterSayisi.ToString();
            cubukGrafik.Guncelle(gorunenIstatistik.EnSikKullanilanlar(GrafikteGosterilecekTus));
        }

        private void OlaySayisiniGoster()
        {
            int toplam = kaydedici.Olaylar.Count;
            lblOlaySayisi.Text = gorunenOlaySayisi == toplam
                ? toplam + " olay"
                : gorunenOlaySayisi + " / " + toplam + " olay gösteriliyor";
        }

        // ------------------------------------------------------------------
        //  Kayıt göstergesi ve genel arayüz durumu
        // ------------------------------------------------------------------

        private void ArayuzuGuncelle()
        {
            bool kayitta = kaydedici.KayitAcik;

            btnBaslat.Enabled = !kayitta;
            btnDurdur.Enabled = kayitta;

            // Filtreler kayıt dururken kullanılır.
            pnlFiltreKarti.Enabled = !kayitta;

            if (!kayitta)
            {
                GostergeyiAyarla(LambaDurumu.Kapali, KapaliRenk, "KAYIT KAPALI",
                                 "Başlat'a basın, ardından sağdaki deneme alanına yazın.");
                Text = "Tuş Olayı Kaydedici - YMH219";
            }
            else if (pencereOdakta)
            {
                GostergeyiAyarla(LambaDurumu.Kayitta, KayitRengi, "KAYIT AÇIK",
                                 "Bu pencere odaktayken basılan tuşlar kaydediliyor.");
                Text = "● KAYITTA - Tuş Olayı Kaydedici - YMH219";
            }
            else
            {
                GostergeyiAyarla(LambaDurumu.Beklemede, BeklemeRengi, "KAYIT BEKLEMEDE",
                                 "Pencere odakta değil; başka uygulamalardaki tuşlar yakalanmaz.");
                Text = "● BEKLEMEDE - Tuş Olayı Kaydedici - YMH219";
            }

            lblOdakDurumu.Text = pencereOdakta ? "Pencere odakta" : "Pencere odakta değil";
            sureZamanlayicisi.Enabled = kayitta;
            KayitSuresiniGoster();
        }

        private void GostergeyiAyarla(LambaDurumu lamba, Color arkaPlan, string baslik, string aciklama)
        {
            pnlUst.BackColor = arkaPlan;
            durumLambasi.BackColor = arkaPlan;
            durumLambasi.DurumuAyarla(lamba);
            lblKayitDurumu.Text = baslik;
            lblKayitAyrintisi.Text = aciklama;
        }

        private void sureZamanlayicisi_Tick(object sender, EventArgs e)
        {
            KayitSuresiniGoster();
        }

        private void KayitSuresiniGoster()
        {
            if (kaydedici.KayitBaslangici.HasValue)
            {
                TimeSpan sure = DateTime.Now - kaydedici.KayitBaslangici.Value;
                lblKayitSuresi.Text = ((int)sure.TotalMinutes).ToString("00") + ":" + sure.Seconds.ToString("00");
            }
            else
            {
                lblKayitSuresi.Text = "--:--";
            }
        }

        private void OdagiDenemeAlaninaVer()
        {
            txtDeneme.Focus();
        }

        private void DurumYaz(string mesaj)
        {
            lblDurumMesaji.Text = mesaj;
        }

        // ------------------------------------------------------------------
        //  Kapanış
        // ------------------------------------------------------------------

        private void KayitFormu_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!kaydedici.KaydedilmemisOlayVar || kaydedici.Olaylar.Count == 0)
                return;

            DialogResult cevap = MessageBox.Show(this,
                kaydedici.Olaylar.Count + " olay henüz dosyaya kaydedilmedi.\nKapatmadan önce .txt dosyasına kaydedilsin mi?",
                "Kaydedilmemiş kayıtlar", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (cevap == DialogResult.Cancel || (cevap == DialogResult.Yes && !DosyayaKaydet()))
                e.Cancel = true;
        }

        private void KayitFormu_FormClosed(object sender, FormClosedEventArgs e)
        {
            kalinGunlukFontu.Dispose();
        }
    }
}
