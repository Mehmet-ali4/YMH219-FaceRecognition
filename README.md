# OpenCV ile Yüz Algılama ve Tanıma - Eğitsel Uygulama

**Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında geliştirilmiş, **C# (.NET 8 Windows Forms)** ve **OpenCvSharp4** kullanarak kameradan veya resim dosyasından yüz algılama (Haar Cascade) ve küçük yerel/gönüllü örnek kümesi üzerinde temel yüz tanıma (LBPH) demonstrasyonu yapan masaüstü uygulamasıdır.

---

## Öğrenci ve Ders Bilgileri

- **Ad Soyad:** Mehmet Ali KIRAÇÇAKALI
- **Öğrenci Numarası:** 250541069
- **Ders Adı:** Nesne Tabanlı Programlama (YMH 219)
- **Ödev Konusu:** OpenCV ile Yüz Algılama ve Tanıma

---

## Kullanılan Teknoloji ve NuGet Paketleri

| Bileşen / Paket | Sürüm | Açıklama |
|---|---|---|
| **.NET SDK / Hedef Çerçeve** | `net8.0-windows` | Windows Forms masaüstü uygulaması (`UseWindowsForms=true`) |
| **OpenCvSharp4** | `4.13.0.20261107` | OpenCV C# sarmalayıcısı (`CascadeClassifier`, `VideoCapture`, `Mat`, `OpenCvSharp.Face.LBPHFaceRecognizer`) |
| **OpenCvSharp4.runtime.win** | `4.13.0.20261107` | Windows x64 yerel OpenCV C++ kütüphaneleri (`OpenCvSharpExtern.dll`) |
| **OpenCvSharp4.Extensions** | `4.13.0.20261107` | `Mat` ↔ `System.Drawing.Bitmap` dönüşümü (`BitmapConverter.ToBitmap`) |
| **Haar Cascade Modeli** | OpenCV 4.x | `Models/haarcascade_frontalface_default.xml` (ön yüz algılama modeli) |

> Uygulamada yukarıdaki üç NuGet paketi dışında hiçbir harici paket, bulut servisi, derin öğrenme/ONNX modeli, API anahtarı veya internet bağlantısı kullanılmamaktadır.

---

## Uygulamanın Temel Özellikleri

1. **Kamera ve Resim Dosyası Desteği:**
   - **Kamera Başlat / Kamera Durdur:** Kamera yalnızca kullanıcı **"Kamera Başlat"** butonuna bastığında açılır; arka plan iş parçacığında (`Task` + `CancellationToken`) kareler okunur ve arayüz donmadan `PictureBox` üzerinde canlı gösterilir.
   - **Görüntü Seç:** `.jpg`, `.jpeg`, `.png`, `.bmp` dosyaları seçilerek yüz algılama ve tanıma yapılır. Türkçe karakterli dosya yollarında sorun yaşanmaması için `File.ReadAllBytes` + `Cv2.ImDecode` kullanılır.
2. **Haar Cascade ile Çoklu Yüz Algılama:**
   - Gri tonlama (`CvtColor`) ve histogram eşitleme (`EqualizeHist`) sonrasında `CascadeClassifier.DetectMultiScale` ile aynı karedeki **birden fazla yüz** algılanır ve dikdörtgen içine alınır.
3. **LBPH ile Yerel Yüz Tanıma ve Güven Skoru Gösterimi:**
   - `OpenCvSharp.Face.LBPHFaceRecognizer` kullanılır.
   - Algılanan yüzler `100x100` piksel gri tonlamalı ve histogram eşitlenmiş biçime dönüştürülerek tahmin edilir.
   - LBPH mesafe değeri eşik (`70.0`) altındaysa **yeşil dikdörtgen** ve etiket + güven yüzdesi (`Ali (%78)`), eşik üstündeyse **kırmızı dikdörtgen** ve `Bilinmiyor` gösterilir. Model henüz eğitilmemişse **sarı dikdörtgen** ve `Model eğitilmedi` yazılır.
   - Türkçe karakterlerin (`ğ, ş, ı, İ, ö, ü, ç`) bozulmaması için etiket metinleri `Cv2.PutText` yerine **GDI+ (`System.Drawing.Graphics`)** ile çizilir.
4. **Yerel Örnek Ekleme ve Model Eğitimi:**
   - Kameradaki/resimdeki tek yüzden (**"Örnek Ekle"**) veya doğrudan resim dosyasından (**"Dosyadan Örnek Ekle"**) etiket adına göre örnek kaydedilir.
   - Eğitim yalnızca **en az 2 farklı etiket** ve **her etikette en az 5 örnek** olduğunda başlatılır; aksi durumda kullanıcıya hangi etikette kaç örnek eksik olduğu anlaşılır biçimde bildirilir.
   - **"Tüm Örnekleri Sil"** butonu onay alarak yerel örnekleri temizler ve modeli sıfırlar.
5. **Kapsamlı Hata Yönetimi:**
   - Model dosyası eksikse, kamera takılı değilse / izni kapalıysa, bozuk resim seçildiyse veya yerel C++ DLL yüklenemediyse uygulama **çökmez**; kullanıcıya Türkçe uyarı verir.

---

## Kurulum ve Çalıştırma Adımları

### 1. Depoyu Klonlama

```powershell
git clone https://github.com/Mehmet-ali4/YMH219-FaceRecognition.git
cd YMH219-FaceRecognition
```

### 2. Haar Cascade Model Dosyası (`Models/haarcascade_frontalface_default.xml`)

Model dosyası repoda `Models/haarcascade_frontalface_default.xml` konumunda yer alır ve `.csproj` içindeki `CopyToOutputDirectory=PreserveNewest` ayarı sayesinde derleme sırasında otomatik olarak çıktı klasörüne (`bin/Debug/net8.0-windows/Models/`) kopyalanır.

Dosya silinmişse OpenCV'nin resmi GitHub deposundan şu PowerShell komutuyla tekrar indirilebilir:

```powershell
New-Item -ItemType Directory -Force -Path "Models" | Out-Null
Invoke-WebRequest -Uri "https://raw.githubusercontent.com/opencv/opencv/4.x/data/haarcascades/haarcascade_frontalface_default.xml" -OutFile "Models\haarcascade_frontalface_default.xml"
```

### 3. Komut Satırından Derleme ve Çalıştırma

```powershell
dotnet restore
dotnet build
dotnet run
```

### 4. Visual Studio ile Çalıştırma

1. `YMH219-FaceRecognition.sln` dosyasını **Visual Studio 2022** (`.NET masaüstü geliştirme` iş yükü kurulu) ile açın.
2. Çözüm Gezgini'nde `Models/haarcascade_frontalface_default.xml` dosyasının mevcut olduğunu doğrulayın.
3. **F5** (veya **Başlat**) tuşuna basarak uygulamayı çalıştırın.

### 5. Kamera İzni (Windows 10 / 11)

Kamera açılmazsa Windows kamera erişim izninin açık olduğundan emin olun:
- **Ayarlar > Gizlilik ve güvenlik > Kamera** bölümüne gidin.
- **"Kamera erişimi"** ve **"Masaüstü uygulamalarının kameranıza erişmesine izin verin"** seçeneklerini **Açık** konuma getirin.

### 6. Örnek Ekleme ve Model Eğitimi Adımları

1. Sağdaki **"Etiket"** kutusuna birinci kişinin adını yazın (örn. `Ali`).
2. **"Kamera Başlat"** veya **"Görüntü Seç"** ile ekranda **tek bir yüz** göründüğünden emin olun ve farklı açı/ifade ile en az **5 kez "Örnek Ekle"** butonuna basın (veya **"Dosyadan Örnek Ekle"** ile tek yüz içeren fotoğraflar seçin).
3. **"Etiket"** kutusuna ikinci kişinin adını yazın (örn. `Ayşe`) ve onun için de en az **5 örnek** ekleyin.
4. **"Modeli Eğit"** butonuna basın. Eğitim tamamlandığında model durumu yeşile döner (`Model durumu: Eğitildi (2 etiket, 10 örnek)`).
5. Kamerayı başlatın veya yeni bir fotoğraf seçin; algılanan yüzlerin üzerinde etiket ve güven skoru (`Tahmin: Ali | Güven: %78 (mesafe 22,0)`) görüntülenecektir.

### 7. Olası `DllNotFoundException` (`OpenCvSharpExtern`) Çözümü

`OpenCvSharpExtern.dll yüklenemedi` hatası alırsanız sisteminizde Visual C++ çalışma zamanı kütüphaneleri eksiktir:
- Microsoft'un resmi sayfasından **Microsoft Visual C++ Redistributable (x64, 2015–2022)** paketini indirip kurun ve bilgisayarınızı/uygulamayı yeniden başlatın.

---

## Ekran Görüntüleri

> Not: Ekran görüntüleri yalnızca öğrencinin kendi yüzü veya açık izni alınmış gönüllü örneklerle oluşturulmuştur.

### 1. Resim Modunda Yüz Algılama, Dikdörtgen, Etiket ve Güven Skoru

![Resim Modunda Yüz Algılama ve Tanıma](docs/screenshots/image-recognition.png)

### 2. Kamera / Eğitim ve Örnek Ekleme Ekranı

![Kamera ve Eğitim Ekranı](docs/screenshots/camera-training.png)

---

## Kapsam, Güvenlik Sınırı ve Gizlilik Notu

> **Kapsam ve Güvenlik Sınırı:**  
> Bu uygulama yalnızca **Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında, **yerel ve gönüllü örneklerle** yüz algılama ve temel yüz tanıma kavramlarını göstermek amacıyla geliştirilmiştir.
> - Uygulamada **hiçbir ağ erişimi** (`HttpClient`, `Socket`, `WebClient` vb.) yoktur; görüntüler hiçbir yere gönderilmez.
> - Kamera **asla otomatik açılmaz**; yalnızca kullanıcı **"Kamera Başlat"** butonuna bastığında açılır ve kamera açıkken üstte kırmızı **"● KAMERA AÇIK"** göstergesi yer alır.
> - Uygulama gizli/arka planda çalışmaz, sistem tepsisine gizlenmez, video kaydı veya ekran görüntüsü almaz.
> - Kullanıcı **"Örnek Ekle"** veya **"Dosyadan Örnek Ekle"** butonuna basmadıkça hiçbir görüntü veya yüz diske kaydedilmez; tanınmayan yüzler saklanmaz.

### Veri Gizliliği ve `.gitignore`

- Eklenen yüz örnekleri proje klasörüne **yazılmaz**; işletim sisteminin kullanıcıya özel yerel uygulama verisi klasörüne kaydedilir:
  `%LOCALAPPDATA%\YMH219-FaceRecognition\FaceData\<Etiket>\*.png`
- Arayüzdeki **"Veri klasörü"** bağlantısına tıklanarak bu klasör dosya gezgininde açılabilir ve **"Tüm Örnekleri Sil"** butonuyla tüm örnekler kalıcı olarak silinebilir.
- Yüz örnekleri ve olası eğitilmiş model çıktıları `.gitignore` ile engellenmiştir; **public GitHub deposuna hiçbir kişisel yüz verisi yüklenmez.**
- `Models/haarcascade_frontalface_default.xml` dosyası OpenCV'nin açık kaynaklı (Intel License Agreement / BSD uyumlu) hazır ön yüz algılama modelidir; kişisel veri içermez.

---

## Bilinen Sınırlamalar

1. **Klasik Yöntemler (Haar Cascade + LBPH):** Derin öğrenme yerine klasik görüntü işleme yöntemleri kullanıldığından yoğun ışık değişimleri, gölgeler, başın aşırı sağa/sola dönmesi (profil açısı), güneş gözlüğü veya maske doğruluk oranını düşürür.
2. **Küçük Örnek Kümesi:** LBPH en yakın komşu histogram mesafesiyle çalıştığından az sayıda veya hep aynı açıdan alınmış örneklerle eğitildiğinde yanlış eşleşme yapabilir. Farklı ışık ve ifadelerle örnek eklenmesi önerilir.
3. **Platform Bağımlılığı:** `net8.0-windows` (Windows Forms) ve `OpenCvSharp4.runtime.win` (DirectShow kamera arka ucu) kullanıldığı için uygulama **yalnızca Windows (64-bit)** işletim sisteminde çalışır.
