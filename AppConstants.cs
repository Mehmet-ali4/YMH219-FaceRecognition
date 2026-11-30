using System.Globalization;

namespace FaceRecognitionApp;

/// <summary>
/// Uygulama genelindeki tüm sabitler. Kodda "sihirli sayı/metin" kalmaması için
/// değiştirilebilecek her değer burada tek bir yerde tutulur.
/// </summary>
public static class AppConstants
{
    // ------------------------------------------------------------------
    // Dosya ve klasör yolları
    // ------------------------------------------------------------------

    /// <summary>Haar cascade dosyalarının bulunduğu klasör (çıktı klasörüne kopyalanır).</summary>
    public const string ModelsFolderName = "Models";

    /// <summary>OpenCV'nin hazır ön yüz (frontal face) Haar cascade dosyası.</summary>
    public const string CascadeFileName = "haarcascade_frontalface_default.xml";

    /// <summary>LocalApplicationData altındaki uygulama klasörü.</summary>
    public const string AppDataFolderName = "YMH219-FaceRecognition";

    /// <summary>Yüz örneklerinin tutulduğu alt klasör (repoya girmez).</summary>
    public const string FaceDataFolderName = "FaceData";

    /// <summary>Örnek dosyalarının uzantısı (kayıpsız PNG).</summary>
    public const string SampleFileExtension = ".png";

    /// <summary>Örnek dosyası arama deseni.</summary>
    public const string SampleSearchPattern = "*" + SampleFileExtension;

    /// <summary>
    /// Cascade dosyasının tam yolu. Mutlak yol yazılmaz; uygulamanın çalıştığı
    /// klasör (bin/...) AppContext.BaseDirectory ile bulunur.
    /// </summary>
    public static string CascadePath =>
        Path.Combine(AppContext.BaseDirectory, ModelsFolderName, CascadeFileName);

    /// <summary>
    /// Yüz örneklerinin kaydedildiği klasör:
    /// %LOCALAPPDATA%\YMH219-FaceRecognition\FaceData
    /// Yol, Windows özel klasör API'siyle üretilir (mutlak yol yazılmaz).
    /// </summary>
    public static string FaceDataPath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            AppDataFolderName,
            FaceDataFolderName);

    /// <summary>Görüntü seçme penceresinde izin verilen dosya türleri.</summary>
    public const string ImageFileFilter =
        "Resim dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

    // ------------------------------------------------------------------
    // Yüz algılama (Haar cascade) ayarları
    // ------------------------------------------------------------------

    /// <summary>DetectMultiScale ölçek adımı: her taramada pencere %10 büyütülür.</summary>
    public const double DetectionScaleFactor = 1.1;

    /// <summary>Bir adayın yüz sayılması için gereken komşu tespit sayısı (yüksek = daha az yanlış alarm).</summary>
    public const int DetectionMinNeighbors = 5;

    /// <summary>Algılanacak en küçük yüz kenarı (piksel, algılama görüntüsünde).</summary>
    public const int DetectionMinFaceSize = 50;

    /// <summary>
    /// Çok büyük fotoğraflar algılamadan önce bu genişliğe küçültülür (hız için).
    /// Bulunan dikdörtgenler orijinal boyuta geri ölçeklenir.
    /// </summary>
    public const int DetectionMaxImageWidth = 1280;

    // ------------------------------------------------------------------
    // Tanıma (LBPH) ayarları
    // ------------------------------------------------------------------

    /// <summary>Örnek yüzlerin ön işleme sonrası sabit boyutu (piksel, kare).</summary>
    public const int FaceSampleSize = 100;

    /// <summary>Eğitim için gereken en az farklı etiket (kişi) sayısı.</summary>
    public const int MinLabelCount = 2;

    /// <summary>Eğitim için her etikette gereken en az örnek sayısı.</summary>
    public const int MinSamplesPerLabel = 5;

    /// <summary>
    /// Tanınma eşiği (LBPH mesafesi).
    /// LBPH'nin döndürdüğü "confidence" aslında histogramlar arası bir MESAFEDİR:
    /// 0 = birebir aynı, değer büyüdükçe benzerlik azalır. Bu yüzden DÜŞÜK değer iyidir.
    /// Mesafe bu eşiğe eşit veya küçükse etiket gösterilir, büyükse "Bilinmiyor" yazılır.
    /// Az örnekle yanlış tanıma oluyorsa eşiği düşürün (örn. 60), tanımıyorsa yükseltin (örn. 80).
    /// </summary>
    public const double RecognitionThreshold = 70.0;

    /// <summary>Yüzde dönüşümünde kullanılan üst mesafe sınırı.</summary>
    public const double MaxDistanceForPercent = 100.0;

    /// <summary>
    /// LBPH mesafesini kullanıcıya gösterilecek yaklaşık "güven yüzdesine" çevirir.
    /// Formül: güven% = 100 - mesafe (0 ile 100 arasına sınırlanır).
    /// Örnek: mesafe 22,0 → %78; mesafe 70 (eşik) → %30; mesafe ≥ 100 → %0.
    /// Bu bir olasılık değil, yalnızca anlaşılır bir gösterim ölçeğidir.
    /// </summary>
    public static double DistanceToPercent(double distance) =>
        Math.Clamp(MaxDistanceForPercent - distance, 0.0, 100.0);

    // ------------------------------------------------------------------
    // Etiket (kişi adı) kuralları
    // ------------------------------------------------------------------

    /// <summary>Etiket en fazla bu kadar karakter olabilir.</summary>
    public const int MaxLabelLength = 30;

    /// <summary>İzin verilen karakterler: harf (Türkçe dahil), rakam, boşluk ve tire.</summary>
    public const string LabelPattern = @"^[\p{L}0-9 \-]+$";

    // ------------------------------------------------------------------
    // Kamera ayarları
    // ------------------------------------------------------------------

    /// <summary>Kullanılacak kamera numarası (0 = varsayılan kamera).</summary>
    public const int CameraIndex = 0;

    /// <summary>İstenen kare genişliği.</summary>
    public const int CameraFrameWidth = 640;

    /// <summary>İstenen kare yüksekliği.</summary>
    public const int CameraFrameHeight = 480;

    /// <summary>Art arda bu kadar kare okunamazsa kamera hatası bildirilir.</summary>
    public const int CameraMaxConsecutiveReadFailures = 100;

    /// <summary>Başarısız kare okumasından sonra bekleme süresi (ms).</summary>
    public const int CameraRetryDelayMs = 20;

    /// <summary>Kamera durdurulurken arka plan iş parçacığının bitmesi için beklenecek en uzun süre.</summary>
    public static readonly TimeSpan CameraStopTimeout = TimeSpan.FromSeconds(3);

    // ------------------------------------------------------------------
    // Çizim (FaceAnnotator) ayarları ve renkler
    // ------------------------------------------------------------------

    /// <summary>Tanınan yüz dikdörtgeni rengi.</summary>
    public static readonly Color KnownFaceColor = Color.LimeGreen;

    /// <summary>Tanınmayan ("Bilinmiyor") yüz dikdörtgeni rengi.</summary>
    public static readonly Color UnknownFaceColor = Color.Red;

    /// <summary>Model eğitilmemişken yalnızca algılanan yüz dikdörtgeni rengi.</summary>
    public static readonly Color UntrainedFaceColor = Color.Gold;

    /// <summary>Yeşil/sarı zemin üzerindeki etiket yazı rengi.</summary>
    public static readonly Color LabelTextDarkColor = Color.Black;

    /// <summary>Kırmızı zemin üzerindeki etiket yazı rengi.</summary>
    public static readonly Color LabelTextLightColor = Color.White;

    /// <summary>Etiket yazı tipi (GDI+ ile çizilir, Türkçe karakterler bozulmaz).</summary>
    public const string LabelFontFamily = "Segoe UI";

    /// <summary>En küçük etiket yazı boyutu (piksel).</summary>
    public const float MinLabelFontSize = 14f;

    /// <summary>Yazı boyutu = resim genişliği / bu değer (büyük resimlerde büyür).</summary>
    public const float LabelFontSizeDivisor = 45f;

    /// <summary>En ince dikdörtgen kalınlığı (piksel).</summary>
    public const float MinBoxThickness = 2f;

    /// <summary>Dikdörtgen kalınlığı = resim genişliği / bu değer.</summary>
    public const float BoxThicknessDivisor = 300f;

    // ------------------------------------------------------------------
    // Durum göstergesi renkleri
    // ------------------------------------------------------------------

    public static readonly Color IdleIndicatorColor = Color.DimGray;
    public static readonly Color CameraIndicatorColor = Color.Red;
    public static readonly Color ImageIndicatorColor = Color.SteelBlue;
    public static readonly Color ErrorIndicatorColor = Color.DarkOrange;
    public static readonly Color ModelTrainedColor = Color.DarkGreen;
    public static readonly Color ModelNotTrainedColor = Color.DarkRed;

    // ------------------------------------------------------------------
    // Görüntülenen metin biçimleri
    // ------------------------------------------------------------------

    /// <summary>Sayı biçimlendirmesi için Türkçe kültür (ondalık ayırıcı virgül).</summary>
    public static readonly CultureInfo DisplayCulture = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>Tanınmayan yüz etiketi.</summary>
    public const string LabelUnknown = "Bilinmiyor";

    /// <summary>Model eğitilmemişken yüz üzerinde gösterilen metin.</summary>
    public const string LabelModelNotTrained = "Model eğitilmedi";

    /// <summary>Tanınan yüz için resim üzerindeki/listedeki metin. {0}=etiket, {1}=güven%.</summary>
    public const string KnownFaceTextFormat = "{0} (%{1:0})";

    /// <summary>Tanınmayan yüz metni. {0}="Bilinmiyor", {1}=mesafe.</summary>
    public const string UnknownFaceTextFormat = "{0} (mesafe {1:0.0})";

    /// <summary>Sonuç alanındaki ayrıntılı metin. {0}=etiket, {1}=güven%, {2}=mesafe.</summary>
    public const string PredictionTextFormat = "Tahmin: {0} | Güven: %{1:0} (mesafe {2:0.0})";

    /// <summary>Model eğitilmemişken sonuç alanı metni.</summary>
    public const string PredictionNotTrainedText = "Tahmin: - | Model eğitilmedi (yalnızca algılama)";

    /// <summary>Hiç yüz yokken sonuç alanı metni.</summary>
    public const string PredictionEmptyText = "Tahmin: - | Güven: -";

    /// <summary>Birden çok yüz varken sonuç metnine eklenen not. {0}=diğer yüz sayısı.</summary>
    public const string PredictionMoreFacesFormat = " (+{0} yüz daha)";

    /// <summary>Yüz listesi satırı. {0}=sıra no, {1}=yüz metni. Örnek: "Yüz 1: Ali (%78)".</summary>
    public const string FaceListItemFormat = "Yüz {0}: {1}";

    /// <summary>Etiket özeti satırı. {0}=etiket, {1}=örnek sayısı. Örnek: "Ali: 12".</summary>
    public const string LabelSummaryItemFormat = "{0}: {1}";

    /// <summary>Yetersiz örnekli etiket satırına eklenen not. {0}=gereken sayı.</summary>
    public const string LabelSummaryMissingFormat = "  (en az {0} gerekli)";

    // ------------------------------------------------------------------
    // Arayüz metinleri
    // ------------------------------------------------------------------

    public const string FormTitle = "OpenCV ile Yüz Algılama ve Tanıma - Eğitsel Uygulama";

    public const string PrivacyNotice =
        "Bu uygulama yalnızca ders kapsamında, yerel ve gönüllü örneklerle çalışır. Görüntüler ağa gönderilmez.";

    public const string ModeIdleText = "○ HAZIR";
    public const string ModeCameraText = "● KAMERA AÇIK";
    public const string ModeImageText = "🖼 GÖRÜNTÜ MODU";
    public const string ModeErrorText = "⚠ MODEL YOK";

    public const string ModelStateNotTrained = "Model durumu: Eğitilmedi";
    public const string ModelStateTrainedFormat = "Model durumu: Eğitildi ({0} etiket, {1} örnek)";
    public const string ModelStateOutdatedSuffix = " - yeni örnekler için yeniden eğitin";

    public const string DataFolderTextFormat = "Veri klasörü (tıklayın): {0}";

    public const string CaptionError = "Hata";
    public const string CaptionWarning = "Uyarı";
    public const string CaptionInfo = "Bilgi";
    public const string CaptionConfirm = "Onay";

    // ------------------------------------------------------------------
    // Durum çubuğu ve hata mesajları
    // ------------------------------------------------------------------

    public const string MsgReady = "Hazır. Kamera yalnızca 'Kamera Başlat' butonuna basıldığında açılır.";
    public const string MsgCameraOpening = "Kamera açılıyor...";
    public const string MsgCameraStarted = "Kamera açık. Yüzler canlı olarak algılanıyor.";
    public const string MsgCameraStopped = "Kamera durduruldu ve serbest bırakıldı.";

    public const string MsgCameraNotFound =
        "Kamera bulunamadı veya erişilemiyor. Kameranın takılı olduğundan ve Windows Ayarlar > " +
        "Gizlilik ve güvenlik > Kamera altında masaüstü uygulamalarına izin verildiğinden emin olun.";

    public const string MsgCameraReadFailed =
        "Kameradan görüntü alınamıyor. Kamera başka bir uygulama tarafından kullanılıyor olabilir " +
        "veya bağlantısı kesilmiş olabilir. Kamera durduruldu.";

    public const string MsgModelNotFoundFormat =
        "Yüz algılama model dosyası bulunamadı veya okunamadı:\n{0}\n\n" +
        "'haarcascade_frontalface_default.xml' dosyasını projedeki Models klasörüne koyup projeyi yeniden derleyin. " +
        "Algılama gerektiren işlevler devre dışı bırakıldı.";

    public const string MsgNativeLibraryError =
        "OpenCV yerel kütüphanesi (OpenCvSharpExtern.dll) yüklenemedi.\n\n" +
        "Microsoft Visual C++ Redistributable (x64, 2015-2022) paketini kurun ve uygulamayı " +
        "64 bit olarak çalıştırdığınızdan emin olun.";

    public const string MsgInvalidImage = "Seçilen dosya geçerli bir resim değil veya bozuk.";
    public const string MsgImageReadError = "Resim dosyası okunamadı (dosya kullanımda veya erişim izni yok).";
    public const string MsgNoFaceFound = "Yüz bulunamadı.";
    public const string MsgFacesFoundFormat = "{0} yüz algılandı.";

    public const string MsgInvalidLabel =
        "Lütfen geçerli bir etiket (ad) girin. Etiket boş olamaz; yalnızca harf, rakam, boşluk ve tire " +
        "içerebilir ve en fazla 30 karakter olabilir.";

    public const string MsgSampleAddedFormat = "'{0}' etiketine örnek eklendi. Toplam: {1}";
    public const string MsgNoFaceForSample = "Örnek eklenemedi: görüntüde yüz bulunamadı.";
    public const string MsgMultipleFacesForSample =
        "Örnek eklenemedi: birden fazla yüz algılandı. Örnek eklerken karede yalnızca bir kişi olmalı.";
    public const string MsgNoFrameForSample = "Örnek eklemek için önce kamerayı başlatın veya bir görüntü seçin.";

    public const string MsgInsufficientSamplesFormat =
        "Eğitim için en az {0} farklı etiket ve her etikette en az {1} örnek gerekir.";
    public const string MsgInsufficientLabelsDetailFormat = "Şu an {0} etiket var.";
    public const string MsgInsufficientSamplesDetailFormat = "Örneği eksik etiketler: {0}";

    public const string MsgTrainingSucceededFormat = "Model eğitildi: {0} etiket, {1} örnek.";
    public const string MsgSamplesFoundOnStartup =
        "Kayıtlı örnekler bulundu. 'Modeli Eğit' butonuyla modeli eğitebilirsiniz.";

    public const string MsgDiskError =
        "Veri klasörüne yazılamadı/okunamadı. Disk dolu olabilir veya erişim izni olmayabilir.";

    public const string MsgConfirmClearAll =
        "Tüm yüz örnekleri kalıcı olarak silinecek ve model sıfırlanacak. Devam edilsin mi?";
    public const string MsgAllSamplesCleared = "Tüm örnekler silindi, model sıfırlandı.";

    public const string MsgUnexpectedError = "Beklenmeyen bir hata oluştu. Uygulama çalışmaya devam ediyor.";
    public const string MsgFrameProcessingErrorFormat = "Kare işlenirken hata: {0}";
}
