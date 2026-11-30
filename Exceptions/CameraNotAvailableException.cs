namespace FaceRecognitionApp;

/// <summary>
/// Kamera açılamadığında (takılı değil, kullanımda veya izin verilmemiş) fırlatılır.
/// </summary>
public sealed class CameraNotAvailableException : Exception
{
    public CameraNotAvailableException()
        : base(AppConstants.MsgCameraNotFound)
    {
    }

    public CameraNotAvailableException(Exception innerException)
        : base(AppConstants.MsgCameraNotFound, innerException)
    {
    }
}
