namespace FaceRecognitionApp;

/// <summary>
/// Bir karede algılanan tek bir yüzün bilgisi (konum + tahmin sonucu).
/// </summary>
public sealed class DetectedFace
{
    /// <summary>Yüzün görüntü üzerindeki dikdörtgen bölgesi (orijinal piksel koordinatları).</summary>
    public Rectangle Bounds { get; init; }

    /// <summary>Tahmin edilen etiket; tanınmadıysa "Bilinmiyor", model yoksa "Model eğitilmedi".</summary>
    public string Label { get; init; } = AppConstants.LabelUnknown;

    /// <summary>
    /// LBPH mesafesi (DÜŞÜK = daha iyi eşleşme). Tahmin yapılmadıysa double.NaN.
    /// </summary>
    public double Confidence { get; init; } = double.NaN;

    /// <summary>Mesafe eşiğin altındaysa (yani yüz tanındıysa) true.</summary>
    public bool IsKnown { get; init; }

    /// <summary>Tanıma tahmini yapıldı mı? (Model eğitilmemişse false.)</summary>
    public bool HasPrediction => !double.IsNaN(Confidence);

    /// <summary>Mesafenin kullanıcıya gösterilen yüzde karşılığı.</summary>
    public double ConfidencePercent => HasPrediction ? AppConstants.DistanceToPercent(Confidence) : 0.0;

    /// <summary>
    /// Resim üzerine ve listeye yazılan kısa metin. Örnek: "Ali (%78)".
    /// </summary>
    public string GetDisplayText()
    {
        if (!HasPrediction)
        {
            return Label;
        }

        return IsKnown
            ? string.Format(AppConstants.DisplayCulture, AppConstants.KnownFaceTextFormat, Label, ConfidencePercent)
            : string.Format(AppConstants.DisplayCulture, AppConstants.UnknownFaceTextFormat, Label, Confidence);
    }

    /// <summary>
    /// Sonuç alanındaki ayrıntılı metin. Örnek: "Tahmin: Ali | Güven: %78 (mesafe 22,0)".
    /// </summary>
    public string GetPredictionText()
    {
        if (!HasPrediction)
        {
            return AppConstants.PredictionNotTrainedText;
        }

        return string.Format(
            AppConstants.DisplayCulture,
            AppConstants.PredictionTextFormat,
            Label,
            ConfidencePercent,
            Confidence);
    }
}
