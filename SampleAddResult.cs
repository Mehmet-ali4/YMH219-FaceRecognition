namespace FaceRecognitionApp;

/// <summary>
/// Örnek ekleme isteğinin sonucu. Yalnızca tam olarak bir yüz varsa örnek kaydedilir.
/// </summary>
public enum SampleAddResult
{
    /// <summary>Örnek başarıyla kaydedildi.</summary>
    Added,

    /// <summary>Görüntüde yüz bulunamadı, kayıt yapılmadı.</summary>
    NoFace,

    /// <summary>Birden fazla yüz var; hangisinin kaydedileceği belirsiz olduğu için kayıt yapılmadı.</summary>
    MultipleFaces,

    /// <summary>Henüz işlenmiş bir kare/görüntü yok.</summary>
    NoFrame
}
