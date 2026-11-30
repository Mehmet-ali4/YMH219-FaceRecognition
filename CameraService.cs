using OpenCvSharp;

namespace FaceRecognitionApp;

/// <summary>
/// Kamerayı yöneten sınıf. Kareler arka plan iş parçacığında okunur ve
/// FrameCaptured olayıyla bildirilir; arayüz donmaz.
/// Kamera yalnızca Start() çağrıldığında (yani "Kamera Başlat" butonuyla) açılır.
/// </summary>
public sealed class CameraService : IDisposable
{
    private readonly int _cameraIndex;
    private CancellationTokenSource? _cancellation;
    private Task? _captureTask;
    private bool _disposed;

    /// <summary>
    /// Yeni bir kare okunduğunda arka plan iş parçacığında tetiklenir.
    /// DİKKAT: Mat, olay işleyicisi döndükten sonra yeniden kullanılır/serbest bırakılır;
    /// saklanmak istenirse Clone() ile kopyalanmalıdır.
    /// </summary>
    public event EventHandler<Mat>? FrameCaptured;

    /// <summary>
    /// Kare okuma sırasında kalıcı bir hata oluştuğunda tetiklenir (mesaj Türkçe).
    /// Bu olaydan sonra okuma döngüsü sona erer.
    /// </summary>
    public event EventHandler<string>? ErrorOccurred;

    /// <param name="cameraIndex">Kamera numarası (0 = varsayılan kamera).</param>
    public CameraService(int cameraIndex)
    {
        _cameraIndex = cameraIndex;
    }

    /// <summary>Kamera akışı başlatılmış mı?</summary>
    public bool IsRunning => _cancellation is not null;

    /// <summary>
    /// Kamerayı açar ve arka planda kare okumaya başlar.
    /// </summary>
    /// <exception cref="CameraNotAvailableException">Kamera açılamazsa (IsOpened false).</exception>
    public void Start()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (IsRunning)
        {
            return;
        }

        // Windows'ta DirectShow (DSHOW) arka ucu hızlı açılır ve yaygın desteklenir
        var capture = new VideoCapture(_cameraIndex, VideoCaptureAPIs.DSHOW);
        if (!capture.IsOpened())
        {
            capture.Dispose();
            throw new CameraNotAvailableException();
        }

        capture.Set(VideoCaptureProperties.FrameWidth, AppConstants.CameraFrameWidth);
        capture.Set(VideoCaptureProperties.FrameHeight, AppConstants.CameraFrameHeight);

        _cancellation = new CancellationTokenSource();
        CancellationToken token = _cancellation.Token;

        // VideoCapture nesnesinin sahipliği okuma döngüsüne geçer; döngü bitince o serbest bırakır
        _captureTask = Task.Factory.StartNew(
            () => CaptureLoop(capture, token),
            token,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default);
    }

    /// <summary>
    /// Akışı durdurur ve arka plan iş parçacığının bitmesini bekler.
    /// </summary>
    /// <returns>İş parçacığı zamanında bittiyse true.</returns>
    public bool Stop()
    {
        if (!IsRunning)
        {
            return true;
        }

        bool finished = true;
        try
        {
            _cancellation!.Cancel();
            if (_captureTask is not null)
            {
                finished = _captureTask.Wait(AppConstants.CameraStopTimeout);
            }
        }
        catch (AggregateException)
        {
            // Döngüdeki hatalar zaten ErrorOccurred ile bildirildi
        }
        finally
        {
            _cancellation!.Dispose();
            _cancellation = null;
            _captureTask = null;
        }

        return finished;
    }

    /// <summary>
    /// Arka plan iş parçacığında çalışan kare okuma döngüsü.
    /// </summary>
    private void CaptureLoop(VideoCapture capture, CancellationToken token)
    {
        // using: döngü nasıl biterse bitsin kamera ve kare belleği serbest bırakılır
        using (capture)
        using (var frame = new Mat())
        {
            int consecutiveFailures = 0;

            while (!token.IsCancellationRequested)
            {
                bool ok;
                try
                {
                    ok = capture.Read(frame) && !frame.Empty();
                }
                catch (OpenCvSharpException)
                {
                    ok = false;
                }

                if (!ok)
                {
                    consecutiveFailures++;
                    if (consecutiveFailures >= AppConstants.CameraMaxConsecutiveReadFailures)
                    {
                        ErrorOccurred?.Invoke(this, AppConstants.MsgCameraReadFailed);
                        return;
                    }

                    // İptal istenirse beklemeyi hemen bırak
                    token.WaitHandle.WaitOne(AppConstants.CameraRetryDelayMs);
                    continue;
                }

                consecutiveFailures = 0;

                try
                {
                    FrameCaptured?.Invoke(this, frame);
                }
                catch (Exception ex)
                {
                    // İşleyicideki beklenmeyen bir hata döngüyü çökertmesin
                    ErrorOccurred?.Invoke(this, string.Format(AppConstants.MsgFrameProcessingErrorFormat, ex.Message));
                    return;
                }
            }
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        Stop();
        _disposed = true;
    }
}
