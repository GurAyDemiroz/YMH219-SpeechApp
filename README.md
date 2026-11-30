# YMH219 - Speech App (Metin Okuma ve Konuşma Tanıma)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Yazılan metni sesli okuyan (Text-to-Speech) ve mikrofondan gelen konuşmayı metne çeviren (Speech-to-Text) bir Windows Forms uygulaması.

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms
- NuGet: `System.Speech` (Windows'un kendi konuşma motoru, SAPI). Okuma için `SpeechSynthesizer`, tanıma için `SpeechRecognitionEngine` kullandım.
- Dosya işlemleri: `System.IO` (`StreamWriter`)

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/GurAyDemiroz/YMH219-SpeechApp.git
   ```
2. `YMH219-SpeechApp.csproj` dosyasını Visual Studio ile açın (.NET 10 SDK gerekli). `System.Speech` paketi ilk derlemede NuGet'ten kendiliğinden iner.
3. F5 ile çalıştırın. Komut satırından çalıştırmak için proje klasöründe `dotnet run` yazmanız yeterli.

## Özellikler

Metin okuma (Text-to-Speech):

- Metin kutusundaki yazı "Oku" butonuyla sesli okunuyor.
- Duraklat / Devam Et, Durdur ve Temizle butonları var. Temizle okumayı da durdurup metni siliyor.
- Bilgisayarda yüklü sesler listeden seçiliyor, okuma hızı -10 ile 10 arasında ayarlanıyor.
- Metin .wav ses dosyası olarak kaydedilebiliyor. Bu, hoparlör olmayan bilgisayarda da çalışıyor.

Konuşma tanıma (Speech-to-Text):

- "Dinlemeyi Başlat" ile mikrofondan gelen konuşma tanınıp metin alanına ekleniyor. Mikrofon yoksa konuşma bir .wav dosyasından da tanınabiliyor.
- Tanınan her cümle saati ve tanıyıcının güven yüzdesiyle listeye ekleniyor.
- Tanınan metin ve liste .txt dosyasına kaydedilebiliyor. "Okuma Alanına Aktar" tanınan metni okuma kutusuna koyuyor.

Durum ve hatalar:

- Üstteki renkli şerit o an ne yapıldığını gösteriyor: gri HAZIR, yeşil OKUNUYOR, turuncu DURAKLATILDI, kırmızı DİNLENİYOR / DOSYADAN TANINIYOR.
- Mikrofon bulunamazsa, bilgisayarda konuşma tanıyıcı ya da okuma sesi yoksa veya ses çıkışı kullanılamıyorsa ne yapılması gerektiğini anlatan bir hata mesajı çıkıyor. Söylenen anlaşılamazsa alttaki durum çubuğunda yazıyor.

## Sınıflar

| Sınıf | Görevi |
|---|---|
| `SesliOkuyucu` | `SpeechSynthesizer` ile okuma: `Oku`, `Duraklat`, `DevamEt`, `Durdur`, ses seçimi, hız, `WavOlarakKaydet`. Okuma bitince ya da hata olunca forma olay (event) gönderir. |
| `KonusmaTanima` | `SpeechRecognitionEngine` ile tanıma: `MikrofondanDinle`, `DosyadanTani`, `Durdur`, `TxtOlarakKaydet`. Tanınan cümleleri `Sonuclar` listesinde tutar, `MetinTanindi` olayıyla forma bildirir. |
| `TanimaSonucu` | Tek bir tanıma sonucu: `Zaman`, `Metin`, `GuvenYuzdesi` |
| `KonusmaHatasi` | Kullanıcıya gösterilecek hata mesajları için yazdığım istisna (exception) sınıfı |
| `Form1` | Arayüz. Sınıfların olaylarını dinleyip şeridi ve butonları günceller. |

Olaylar için kullandığım `delegate` tanımları `Olaylar.cs` dosyasında.

## Ekran Görüntüleri

Metin sesli okunurken (şerit yeşil, Duraklat ve Durdur açık):

![Okunuyor](ekran-goruntuleri/okunuyor.png)

İngilizce metni Zira sesiyle .wav dosyasına kaydedip aynı dosyayı "WAV Dosyasından Tanı" ile tanıttım. Tanınan metin ve zaman damgalı sonuçlar sağda:

![WAV'dan tanıma](ekran-goruntuleri/wav-tanima.png)

Konuşma tanıyıcı yüklü olmayan bilgisayarda "Dinlemeyi Başlat" ya da "WAV Dosyasından Tanı":

![Tanıyıcı yok hatası](ekran-goruntuleri/taniyici-yok-hatasi.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- `System.Speech` sadece bilgisayarda yüklü sesleri ve tanıyıcıları kullanabiliyor. Windows'ta Türkçe konuşma tanıyıcı yok, Türkçe Windows'ta tanıma için İngilizce (English - United States) konuşma paketi yüklenmeli. Okuma için Türkçe ses (Microsoft Tolga) var.
- Denediğim bilgisayar sanal makineydi; mikrofonla dinlemeyi deneyemedim, tanımayı WAV dosyasıyla denedim.
- Sadece Windows'ta çalışır.

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
