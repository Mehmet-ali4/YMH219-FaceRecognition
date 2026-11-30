namespace FaceRecognitionApp;

/// <summary>
/// Haar cascade model dosyası bulunamadığında veya okunamadığında fırlatılır.
/// </summary>
public sealed class ModelNotFoundException : Exception
{
    /// <summary>Aranan model dosyasının yolu.</summary>
    public string ModelPath { get; }

    public ModelNotFoundException(string modelPath)
        : base(string.Format(AppConstants.MsgModelNotFoundFormat, modelPath))
    {
        ModelPath = modelPath;
    }
}
