namespace FaceRecognitionApp;

internal static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        // Yakalanmamış arayüz hataları uygulamayı kapatmak yerine kullanıcıya gösterilsin
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnexpectedError(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
            {
                ShowUnexpectedError(ex);
            }
        };

        // Yüksek DPI, görsel stiller ve varsayılan yazı tipi ayarları
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }

    /// <summary>
    /// Beklenmeyen bir hatayı kullanıcıya anlaşılır biçimde bildirir.
    /// </summary>
    private static void ShowUnexpectedError(Exception ex)
    {
        MessageBox.Show(
            AppConstants.MsgUnexpectedError + Environment.NewLine + Environment.NewLine + ex.Message,
            AppConstants.CaptionError,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
