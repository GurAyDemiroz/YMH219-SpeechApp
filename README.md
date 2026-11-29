# YMH219 - Speech App (Metin Okuma ve Konuşma Tanıma)

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Yazılan metni sesli okuyan (Text-to-Speech) ve mikrofondan gelen konuşmayı metne çeviren (Speech-to-Text) bir Windows Forms uygulaması.

## Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`)
- Windows Forms
- NuGet: `System.Speech` (Windows'un kendi konuşma motoru, SAPI)

## Kurulum ve Çalıştırma

1. Depoyu indirin:
   ```
   git clone https://github.com/GurAyDemiroz/YMH219-SpeechApp.git
   ```
2. `YMH219-SpeechApp.csproj` dosyasını Visual Studio ile açın (.NET 10 SDK gerekli). `System.Speech` paketi ilk derlemede NuGet'ten kendiliğinden iner.
3. F5 ile çalıştırın. Komut satırından çalıştırmak için proje klasöründe `dotnet run` yazmanız yeterli.

## Özellikler

Geliştirme devam ediyor. Föydeki asgari gereksinimler:

- [x] Metin kutusundaki yazı "Oku" butonuyla sesli okunuyor (Text-to-Speech). Okuma sürerken üstteki şerit yeşil olup "OKUNUYOR" yazıyor.
- [x] Duraklat / Devam Et, Durdur ve Temizle butonları var. Duraklatınca şerit turuncu oluyor; Temizle okumayı da durdurup metni siliyor.
- [x] "Dinlemeyi Başlat" ile mikrofondan gelen konuşma tanınıp sağdaki metin alanına ekleniyor (Speech-to-Text). Dinlerken şerit kırmızı olup "DİNLENİYOR" yazıyor.
- [x] Mikrofon bulunamazsa, bilgisayarda konuşma tanıyıcı ya da okuma sesi yoksa veya ses çıkışı kullanılamıyorsa ne yapılması gerektiğini anlatan bir hata mesajı çıkıyor. Söylenen anlaşılamazsa alttaki durum çubuğunda yazıyor.
- [x] Hangi işlemin aktif olduğu üstteki renkli şeritte görünüyor: gri HAZIR, yeşil OKUNUYOR, turuncu DURAKLATILDI, kırmızı DİNLENİYOR.

İsteğe bağlı olanlardan yapmayı düşündüklerim:

- [x] Ses seçimi ve okuma hızı: bilgisayarda yüklü sesler listeden seçiliyor, hız -10 ile 10 arasında ayarlanıyor. Okuma sürerken bu ayarlar kilitli.
- [x] Okunacak metni .wav ses dosyası olarak kaydetme. Bilgisayarda hoparlör olmasa da çalışıyor.
- [x] Mikrofon yoksa konuşma bir .wav dosyasından da tanınabiliyor ("WAV Dosyasından Tanı").
- [x] Tanınan metni .txt dosyasına kaydetme: metin ve zaman damgalı sonuçlar seçilen dosyaya yazılıyor. Dosya yazılamazsa hata mesajı çıkıyor.
- [x] Tanıma sonuçlarını zaman damgasıyla listeleme: her tanınan cümle saati ve tanıyıcının güven yüzdesiyle listeye ekleniyor. Temizle ile liste ve metin siliniyor, "Okuma Alanına Aktar" tanınan metni sesli okunacak metin kutusuna koyuyor.

Form tasarımı hazır: solda metin okuma, sağda konuşma tanıma bölümü, üstte hangi işlemin yapıldığını gösteren renkli bir şerit var.

## Öğrenci

- Ad Soyad: Güray Demiröz
- Öğrenci No: 235541101
