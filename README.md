# YMH219-KeyEventLogger

Klavye olaylarının Windows Forms'ta nasıl yakalandığını gösteren eğitsel bir uygulama. Pencere odaktayken basılan her tuş `KeyDown`, `KeyPress` ve `KeyUp` olaylarıyla yakalanır; zaman bilgisiyle birlikte renkli bir günlükte listelenir ve istenirse `.txt` dosyasına kaydedilir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

> **Bu uygulama gerçek bir keylogger değildir.** Yalnızca kendi penceresi odaktayken tuş olaylarını alır. Sistem genelinde klavye kancası (global hook) kullanmaz, arka planda veya gizli çalışmaz, Windows açılışında başlamaz, başka uygulamalardan veri toplamaz ve kayıtları ağ üzerinden göndermez.

## Kullanılan Teknolojiler

- C# / .NET 10, Windows Forms
- `Form.KeyPreview` ile `KeyDown`, `KeyPress` ve `KeyUp` olayları
- `RichTextBox` ile renkli olay günlüğü
- `System.IO` (`StreamWriter`) ile `.txt` dosyasına kaydetme
- LINQ ile filtreleme ve istatistik
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/KULLANICI_ADI/YMH219-KeyEventLogger.git
   ```
2. `YMH219-KeyEventLogger.sln` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.

Gereksinimler: Windows ve Visual Studio 2022 veya üstü (".NET masaüstü geliştirme" iş yükü, .NET 10 SDK).

## Kullanım

1. **Başlat** düğmesine basın; üstteki gösterge kırmızı yanıp sönmeye başlar ve "KAYIT AÇIK" yazar.
2. Sağdaki **Deneme Alanı**na yazın. Her tuş için "Basıldı", "Karakter" ve "Bırakıldı" satırları günlüğe eklenir.
3. **Durdur** ile kaydı durdurun.
4. Günlüğün üstündeki düğmelerle olay türlerini (KeyDown, KeyUp, KeyPress) gizleyip gösterebilir, **Zaman Filtresi** ile belirli bir aralıktaki kayıtları görebilirsiniz.
5. **.txt Kaydet** günlükte görünen kayıtları özet bilgiyle birlikte metin dosyasına yazar.
6. **Temizle** ekrandaki bütün kayıtları siler.

## Özellikler

**Asgari gereksinimler**

- Pencere aktifken basılan tuşun adı ve milisaniyeli zaman bilgisi `RichTextBox` günlüğünde gösterilir.
- **Başlat** ve **Durdur** düğmeleri kaydı açıp kapatır.
- **Temizle** düğmesi ekrandaki kayıtları siler; kaydedilmemiş kayıtlar varsa önce onay ister.
- **.txt Kaydet** ile kayıtlar metin dosyasına yazılır.
- Kayıt durumu açıkça gösterilir: renkli gösterge lambası, büyük durum yazısı, geçen süre ve pencere başlığındaki "● KAYITTA" ifadesi.

**İsteğe bağlı geliştirmeler**

- Toplam tuş basışı, farklı tuş sayısı, üretilen karakter sayısı ve en sık kullanılan 5 tuşun çubuk grafiği.
- Zaman filtresi: son 1, 5, 15 dakika, son 1 saat veya başlangıç-bitiş zamanı seçilen özel aralık.

**Ek ayrıntılar**

- Pencere odaktan çıkınca gösterge turuncuya döner ve "KAYIT BEKLEMEDE" yazar; bu sırada hiçbir tuş yakalanmaz.
- Değiştirici tuşlar (Ctrl, Shift, Alt) her olayın yanında gösterilir.
- Kaydedilmemiş kayıtlar varken pencere kapatılırsa kaydetmek isteyip istemediğiniz sorulur.

## Sınıf Yapısı

| Sınıf | Görevi |
|---|---|
| `TusOlayi` | Tek bir olayın kaydı: zaman, tür (Basıldı / Bırakıldı / Karakter), tuş adı, değiştirici tuşlar |
| `TusAdlari` | `Keys` değerlerini ve karakterleri okunabilir Türkçe adlara çevirir, olay kaydı oluşturur |
| `OlayKaydedici` | Kayıt oturumu: açık/kapalı durum, olay listesi, kaydedilmemiş olay bilgisi |
| `OlayFiltresi` | Zaman aralığı ve olay türüne göre filtre |
| `TusIstatistigi` | Toplam basış, farklı tuş, karakter sayısı ve en sık kullanılan tuşlar |
| `MetinRaporu` | Kayıtları özetle birlikte `.txt` dosyasına yazar |
| `DurumLambasi` | Kayıt durumunu gösteren yanıp sönen lamba (özel kontrol) |
| `CubukGrafik` | En sık kullanılan tuşların çubuk grafiği (özel kontrol) |
| `KayitFormu` | Ana pencere: klavye olayları, düğmeler, filtreler ve günlük |

## Kayıt Dosyası Örneği

```
YMH219 Key Event Logger - Tuş Olayı Kayıtları
Oluşturulma : 27.11.2026 14:34:47
Filtre      : tüm zamanlar; tüm olay türleri
Olay sayısı : 66
Tuş basışı  : 24 (farklı tuş: 19, karakter: 18)
En sık      : A (4), Shift (2), Z (2), B (1), Boşluk (1)
------------------------------------------------------------
14:34:35.682  Basıldı   Shift
14:34:35.699  Basıldı   M  [Shift]
14:34:35.708  Karakter  'M'
14:34:35.713  Bırakıldı Shift
```

## Ekran Görüntüleri

![Kayıt sırasında: renkli günlük, istatistik ve çubuk grafik](screenshots/kayit.png)

![Zaman ve olay türü filtresi uygulanmış görünüm](screenshots/filtre.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Türkçe klavyedeki ğ, ü, ş, ı, ö, ç tuşları `KeyDown` olayında Windows'un "Oem" adlarıyla gelir; harfin kendisi `KeyPress` satırında görünür.
- Print Screen tuşu için Windows yalnızca `KeyUp` olayı gönderir.
- Alt+F4 gibi sistem kısayolları uygulamaya ulaşmadan işlenebilir.
- Kayıtlar yalnızca bellekte tutulur; kaydedilmeden kapatılırsa (uyarıya rağmen) kaybolur.

