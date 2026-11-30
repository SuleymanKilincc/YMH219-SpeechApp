# YMH219 – Speech-to-Text ve Text-to-Speech Uygulaması

Yazıyı sesli okuyan (**Text-to-Speech**) ve mikrofondan alınan konuşmayı metne çeviren
(**Speech-to-Text**) bir Windows Forms uygulaması. İki bölüm yan yana durur; hangi işlemin
aktif olduğu üstteki büyük renkli şeritte açıkça yazılır.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

## Ekran görüntüleri

| Hazır | Seslendiriyor (okunan kelime vurgulanır) |
|---|---|
| ![Hazır](docs/screenshots/01-hazir.png) | ![Seslendiriyor](docs/screenshots/02-seslendiriyor.png) |

| Mikrofon dinleniyor | Metne çevirme sonucu (zaman ve güven oranıyla) |
|---|---|
| ![Dinliyor](docs/screenshots/03-dinliyor.png) | ![Sonuç](docs/screenshots/04-metne-cevirme-sonucu.png) |

## Kullanılan teknolojiler

- C# / .NET 10, Windows Forms (`net10.0-windows`)
- **NuGet: `System.Speech` 11.0.0**
  - `SpeechSynthesizer`: metni seslendirme (Text-to-Speech)
  - `SpeechRecognitionEngine` + `DictationGrammar`: serbest konuşmayı metne çevirme (Speech-to-Text)
- `UserControl` ile bileşen tabanlı arayüz, `SynchronizationContext` ile iş parçacıkları arası güvenli güncelleme
- `System.IO` (`StreamWriter`) ile `.txt` kaydetme

## Kurulum ve çalıştırma

Gereksinim: Windows ve [.NET 10 SDK](https://dotnet.microsoft.com/download) (Visual Studio 2026 ile birlikte gelir).
`System.Speech` paketi ilk derlemede NuGet'ten otomatik indirilir (internet gerekir).

**Visual Studio ile:** `SpeechApp.sln` dosyasını açın ve **F5** ile çalıştırın.

**Komut satırından:**

```powershell
git clone https://github.com/SuleymanKilincc/YMH219-SpeechApp.git
cd YMH219-SpeechApp
dotnet run --project SpeechApp
```

> Mikrofonla konuşmayı metne çevirmek için bir mikrofon takılı olmalı ve Windows Ayarları →
> Gizlilik ve güvenlik → Mikrofon bölümünde masaüstü uygulamalarına izin verilmelidir.
> Mikrofon yoksa **WAV'dan Çevir** düğmesiyle bir ses dosyası metne çevrilebilir.

## Kullanım

**Metni Seslendir (sol):** metni yazın, isterseniz ses, konuşma hızı ve ses seviyesini ayarlayın,
**Başlat**'a basın. Okunan kelime sarı ile işaretlenir. **Duraklat / Devam Et**, **Durdur** ve **Temizle** çalışır.

**Konuşmayı Metne Çevir (sağ):** tanıma dilini seçip **Dinle**'ye basın ve mikrofona konuşun.
Tanınan ifadeler metin alanına eklenir, altta zaman ve güven oranıyla listelenir.
**Durdur** dinlemeyi bitirir, **.txt Kaydet** metni ve zaman damgalı ifadeleri dosyaya yazar.

## Özellikler

- **Text-to-Speech:** Başlat, Duraklat/Devam Et, Durdur, Temizle; ses seçimi, konuşma hızı, ses seviyesi
- Okunan kelimenin metin üzerinde **canlı vurgulanması**
- **Speech-to-Text:** mikrofondan canlı çeviri, anlık tahmin satırı, mikrofon ses seviyesi çubuğu
- Tanınan her ifadenin **zaman damgası ve güven oranı** ile listelenmesi
- Dönüştürülen metni **.txt dosyasına kaydetme**
- Mikrofon yoksa **WAV dosyasından** metne çevirme
- **Açık durum göstergesi:** gri = hazır, yeşil = seslendiriyor, turuncu = duraklatıldı,
  kırmızı = dinliyor, mavi = dosya çevriliyor
- Biri çalışırken diğer bölüm devre dışı kalır (hoparlör sesi mikrofona karışmasın diye)
- **Hata yönetimi (uygulama kapanmaz, anlaşılır mesaj verir):**
  - mikrofon yok / kullanılamıyor
  - yüklü ses veya tanıma dili yok
  - ses çıkış aygıtı kullanılamıyor
  - boş metin, geçersiz veya bozuk WAV dosyası
  - dosya yazılamıyor
- Türkçe karakterli metin, Türkçe olmayan bir sesle okutulacaksa uyarı gösterilir

## Proje yapısı ve sınıf tasarımı

```
SpeechApp/
├── Models/
│   ├── IslemDurumu.cs        # enum: Bosta, Seslendiriyor, Duraklatildi, Dinliyor, DosyaCeviriyor
│   └── TanimaSonucu.cs       # tanınan bir ifade: Zaman, Metin, Güven, Kaynak
├── Services/
│   ├── KonusmaServisi.cs     # SpeechSynthesizer'ı sarar (okuma, duraklatma, kelime olayları)
│   ├── DinlemeServisi.cs     # SpeechRecognitionEngine'i sarar (mikrofon / WAV, sonuç olayları)
│   └── SesHatasi.cs          # kullanıcıya gösterilebilir hata (Exception'dan türer)
├── SeslendirmePaneli.cs      # UserControl: Text-to-Speech bölümü
├── DinlemePaneli.cs          # UserControl: Speech-to-Text bölümü
├── SesFormu.cs               # ana form: iki paneli barındırır, durum şeridini yönetir
└── Program.cs
```

- **Servisler** ses motorlarını kapsüller; formlar `System.Speech`'in ayrıntılarını bilmez.
  Motorların olayları arka plan iş parçacığında gelir, servisler bunları `SynchronizationContext.Post`
  ile arayüz iş parçacığına taşıyıp olay (`event`) olarak yayınlar.
- **Paneller** (`UserControl`) kendi tasarımını ve mantığını taşır; ana form yalnızca panellerin
  `DurumDegisti` olayını dinleyip göstergeyi günceller ve çakışan işlemleri engeller.
- **Kaynak yönetimi:** servisler `IDisposable`'dır; form kapanırken okuma/dinleme durdurulur ve
  motorlar serbest bırakılır.

## Bilinen sınırlamalar / geliştirme notları

- Konuşma tanıma, Windows'ta **yüklü** tanıma dilleriyle çalışır. Bu çalışmanın geliştirildiği
  bilgisayarda yalnızca İngilizce (en-US) tanıma yüklüdür; Türkçe tanıma için Windows'a Türkçe
  konuşma paketi eklenmelidir. Uygulama yüklü dilleri otomatik listeler ve Türkçe yoksa not düşer.
- Seslendirme için yüklü sesler listelenir (Türkçe için ör. *Microsoft Tolga*, Windows'ta kuruluysa).
- Dikte modunda noktalama ve büyük harf otomatik eklenmez.
- Tanıma doğruluğu mikrofon kalitesine ve ortam gürültüsüne bağlıdır.

## Öğrenci

- **Ad Soyad:** Süleyman Kılınç
- **Öğrenci No:** 250541031
