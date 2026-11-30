using System.Diagnostics;
using OpenCvSharp;

namespace FaceRecognitionApp;

/// <summary>
/// Ana uygulama penceresi. Yalnızca kullanıcı arayüzü yönetimini ve olay bağlamayı yapar;
/// algılama, tanıma, kamera ve çizim sorumlulukları ayrı sınıflardadır.
/// </summary>
public partial class Form1 : Form
{
    private readonly FaceAnnotator _annotator = new();
    private FaceDetector? _detector;
    private FaceRecognizerService? _recognizer;
    private FaceAnalyzer? _analyzer;
    private CameraService? _camera;

    private AppMode _currentMode = AppMode.Idle;
    private bool _isModelLoaded;

    // Arayüz güncellemesi henüz tamamlanmamışken kamera iş parçacığından yeni kare gelirse
    // kuyruk birikmesini önlemek için kullanılan atomik bayrak (0 = boşta, 1 = meşgul).
    private int _isUiUpdating;

    public Form1()
    {
        InitializeComponent();
        Text = AppConstants.FormTitle;
        lblPrivacyNotice.Text = AppConstants.PrivacyNotice;
        lnkDataFolder.Text = string.Format(AppConstants.DataFolderTextFormat, AppConstants.FaceDataPath);
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        InitializeServices();
        UpdateUiState();
    }

    /// <summary>
    /// Uygulama açılışında servisleri başlatır, diskte kayıtlı örnekler varsa listeler.
    /// Model dosyası veya yerel C++ DLL eksikse çökmeden kullanıcıya bildirir.
    /// </summary>
    private void InitializeServices()
    {
        try
        {
            _recognizer = new FaceRecognizerService(AppConstants.FaceDataPath);
            RefreshLabelSummaryList();

            _detector = new FaceDetector(AppConstants.CascadePath);
            _analyzer = new FaceAnalyzer(_detector, _recognizer);

            _camera = new CameraService(AppConstants.CameraIndex);
            _camera.FrameCaptured += Camera_FrameCaptured;
            _camera.ErrorOccurred += Camera_ErrorOccurred;

            _isModelLoaded = true;

            IReadOnlyDictionary<string, int> summary = _recognizer.GetLabelSummary();
            SetStatus(summary.Count > 0 ? AppConstants.MsgSamplesFoundOnStartup : AppConstants.MsgReady);
        }
        catch (ModelNotFoundException ex)
        {
            _isModelLoaded = false;
            SetStatus(ex.Message);
            MessageBox.Show(this, ex.Message, AppConstants.CaptionWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is DllNotFoundException or TypeInitializationException)
        {
            _isModelLoaded = false;
            SetStatus(AppConstants.MsgNativeLibraryError);
            MessageBox.Show(this, AppConstants.MsgNativeLibraryError, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            _isModelLoaded = false;
            SetStatus(ex.Message);
            MessageBox.Show(this, ex.Message, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ------------------------------------------------------------------
    // Görüntü Kaynağı Olayları (Kamera Başlat / Kamera Durdur / Görüntü Seç)
    // ------------------------------------------------------------------

    private void BtnStartCamera_Click(object? sender, EventArgs e)
    {
        if (!_isModelLoaded || _camera is null || _analyzer is null)
        {
            return;
        }

        try
        {
            SetStatus(AppConstants.MsgCameraOpening);
            _analyzer.ResetLastFrame();
            _camera.Start();
            _currentMode = AppMode.CameraRunning;
            UpdateUiState();
            SetStatus(AppConstants.MsgCameraStarted);
        }
        catch (CameraNotAvailableException ex)
        {
            _currentMode = AppMode.Idle;
            UpdateUiState();
            SetStatus(ex.Message);
            MessageBox.Show(this, ex.Message, AppConstants.CaptionWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is DllNotFoundException or TypeInitializationException)
        {
            _currentMode = AppMode.Idle;
            UpdateUiState();
            SetStatus(AppConstants.MsgNativeLibraryError);
            MessageBox.Show(this, AppConstants.MsgNativeLibraryError, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            _currentMode = AppMode.Idle;
            UpdateUiState();
            SetStatus(ex.Message);
            MessageBox.Show(this, ex.Message, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnStopCamera_Click(object? sender, EventArgs e)
    {
        StopCameraAndClear();
        SetStatus(AppConstants.MsgCameraStopped);
    }

    private void BtnSelectImage_Click(object? sender, EventArgs e)
    {
        if (!_isModelLoaded || _analyzer is null)
        {
            return;
        }

        using var dialog = new OpenFileDialog
        {
            Title = "Görüntü Seç",
            Filter = AppConstants.ImageFileFilter
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        // Kamera açıksa önce durdurulur
        if (_camera?.IsRunning == true)
        {
            _camera.Stop();
        }

        try
        {
            using Mat image = ImageHelper.LoadImage(dialog.FileName);
            IReadOnlyList<DetectedFace> faces = _analyzer.Analyze(image);
            Bitmap annotated = _annotator.Annotate(image, faces);

            _currentMode = AppMode.ImageLoaded;
            ReplacePictureBoxImage(annotated);
            UpdateFaceResults(faces);
            UpdateUiState();

            if (faces.Count == 0)
            {
                SetStatus(AppConstants.MsgNoFaceFound);
                MessageBox.Show(this, AppConstants.MsgNoFaceFound, AppConstants.CaptionInfo, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                SetStatus(string.Format(AppConstants.MsgFacesFoundFormat, faces.Count));
            }
        }
        catch (InvalidImageException ex)
        {
            SetStatus(ex.Message);
            MessageBox.Show(this, ex.Message, AppConstants.CaptionWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message);
            MessageBox.Show(this, ex.Message, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ------------------------------------------------------------------
    // Kamera Arka Plan Olayları
    // ------------------------------------------------------------------

    /// <summary>
    /// Arka plan kamera iş parçacığında çalışır: kareyi analiz eder, işaretlenmiş Bitmap'i
    /// üretir ve PictureBox güncellemesini BeginInvoke ile arayüz iş parçacığına aktarır.
    /// </summary>
    private void Camera_FrameCaptured(object? sender, Mat frame)
    {
        if (IsDisposed || Disposing || !IsHandleCreated || _analyzer is null)
        {
            return;
        }

        // Önceki kare henüz ekrana çizilmediyse bu kareyi atla (bellek birikmesini önler)
        if (Interlocked.CompareExchange(ref _isUiUpdating, 1, 0) != 0)
        {
            return;
        }

        Bitmap? annotated = null;
        try
        {
            IReadOnlyList<DetectedFace> faces = _analyzer.Analyze(frame);
            annotated = _annotator.Annotate(frame, faces);

            BeginInvoke(new Action(() =>
            {
                try
                {
                    if (IsDisposed || Disposing || _currentMode != AppMode.CameraRunning)
                    {
                        annotated.Dispose();
                        return;
                    }

                    ReplacePictureBoxImage(annotated);
                    UpdateFaceResults(faces);
                    UpdateAddSampleButtonState();
                }
                finally
                {
                    Interlocked.Exchange(ref _isUiUpdating, 0);
                }
            }));
        }
        catch
        {
            annotated?.Dispose();
            Interlocked.Exchange(ref _isUiUpdating, 0);
        }
    }

    private void Camera_ErrorOccurred(object? sender, string message)
    {
        if (IsDisposed || Disposing || !IsHandleCreated)
        {
            return;
        }

        try
        {
            BeginInvoke(new Action(() =>
            {
                if (IsDisposed || Disposing)
                {
                    return;
                }

                StopCameraAndClear();
                SetStatus(message);
                MessageBox.Show(this, message, AppConstants.CaptionWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }));
        }
        catch (ObjectDisposedException)
        {
            // Form kapanırken yoksay
        }
    }

    // ------------------------------------------------------------------
    // Eğitim ve Veri Ekleme Olayları
    // ------------------------------------------------------------------

    private void BtnAddSample_Click(object? sender, EventArgs e)
    {
        if (_analyzer is null || _recognizer is null)
        {
            return;
        }

        if (!TryGetValidatedLabel(out string label))
        {
            return;
        }

        try
        {
            SampleAddResult result = _analyzer.AddSampleFromLastFrame(label);
            HandleSampleAddResult(result, label);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SetStatus(AppConstants.MsgDiskError);
            MessageBox.Show(this, AppConstants.MsgDiskError + Environment.NewLine + ex.Message, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message);
            MessageBox.Show(this, ex.Message, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnAddSampleFromFile_Click(object? sender, EventArgs e)
    {
        if (!_isModelLoaded || _analyzer is null || _recognizer is null)
        {
            return;
        }

        if (!TryGetValidatedLabel(out string label))
        {
            return;
        }

        using var dialog = new OpenFileDialog
        {
            Title = $"'{label}' Etiketi İçin Örnek Resim Seç",
            Filter = AppConstants.ImageFileFilter
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using Mat image = ImageHelper.LoadImage(dialog.FileName);
            SampleAddResult result = _analyzer.AddSampleFromImage(image, label);
            HandleSampleAddResult(result, label);
        }
        catch (InvalidImageException ex)
        {
            SetStatus(ex.Message);
            MessageBox.Show(this, ex.Message, AppConstants.CaptionWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SetStatus(AppConstants.MsgDiskError);
            MessageBox.Show(this, AppConstants.MsgDiskError + Environment.NewLine + ex.Message, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message);
            MessageBox.Show(this, ex.Message, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnTrain_Click(object? sender, EventArgs e)
    {
        if (_recognizer is null)
        {
            return;
        }

        try
        {
            int totalSamples = _recognizer.Train();
            RefreshLabelSummaryList();
            UpdateUiState();

            // Görüntü modundaysak mevcut resmi yeni eğitilen modelle tekrar analiz et
            ReanalyzeCurrentImageIfLoaded();

            string message = string.Format(
                AppConstants.MsgTrainingSucceededFormat,
                _recognizer.TrainedLabelCount,
                totalSamples);
            SetStatus(message);
            MessageBox.Show(this, message, AppConstants.CaptionInfo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (InsufficientSamplesException ex)
        {
            SetStatus(ex.Message.Replace(Environment.NewLine, " "));
            MessageBox.Show(this, ex.Message, AppConstants.CaptionWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message);
            MessageBox.Show(this, ex.Message, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnClearAll_Click(object? sender, EventArgs e)
    {
        if (_recognizer is null)
        {
            return;
        }

        DialogResult confirm = MessageBox.Show(
            this,
            AppConstants.MsgConfirmClearAll,
            AppConstants.CaptionConfirm,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _recognizer.ClearAllSamples();
            RefreshLabelSummaryList();
            UpdateUiState();
            ReanalyzeCurrentImageIfLoaded();

            SetStatus(AppConstants.MsgAllSamplesCleared);
            MessageBox.Show(this, AppConstants.MsgAllSamplesCleared, AppConstants.CaptionInfo, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SetStatus(AppConstants.MsgDiskError);
            MessageBox.Show(this, AppConstants.MsgDiskError + Environment.NewLine + ex.Message, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message);
            MessageBox.Show(this, ex.Message, AppConstants.CaptionError, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LnkDataFolder_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        try
        {
            Directory.CreateDirectory(AppConstants.FaceDataPath);
            Process.Start(new ProcessStartInfo
            {
                FileName = AppConstants.FaceDataPath,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, AppConstants.CaptionWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // ------------------------------------------------------------------
    // Yardımcı Arayüz Metotları
    // ------------------------------------------------------------------

    private bool TryGetValidatedLabel(out string label)
    {
        label = FaceRecognizerService.NormalizeLabel(txtLabel.Text);
        if (!FaceRecognizerService.IsValidLabel(label))
        {
            SetStatus(AppConstants.MsgInvalidLabel);
            MessageBox.Show(this, AppConstants.MsgInvalidLabel, AppConstants.CaptionWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtLabel.Focus();
            return false;
        }

        return true;
    }

    private void HandleSampleAddResult(SampleAddResult result, string label)
    {
        if (_recognizer is null)
        {
            return;
        }

        switch (result)
        {
            case SampleAddResult.Added:
                IReadOnlyDictionary<string, int> summary = _recognizer.GetLabelSummary();
                int count = summary.TryGetValue(label, out int c) ? c : 1;
                RefreshLabelSummaryList();
                UpdateUiState();
                SetStatus(string.Format(AppConstants.MsgSampleAddedFormat, label, count));
                break;

            case SampleAddResult.NoFace:
                SetStatus(AppConstants.MsgNoFaceForSample);
                MessageBox.Show(this, AppConstants.MsgNoFaceForSample, AppConstants.CaptionWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                break;

            case SampleAddResult.MultipleFaces:
                SetStatus(AppConstants.MsgMultipleFacesForSample);
                MessageBox.Show(this, AppConstants.MsgMultipleFacesForSample, AppConstants.CaptionWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                break;

            case SampleAddResult.NoFrame:
                SetStatus(AppConstants.MsgNoFrameForSample);
                MessageBox.Show(this, AppConstants.MsgNoFrameForSample, AppConstants.CaptionWarning, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                break;
        }
    }

    /// <summary>
    /// Görüntü modundayken model eğitilir veya sıfırlanırsa ekrandaki resmi yeniden analiz eder.
    /// </summary>
    private void ReanalyzeCurrentImageIfLoaded()
    {
        if (_currentMode != AppMode.ImageLoaded || _analyzer is null)
        {
            return;
        }

        using Mat? copy = _analyzer.GetLastFrameCopy();
        if (copy is null)
        {
            return;
        }

        IReadOnlyList<DetectedFace> faces = _analyzer.Analyze(copy);
        Bitmap annotated = _annotator.Annotate(copy, faces);
        ReplacePictureBoxImage(annotated);
        UpdateFaceResults(faces);
    }

    private void StopCameraAndClear()
    {
        _camera?.Stop();
        _analyzer?.ResetLastFrame();
        _currentMode = AppMode.Idle;
        ReplacePictureBoxImage(null);
        UpdateFaceResults(Array.Empty<DetectedFace>());
        UpdateUiState();
    }

    /// <summary>
    /// PictureBox'a yeni Bitmap atamadan önce eski görüntüyü Dispose eder (bellek sızıntısını önler).
    /// </summary>
    private void ReplacePictureBoxImage(Bitmap? newBitmap)
    {
        Image? oldImage = pictureBox.Image;
        pictureBox.Image = newBitmap;
        oldImage?.Dispose();
    }

    /// <summary>
    /// Sağdaki tahmin etiketini ve yüz listesini günceller ("Yüz 1: Ali (%78)" biçiminde).
    /// </summary>
    private void UpdateFaceResults(IReadOnlyList<DetectedFace> faces)
    {
        lstFaces.BeginUpdate();
        try
        {
            lstFaces.Items.Clear();
            for (int i = 0; i < faces.Count; i++)
            {
                string item = string.Format(
                    AppConstants.DisplayCulture,
                    AppConstants.FaceListItemFormat,
                    i + 1,
                    faces[i].GetDisplayText());
                lstFaces.Items.Add(item);
            }
        }
        finally
        {
            lstFaces.EndUpdate();
        }

        if (faces.Count == 0)
        {
            lblPrediction.Text = _currentMode == AppMode.Idle
                ? AppConstants.PredictionEmptyText
                : AppConstants.MsgNoFaceFound;
            return;
        }

        string primary = faces[0].GetPredictionText();
        if (faces.Count > 1)
        {
            primary += string.Format(AppConstants.DisplayCulture, AppConstants.PredictionMoreFacesFormat, faces.Count - 1);
        }

        lblPrediction.Text = primary;
    }

    /// <summary>
    /// Diskteki etiketleri ve örnek sayılarını ListBox'ta günceller.
    /// </summary>
    private void RefreshLabelSummaryList()
    {
        if (_recognizer is null)
        {
            return;
        }

        IReadOnlyDictionary<string, int> summary = _recognizer.GetLabelSummary();
        lstLabelSummary.BeginUpdate();
        try
        {
            lstLabelSummary.Items.Clear();
            foreach (KeyValuePair<string, int> pair in summary)
            {
                string line = string.Format(AppConstants.LabelSummaryItemFormat, pair.Key, pair.Value);
                if (pair.Value < AppConstants.MinSamplesPerLabel)
                {
                    line += string.Format(AppConstants.LabelSummaryMissingFormat, AppConstants.MinSamplesPerLabel);
                }

                lstLabelSummary.Items.Add(line);
            }
        }
        finally
        {
            lstLabelSummary.EndUpdate();
        }
    }

    /// <summary>
    /// Aktif moda ve model durumuna göre üst göstergeyi ve butonların Enabled durumunu günceller.
    /// </summary>
    private void UpdateUiState()
    {
        if (!_isModelLoaded)
        {
            lblModeIndicator.Text = AppConstants.ModeErrorText;
            lblModeIndicator.BackColor = AppConstants.ErrorIndicatorColor;
        }
        else
        {
            switch (_currentMode)
            {
                case AppMode.CameraRunning:
                    lblModeIndicator.Text = AppConstants.ModeCameraText;
                    lblModeIndicator.BackColor = AppConstants.CameraIndicatorColor;
                    break;
                case AppMode.ImageLoaded:
                    lblModeIndicator.Text = AppConstants.ModeImageText;
                    lblModeIndicator.BackColor = AppConstants.ImageIndicatorColor;
                    break;
                default:
                    lblModeIndicator.Text = AppConstants.ModeIdleText;
                    lblModeIndicator.BackColor = AppConstants.IdleIndicatorColor;
                    break;
            }
        }

        btnStartCamera.Enabled = _isModelLoaded && _currentMode != AppMode.CameraRunning;
        btnStopCamera.Enabled = _isModelLoaded && _currentMode == AppMode.CameraRunning;
        btnSelectImage.Enabled = _isModelLoaded;
        btnAddSampleFromFile.Enabled = _isModelLoaded;
        UpdateAddSampleButtonState();

        bool hasAnySamples = lstLabelSummary.Items.Count > 0;
        btnTrain.Enabled = _isModelLoaded && hasAnySamples;
        btnClearAll.Enabled = hasAnySamples || (_recognizer?.IsTrained == true);

        if (_recognizer?.IsTrained == true)
        {
            string stateText = string.Format(
                AppConstants.ModelStateTrainedFormat,
                _recognizer.TrainedLabelCount,
                _recognizer.TrainedSampleCount);
            if (_recognizer.HasNewSamplesSinceTraining)
            {
                stateText += AppConstants.ModelStateOutdatedSuffix;
            }

            lblModelState.Text = stateText;
            lblModelState.ForeColor = AppConstants.ModelTrainedColor;
        }
        else
        {
            lblModelState.Text = AppConstants.ModelStateNotTrained;
            lblModelState.ForeColor = AppConstants.ModelNotTrainedColor;
        }
    }

    private void UpdateAddSampleButtonState()
    {
        bool canAdd = _isModelLoaded && _currentMode != AppMode.Idle;
        if (btnAddSample.Enabled != canAdd)
        {
            btnAddSample.Enabled = canAdd;
        }
    }

    private void SetStatus(string message)
    {
        statusLabel.Text = message;
    }

    // ------------------------------------------------------------------
    // Form Kapanışı ve Kaynak Temizliği
    // ------------------------------------------------------------------

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_camera is not null)
        {
            _camera.FrameCaptured -= Camera_FrameCaptured;
            _camera.ErrorOccurred -= Camera_ErrorOccurred;
            _camera.Dispose();
            _camera = null;
        }

        ReplacePictureBoxImage(null);

        _analyzer?.Dispose();
        _analyzer = null;

        _detector?.Dispose();
        _detector = null;

        _recognizer?.Dispose();
        _recognizer = null;
    }
}
