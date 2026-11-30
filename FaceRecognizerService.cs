using System.Text.RegularExpressions;
using OpenCvSharp;
using OpenCvSharp.Face;
using CvSize = OpenCvSharp.Size;

namespace FaceRecognitionApp;

/// <summary>
/// OpenCV LBPHFaceRecognizer sarmalayıcısı. Örnekleri diske kaydeder,
/// etiket adı ↔ tam sayı kimlik eşlemesini tutar, modeli eğitir ve tahmin yapar.
/// Örnekler: %LOCALAPPDATA%\YMH219-FaceRecognition\FaceData\&lt;Etiket&gt;\*.png
/// </summary>
public sealed class FaceRecognizerService : IDisposable
{
    private static readonly Regex LabelRegex = new(AppConstants.LabelPattern, RegexOptions.Compiled);

    private readonly string _dataDirectory;

    // Kamera iş parçacığı Predict çağırırken arayüz iş parçacığı Train/Clear
    // çağırabilir; paylaşılan alanlar bu kilitle korunur.
    private readonly object _sync = new();

    // LBPH yalnızca tam sayı etiket bilir; adlar bu sözlükle eşlenir.
    private readonly Dictionary<int, string> _idToLabel = new();
    private readonly Dictionary<string, int> _labelToId = new(StringComparer.OrdinalIgnoreCase);

    private LBPHFaceRecognizer? _recognizer;
    private bool _disposed;

    /// <param name="dataDirectory">Örneklerin kaydedileceği klasör.</param>
    public FaceRecognizerService(string dataDirectory)
    {
        _dataDirectory = dataDirectory;
    }

    /// <summary>Örneklerin bulunduğu klasör.</summary>
    public string DataDirectory => _dataDirectory;

    /// <summary>Model eğitildi mi?</summary>
    public bool IsTrained
    {
        get
        {
            lock (_sync)
            {
                return _recognizer is not null;
            }
        }
    }

    /// <summary>Eğitimden sonra yeni örnek eklendiyse true (yeniden eğitim önerilir).</summary>
    public bool HasNewSamplesSinceTraining { get; private set; }

    /// <summary>Son eğitimde kullanılan etiket sayısı.</summary>
    public int TrainedLabelCount { get; private set; }

    /// <summary>Son eğitimde kullanılan toplam örnek sayısı.</summary>
    public int TrainedSampleCount { get; private set; }

    /// <summary>Etiketin baş/son boşluklarını siler ve çoklu boşlukları teke indirir.</summary>
    public static string NormalizeLabel(string? label) =>
        string.Join(' ', (label ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries));

    /// <summary>Etiket boş değil, en fazla 30 karakter ve yalnızca harf-rakam-boşluk-tire mi?</summary>
    public static bool IsValidLabel(string? label)
    {
        string normalized = NormalizeLabel(label);
        return normalized.Length > 0
            && normalized.Length <= AppConstants.MaxLabelLength
            && LabelRegex.IsMatch(normalized);
    }

    /// <summary>
    /// Bir yüz örneğini ön işleyip etiketin klasörüne PNG olarak kaydeder.
    /// Yalnızca kullanıcı "Örnek Ekle" butonuna bastığında çağrılır.
    /// </summary>
    /// <param name="label">Kişi adı (etiket).</param>
    /// <param name="grayFace">Kırpılmış yüz bölgesi (gri veya renkli olabilir; gri tona çevrilir).</param>
    /// <returns>Bu etiketteki güncel örnek sayısı.</returns>
    /// <exception cref="ArgumentException">Etiket geçersizse veya görüntü boşsa.</exception>
    /// <exception cref="IOException">Diske yazılamazsa.</exception>
    public int AddSample(string label, Mat grayFace)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        string normalized = NormalizeLabel(label);
        if (!IsValidLabel(normalized))
        {
            throw new ArgumentException(AppConstants.MsgInvalidLabel, nameof(label));
        }

        if (grayFace is null || grayFace.Empty())
        {
            throw new ArgumentException(AppConstants.MsgNoFaceForSample, nameof(grayFace));
        }

        using Mat prepared = PreprocessFace(grayFace);

        // Türkçe karakterli klasör adlarında (örn. "Ayşe") Cv2.ImWrite başarısız
        // olabileceği için görüntü belleğe PNG olarak kodlanıp .NET ile yazılır.
        Cv2.ImEncode(AppConstants.SampleFileExtension, prepared, out byte[] png);

        string labelDirectory = Path.Combine(_dataDirectory, normalized);
        Directory.CreateDirectory(labelDirectory);

        string fileName = $"{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}"[..28]
            + AppConstants.SampleFileExtension;
        File.WriteAllBytes(Path.Combine(labelDirectory, fileName), png);

        if (IsTrained)
        {
            HasNewSamplesSinceTraining = true;
        }

        return Directory.GetFiles(labelDirectory, AppConstants.SampleSearchPattern).Length;
    }

    /// <summary>
    /// Diskteki etiketleri ve her etiketin örnek sayısını döndürür (ör. Ali → 12).
    /// </summary>
    public IReadOnlyDictionary<string, int> GetLabelSummary()
    {
        var summary = new SortedDictionary<string, int>(
            StringComparer.Create(AppConstants.DisplayCulture, ignoreCase: true));

        if (!Directory.Exists(_dataDirectory))
        {
            return summary;
        }

        foreach (string directory in Directory.GetDirectories(_dataDirectory))
        {
            int count = Directory.GetFiles(directory, AppConstants.SampleSearchPattern).Length;
            if (count > 0)
            {
                summary[Path.GetFileName(directory)] = count;
            }
        }

        return summary;
    }

    /// <summary>
    /// Diskteki tüm örneklerle LBPH modelini eğitir.
    /// Kural: en az 2 etiket ve her etikette en az 5 örnek.
    /// </summary>
    /// <returns>Eğitimde kullanılan toplam örnek sayısı.</returns>
    /// <exception cref="InsufficientSamplesException">Kural sağlanmıyorsa.</exception>
    public int Train()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        // 1) Örnekleri diskten oku (bozuk dosyalar atlanır)
        Dictionary<string, List<Mat>> samplesByLabel = LoadSamplesFromDisk();
        try
        {
            // 2) Yeterlilik kuralını kontrol et
            EnsureEnoughSamples(samplesByLabel);

            // 3) Etiket adlarına sıra ile tam sayı kimlik ver (0, 1, 2 ...)
            var idToLabel = new Dictionary<int, string>();
            var images = new List<Mat>();
            var ids = new List<int>();
            int nextId = 0;
            foreach (KeyValuePair<string, List<Mat>> pair in samplesByLabel.OrderBy(p => p.Key, StringComparer.Ordinal))
            {
                idToLabel[nextId] = pair.Key;
                foreach (Mat image in pair.Value)
                {
                    images.Add(image);
                    ids.Add(nextId);
                }

                nextId++;
            }

            // 4) Yeni modeli eğit (kilit dışında; tahminler bu sırada eski modelle sürer)
            LBPHFaceRecognizer newRecognizer = LBPHFaceRecognizer.Create();
            try
            {
                newRecognizer.Train(images, ids);
            }
            catch
            {
                newRecognizer.Dispose();
                throw;
            }

            // 5) Eski modeli yenisiyle değiştir
            lock (_sync)
            {
                _recognizer?.Dispose();
                _recognizer = newRecognizer;
                _idToLabel.Clear();
                _labelToId.Clear();
                foreach (KeyValuePair<int, string> pair in idToLabel)
                {
                    _idToLabel[pair.Key] = pair.Value;
                    _labelToId[pair.Value] = pair.Key;
                }

                TrainedLabelCount = idToLabel.Count;
                TrainedSampleCount = images.Count;
                HasNewSamplesSinceTraining = false;
            }

            return images.Count;
        }
        finally
        {
            // LBPH eğitimde histogramları kendi içine kopyalar; görüntüler artık serbest bırakılabilir
            foreach (Mat image in samplesByLabel.Values.SelectMany(list => list))
            {
                image.Dispose();
            }
        }
    }

    /// <summary>
    /// Bir yüz bölgesinin kime ait olduğunu tahmin eder.
    /// </summary>
    /// <param name="grayFace">Kırpılmış yüz bölgesi.</param>
    /// <returns>
    /// En yakın etiket ve LBPH mesafesi (DÜŞÜK = daha iyi). Eşik kararı çağırana aittir.
    /// Model eğitilmemişse ("Model eğitilmedi", NaN) döner.
    /// </returns>
    public (string Label, double Confidence) Predict(Mat grayFace)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        using Mat prepared = PreprocessFace(grayFace);
        lock (_sync)
        {
            if (_recognizer is null)
            {
                return (AppConstants.LabelModelNotTrained, double.NaN);
            }

            _recognizer.Predict(prepared, out int id, out double distance);
            string label = _idToLabel.TryGetValue(id, out string? name) ? name : AppConstants.LabelUnknown;
            return (label, distance);
        }
    }

    /// <summary>
    /// Diskteki tüm örnekleri siler ve modeli sıfırlar.
    /// </summary>
    public void ClearAllSamples()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        lock (_sync)
        {
            _recognizer?.Dispose();
            _recognizer = null;
            _idToLabel.Clear();
            _labelToId.Clear();
            TrainedLabelCount = 0;
            TrainedSampleCount = 0;
            HasNewSamplesSinceTraining = false;
        }

        if (Directory.Exists(_dataDirectory))
        {
            Directory.Delete(_dataDirectory, recursive: true);
        }
    }

    /// <summary>
    /// Ön işleme: gri tonlama → sabit boyut (100x100) → histogram eşitleme.
    /// Eğitim ve tahmin aynı işlemden geçtiği için görüntüler karşılaştırılabilir olur.
    /// </summary>
    private static Mat PreprocessFace(Mat face)
    {
        using Mat gray = ImageHelper.ToGrayscale(face);
        var resized = new Mat();
        Cv2.Resize(gray, resized, new CvSize(AppConstants.FaceSampleSize, AppConstants.FaceSampleSize));
        Cv2.EqualizeHist(resized, resized);
        return resized;
    }

    /// <summary>
    /// Her etiket klasöründeki PNG dosyalarını okur ve ön işler.
    /// </summary>
    private Dictionary<string, List<Mat>> LoadSamplesFromDisk()
    {
        var result = new Dictionary<string, List<Mat>>(StringComparer.OrdinalIgnoreCase);
        if (!Directory.Exists(_dataDirectory))
        {
            return result;
        }

        foreach (string directory in Directory.GetDirectories(_dataDirectory))
        {
            var images = new List<Mat>();
            foreach (string file in Directory.GetFiles(directory, AppConstants.SampleSearchPattern))
            {
                try
                {
                    using Mat raw = ImageHelper.LoadImage(file);
                    images.Add(PreprocessFace(raw));
                }
                catch (InvalidImageException)
                {
                    // Bozuk veya okunamayan örnek dosyası eğitime alınmaz
                }
            }

            if (images.Count > 0)
            {
                result[Path.GetFileName(directory)] = images;
            }
        }

        return result;
    }

    /// <summary>
    /// "En az 2 etiket, her etikette en az 5 örnek" kuralını uygular.
    /// </summary>
    private static void EnsureEnoughSamples(Dictionary<string, List<Mat>> samplesByLabel)
    {
        string header = string.Format(
            AppConstants.MsgInsufficientSamplesFormat,
            AppConstants.MinLabelCount,
            AppConstants.MinSamplesPerLabel);

        if (samplesByLabel.Count < AppConstants.MinLabelCount)
        {
            throw new InsufficientSamplesException(
                header + Environment.NewLine +
                string.Format(AppConstants.MsgInsufficientLabelsDetailFormat, samplesByLabel.Count));
        }

        string[] missing = samplesByLabel
            .Where(p => p.Value.Count < AppConstants.MinSamplesPerLabel)
            .Select(p => string.Format(AppConstants.LabelSummaryItemFormat, p.Key, p.Value.Count))
            .ToArray();

        if (missing.Length > 0)
        {
            throw new InsufficientSamplesException(
                header + Environment.NewLine +
                string.Format(AppConstants.MsgInsufficientSamplesDetailFormat, string.Join(", ", missing)));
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
            _recognizer?.Dispose();
            _recognizer = null;
        }
    }
}
