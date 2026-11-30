using OpenCvSharp;

namespace FaceRecognitionApp;

/// <summary>
/// Algılama (FaceDetector) ve tanıma (FaceRecognizerService) adımlarını birleştirir.
/// Form bu sınıfı çağırır; böylece görüntü işleme mantığı arayüzden ayrı kalır.
/// Örnek ekleyebilmek için son işlenen kareyi ve yüz konumlarını hafızada tutar
/// (diske YAZMAZ; yalnızca kullanıcı "Örnek Ekle"ye basınca kayıt yapılır).
/// </summary>
public sealed class FaceAnalyzer : IDisposable
{
    private readonly FaceDetector _detector;
    private readonly FaceRecognizerService _recognizer;

    // Son kare kamera iş parçacığında yazılıp arayüz iş parçacığında okunur
    private readonly object _sync = new();
    private Mat? _lastFrame;
    private Rectangle[] _lastFaceBounds = Array.Empty<Rectangle>();

    public FaceAnalyzer(FaceDetector detector, FaceRecognizerService recognizer)
    {
        _detector = detector;
        _recognizer = recognizer;
    }

    /// <summary>
    /// Karedeki tüm yüzleri bulur ve (model eğitildiyse) her birini etiketler.
    /// </summary>
    public IReadOnlyList<DetectedFace> Analyze(Mat frame)
    {
        Rectangle[] bounds = _detector.Detect(frame);

        var faces = new List<DetectedFace>(bounds.Length);
        foreach (Rectangle rectangle in bounds)
        {
            faces.Add(RecognizeFace(frame, rectangle));
        }

        // "Örnek Ekle" için son kare bellekte saklanır (eski kopya serbest bırakılır)
        lock (_sync)
        {
            _lastFrame?.Dispose();
            _lastFrame = frame.Clone();
            _lastFaceBounds = bounds;
        }

        return faces;
    }

    /// <summary>
    /// Son işlenen karenin bir kopyasını döndürür (yoksa null). Çağıran Dispose etmelidir.
    /// </summary>
    public Mat? GetLastFrameCopy()
    {
        lock (_sync)
        {
            return _lastFrame?.Clone();
        }
    }

    /// <summary>
    /// Son işlenen karede tek yüz varsa onu kırpıp etikete örnek olarak ekler.
    /// </summary>
    public SampleAddResult AddSampleFromLastFrame(string label)
    {
        Mat frame;
        Rectangle[] bounds;
        lock (_sync)
        {
            if (_lastFrame is null)
            {
                return SampleAddResult.NoFrame;
            }

            frame = _lastFrame.Clone();
            bounds = _lastFaceBounds;
        }

        using (frame)
        {
            return AddSampleCore(frame, bounds, label);
        }
    }

    /// <summary>
    /// Dosyadan okunan resimde tek yüz varsa onu kırpıp etikete örnek olarak ekler.
    /// </summary>
    public SampleAddResult AddSampleFromImage(Mat image, string label)
    {
        Rectangle[] bounds = _detector.Detect(image);
        return AddSampleCore(image, bounds, label);
    }

    /// <summary>
    /// Hafızadaki son kareyi temizler (ör. kamera durdurulduğunda).
    /// </summary>
    public void ResetLastFrame()
    {
        lock (_sync)
        {
            _lastFrame?.Dispose();
            _lastFrame = null;
            _lastFaceBounds = Array.Empty<Rectangle>();
        }
    }

    /// <summary>
    /// Tek bir yüz bölgesini tanır ve eşik kuralına göre DetectedFace üretir.
    /// </summary>
    private DetectedFace RecognizeFace(Mat frame, Rectangle bounds)
    {
        using var faceRegion = new Mat(frame, ImageHelper.ToCvRect(bounds, frame));
        (string label, double distance) = _recognizer.Predict(faceRegion);

        if (double.IsNaN(distance))
        {
            // Model eğitilmemiş: yalnızca algılama yapılır
            return new DetectedFace
            {
                Bounds = bounds,
                Label = AppConstants.LabelModelNotTrained,
                Confidence = double.NaN,
                IsKnown = false
            };
        }

        // LBPH mesafesi: DÜŞÜK değer daha iyi eşleşme demektir
        bool isKnown = distance <= AppConstants.RecognitionThreshold;
        return new DetectedFace
        {
            Bounds = bounds,
            Label = isKnown ? label : AppConstants.LabelUnknown,
            Confidence = distance,
            IsKnown = isKnown
        };
    }

    /// <summary>
    /// Yalnızca tam olarak bir yüz varsa kırpıp kaydeder; yoksa nedenini döndürür.
    /// </summary>
    private SampleAddResult AddSampleCore(Mat image, Rectangle[] bounds, string label)
    {
        if (bounds.Length == 0)
        {
            return SampleAddResult.NoFace;
        }

        if (bounds.Length > 1)
        {
            return SampleAddResult.MultipleFaces;
        }

        using var faceRegion = new Mat(image, ImageHelper.ToCvRect(bounds[0], image));
        _recognizer.AddSample(label, faceRegion);
        return SampleAddResult.Added;
    }

    public void Dispose()
    {
        ResetLastFrame();
    }
}
