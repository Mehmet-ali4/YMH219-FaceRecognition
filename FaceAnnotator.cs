using System.Drawing.Drawing2D;
using System.Drawing.Text;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognitionApp;

/// <summary>
/// Kare üzerine yüz dikdörtgenlerini ve etiketlerini çizer, sonucu Bitmap olarak döndürür.
/// Etiket metni Cv2.PutText ile değil GDI+ (System.Drawing) ile çizilir; çünkü
/// PutText Türkçe karakterleri (ğ, ş, ı, İ) desteklemez.
/// </summary>
public sealed class FaceAnnotator
{
    /// <summary>
    /// İşaretlenmiş yeni bir Bitmap oluşturur. Dönen Bitmap'i çağıran taraf Dispose etmelidir.
    /// </summary>
    /// <param name="frame">Kaynak kare (değiştirilmez).</param>
    /// <param name="faces">Çizilecek yüzler.</param>
    public Bitmap Annotate(Mat frame, IReadOnlyList<DetectedFace> faces)
    {
        // Gri veya 4 kanallı görüntüler de çizilebilsin diye 3 kanallı BGR'ye çevrilir
        using Mat bgr = ImageHelper.ToBgr(frame);
        Bitmap bitmap = BitmapConverter.ToBitmap(bgr);

        try
        {
            using Graphics graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            // Çizgi ve yazı boyutu resim boyutuna göre ölçeklenir (büyük fotoğraflarda da okunur)
            float penWidth = Math.Max(AppConstants.MinBoxThickness, bitmap.Width / AppConstants.BoxThicknessDivisor);
            float fontSize = Math.Max(AppConstants.MinLabelFontSize, bitmap.Width / AppConstants.LabelFontSizeDivisor);

            using var font = new Font(AppConstants.LabelFontFamily, fontSize, FontStyle.Bold, GraphicsUnit.Pixel);
            foreach (DetectedFace face in faces)
            {
                DrawFace(graphics, face, font, penWidth, bitmap.Size);
            }

            return bitmap;
        }
        catch
        {
            bitmap.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Tek bir yüz için dikdörtgen ve renkli zeminli etiket çizer.
    /// </summary>
    private static void DrawFace(Graphics graphics, DetectedFace face, Font font, float penWidth, System.Drawing.Size imageSize)
    {
        Color boxColor = GetBoxColor(face);

        using (var pen = new Pen(boxColor, penWidth))
        {
            graphics.DrawRectangle(pen, face.Bounds);
        }

        string text = face.GetDisplayText();
        SizeF textSize = graphics.MeasureString(text, font);

        // Etiket dikdörtgenin üstüne; yer yoksa altına yazılır
        float x = face.Bounds.X;
        float y = face.Bounds.Y - textSize.Height - penWidth;
        if (y < 0)
        {
            y = face.Bounds.Bottom + penWidth;
        }

        // Sağ kenardan taşmasın
        if (x + textSize.Width > imageSize.Width)
        {
            x = Math.Max(0, imageSize.Width - textSize.Width);
        }

        using var backgroundBrush = new SolidBrush(boxColor);
        graphics.FillRectangle(backgroundBrush, x, y, textSize.Width, textSize.Height);

        Color textColor = face.HasPrediction && !face.IsKnown
            ? AppConstants.LabelTextLightColor
            : AppConstants.LabelTextDarkColor;
        using var textBrush = new SolidBrush(textColor);
        graphics.DrawString(text, font, textBrush, x, y);
    }

    /// <summary>
    /// Tanınan yüz yeşil, bilinmeyen kırmızı, model eğitilmemişse sarı.
    /// </summary>
    private static Color GetBoxColor(DetectedFace face)
    {
        if (!face.HasPrediction)
        {
            return AppConstants.UntrainedFaceColor;
        }

        return face.IsKnown ? AppConstants.KnownFaceColor : AppConstants.UnknownFaceColor;
    }
}
