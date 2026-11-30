# YMH219-SpeechApp — Text-to-Speech ve Speech-to-Text Uygulaması

Ses ve metin arasında çift yönlü dönüşüm yapan bir Windows Forms uygulamasıdır. Kullanıcı yazdığı metni seçtiği ses, hız ve ses düzeyiyle sesli okutabilir; mikrofondan alınan konuşmayı metne dönüştürüp zaman damgasıyla listeleyebilir.

Bu proje, Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi kapsamında geliştirilmiştir.

## Kullanılan Teknolojiler

- C# / .NET (Windows Forms)
- Visual Studio
- System.Speech (NuGet) — `SpeechSynthesizer` ve `SpeechRecognitionEngine`
- System.IO — metin dosyası okuma/yazma
- Git & GitHub

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   `git clone https://github.com/aeslemcekici/YMH219-SpeechApp.git`
2. `YMH219-SpeechApp.sln` dosyasını Visual Studio ile açın.
3. NuGet paketleri otomatik geri yüklenir (System.Speech).
4. **F5** ile çalıştırın.

> Konuşma tanıma için Windows'ta yüklü bir konuşma tanıma dili gerekir (ör. İngilizce (ABD) dil paketi + "Konuşma tanıma" özelliği).

## Nasıl Kullanılır

**Metni Sese Dönüştür (Text-to-Speech)**
1. Metni kutuya yazın veya **Dosyadan Metin Aç** ile .txt dosyası yükleyin.
2. Ses, okuma hızı ve ses düzeyini seçin.
3. **Oku** ile okumayı başlatın; **Duraklat / Devam Et** ve **Durdur** ile kontrol edin.
4. **Metni .txt Olarak Kaydet** ile metni kaydedin.

**Sesi Metne Dönüştür (Speech-to-Text)**
1. Tanıma dilini seçin ve **Dinle**'ye basın.
2. Konuşun; tanınan metin kutuya eklenir ve geçmiş listesine saat ve güven değeriyle yazılır.
3. **Durdur** ile dinlemeyi bitirin, **Kayıtları .txt Olarak Kaydet** ile sonuçları kaydedin.

## Özellikler

- Metni sesli okuma (Başlat, Duraklat/Devam Et, Durdur, Temizle)
- Okunan kelimenin metin üzerinde sarı renkle vurgulanması
- Ses seçimi (Türkçe ses varsa otomatik seçilir), okuma hızı ve ses düzeyi ayarı
- Karakter ve kelime sayacı
- .txt dosyasından metin açma ve metni .txt olarak kaydetme
- Mikrofondan konuşmayı metne dönüştürme (sürekli dikte modu)
- Konuşurken anlık tahmin gösterimi ve mikrofon ses seviyesi çubuğu
- Tanıma sonuçlarının zaman damgası ve güven yüzdesiyle listelenmesi
- Tanıma kayıtlarını .txt dosyasına kaydetme
- Aktif işlemin renkli durum etiketleriyle gösterilmesi (Hazır / Okunuyor / Duraklatıldı, Dinleme Aktif / Kapalı)
- Mikrofon veya konuşma servisi bulunamadığında anlaşılır hata mesajları
- Kaynak yönetimi: form kapanırken konuşma nesneleri `Dispose` edilir

## Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `Form1.cs` | Arayüz olayları, durum gösterimi, dosya işlemleri |
| `Form1.Designer.cs` | Tasarımcı ile oluşturulan arayüz |
| `MetinOkuyucu.cs` | Text-to-Speech işlemleri (`SpeechSynthesizer`), okuma durumu (`OkumaDurumu`) |
| `KonusmaTanima.cs` | Speech-to-Text işlemleri (`SpeechRecognitionEngine`), yüklü diller, olaylar |
| `TanimaKaydi.cs` | Tanınan metin, zaman ve güven değerini tutan sınıf |
| `Program.cs` | Uygulamanın giriş noktası |

## Ekran Görüntüleri

### Metin okuma
Metin sesli okunurken okunan kelime sarı ile vurgulanır, üstteki durum etiketi yeşil "OKUNUYOR" gösterir.

![Metin okuma](screenshots/metin-okuma.png)

### Hata mesajı
Bilgisayarda konuşma tanıma servisi veya mikrofon bulunamadığında kullanıcıya anlaşılır bir mesaj gösterilir.

![Hata mesajı](screenshots/hata-mesaji.png)

## Bilinen Sınırlamalar

- Konuşma tanıma, Windows'ta yüklü tanıma dillerine bağlıdır. Türkçe Windows'ta varsayılan olarak tanıma motoru bulunmayabilir; bu durumda İngilizce (ABD) konuşma paketi yüklenmelidir.
- Okuma hızı ve ses düzeyi değişiklikleri bir sonraki okumada uygulanır.
- Kullanılabilir sesler, Windows'ta yüklü metin okuma seslerine bağlıdır.
- Uygulama yalnızca Windows'ta çalışır.

## Geliştirici

**Ayşe Eslem Çekici** — 250541026
Nesne Tabanlı Programlama (YMH 219)