namespace FaceRecognitionApp;

/// <summary>
/// Seçilen dosya okunamadığında veya geçerli bir resim olmadığında fırlatılır.
/// </summary>
public sealed class InvalidImageException : Exception
{
    public InvalidImageException(string message)
        : base(message)
    {
    }

    public InvalidImageException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
