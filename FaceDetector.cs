using OpenCvSharp;
using CvRect = OpenCvSharp.Rect;
using CvSize = OpenCvSharp.Size;

namespace FaceRecognitionApp;

/// <summary>
/// OpenCV CascadeClassifier (Haar cascade) sarmalayıcısı.
/// Görevi yalnızca bir karede yüz bölgelerini bulmaktır; kim olduğunu bilmez.
/// </summary>
public sealed class FaceDetector : IDisposable
{
    private readonly CascadeClassifier _classifier;

    // CascadeClassifier aynı anda iki iş parçacığından kullanılmamalı
    // (kamera iş parçacığı + "Dosyadan Örnek Ekle"), bu yüzden kilitlenir.
    private readonly object _sync = new();
    private bool _disposed;

    /// <summary>
    /// Model dosyasını yükler.
    /// </summary>
    /// <param name="modelPath">haarcascade_frontalface_default.xml dosyasının yolu.</param>
    /// <exception cref="ModelNotFoundException">Dosya yoksa veya okunamazsa.</exception>
    public FaceDetector(string modelPath)
    {
        if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(modelPath))
        {
            throw new ModelNotFoundException(modelPath);
        }

        _classifier = new CascadeClassifier();

        // Önce normal yükleme denenir
        bool loaded = _classifier.Load(modelPath);

        // Yol Türkçe karakter içeriyorsa OpenCV dosyayı açamayabilir;
        // bu durumda XML içeriği belleğe okunup oradan yüklenir.
        if (!loaded || _classifier.Empty())
        {
            loaded = TryLoadFromMemory(modelPath);
        }

        if (!loaded || _classifier.Empty())
        {
            _classifier.Dispose();
            throw new ModelNotFoundException(modelPath);
        }
    }

    /// <summary>
    /// Karedeki yüzleri bulur: gri tonlama → histogram eşitleme → DetectMultiScale.
    /// </summary>
    /// <param name="frame">BGR veya gri kare. Bu metot kareyi değiştirmez.</param>
    /// <returns>Soldan sağa sıralı yüz dikdörtgenleri (orijinal kare koordinatlarında).</returns>
    public Rectangle[] Detect(Mat frame)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (frame is null || frame.Empty())
        {
            return Array.Empty<Rectangle>();
        }

        using Mat gray = ImageHelper.ToGrayscale(frame);

        // Çok büyük fotoğraflarda algılama yavaşlar; geçici olarak küçültülür
        double scale = gray.Cols > AppConstants.DetectionMaxImageWidth
            ? (double)AppConstants.DetectionMaxImageWidth / gray.Cols
            : 1.0;

        using var work = new Mat();
        if (scale < 1.0)
        {
            Cv2.Resize(gray, work, new CvSize(), scale, scale, InterpolationFlags.Area);
        }
        else
        {
            gray.CopyTo(work);
        }

        // Işık farklılıklarını azaltmak için histogram eşitleme
        Cv2.EqualizeHist(work, work);

        CvRect[] found;
        lock (_sync)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            found = _classifier.DetectMultiScale(
                work,
                AppConstants.DetectionScaleFactor,
                AppConstants.DetectionMinNeighbors,
                HaarDetectionTypes.ScaleImage,
                new CvSize(AppConstants.DetectionMinFaceSize, AppConstants.DetectionMinFaceSize));
        }

        // Küçültülmüş koordinatlar orijinal boyuta geri çevrilir
        return found
            .Select(r => new Rectangle(
                (int)Math.Round(r.X / scale),
                (int)Math.Round(r.Y / scale),
                (int)Math.Round(r.Width / scale),
                (int)Math.Round(r.Height / scale)))
            .OrderBy(r => r.X)
            .ToArray();
    }

    /// <summary>
    /// XML dosyasını .NET ile okuyup OpenCV'ye bellekten verir (Türkçe karakterli yollar için).
    /// </summary>
    private bool TryLoadFromMemory(string modelPath)
    {
        try
        {
            string xml = File.ReadAllText(modelPath);
            using var storage = new FileStorage(xml, FileStorage.Modes.Read | FileStorage.Modes.Memory);
            using FileNode? node = storage.GetFirstTopLevelNode();
            return node is not null && _classifier.Read(node) && !_classifier.Empty();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or OpenCvSharpException)
        {
            return false;
        }
    }

    public void Dispose()
    {
        lock (_sync)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _classifier.Dispose();
        }
    }
}
