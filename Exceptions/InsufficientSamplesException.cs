namespace FaceRecognitionApp;

/// <summary>
/// Eğitim için yeterli etiket veya örnek olmadığında fırlatılır
/// (en az 2 etiket ve her etikette en az 5 örnek kuralı).
/// </summary>
public sealed class InsufficientSamplesException : Exception
{
    public InsufficientSamplesException(string message)
        : base(message)
    {
    }
}
