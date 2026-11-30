namespace FaceRecognitionApp;

/// <summary>
/// Uygulamanın o anki çalışma modu. Butonların etkinliği ve
/// üstteki durum göstergesi bu moda göre belirlenir.
/// </summary>
public enum AppMode
{
    /// <summary>Kamera kapalı, görüntü yüklenmemiş.</summary>
    Idle,

    /// <summary>Kamera açık, kareler canlı işleniyor.</summary>
    CameraRunning,

    /// <summary>Dosyadan bir resim yüklenmiş ve işlenmiş.</summary>
    ImageLoaded
}
