using OpenCvSharp;
using CvRect = OpenCvSharp.Rect;

namespace FaceRecognitionApp;

/// <summary>
/// Birden fazla sınıfın ortak kullandığı küçük görüntü yardımcıları.
/// Dönen her Mat yeni bir nesnedir; çağıran taraf Dispose etmelidir.
/// </summary>
public static class ImageHelper
{
    /// <summary>
    /// Resmi diskten okur. Cv2.ImRead Türkçe karakterli (ğ, ş, ı...) yollarda
    /// başarısız olabildiği için dosya önce byte dizisi olarak okunur, sonra
    /// Cv2.ImDecode ile belleğe çözülür.
    /// </summary>
    /// <exception cref="InvalidImageException">Dosya okunamazsa veya resim değilse.</exception>
    public static Mat LoadImage(string path)
    {
        byte[] bytes;
        try
        {
            bytes = File.ReadAllBytes(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidImageException(AppConstants.MsgImageReadError, ex);
        }

        if (bytes.Length == 0)
        {
            throw new InvalidImageException(AppConstants.MsgInvalidImage);
        }

        Mat image;
        try
        {
            // Color bayrağı: sonuç her zaman 3 kanallı BGR olur
            image = Cv2.ImDecode(bytes, ImreadModes.Color);
        }
        catch (OpenCvSharpException ex)
        {
            throw new InvalidImageException(AppConstants.MsgInvalidImage, ex);
        }

        if (image.Empty())
        {
            image.Dispose();
            throw new InvalidImageException(AppConstants.MsgInvalidImage);
        }

        return image;
    }

    /// <summary>
    /// Görüntüyü tek kanallı gri tonlamaya çevirir (1, 3 veya 4 kanal desteklenir).
    /// </summary>
    public static Mat ToGrayscale(Mat source)
    {
        var gray = new Mat();
        switch (source.Channels())
        {
            case 1:
                source.CopyTo(gray);
                break;
            case 4:
                Cv2.CvtColor(source, gray, ColorConversionCodes.BGRA2GRAY);
                break;
            default:
                Cv2.CvtColor(source, gray, ColorConversionCodes.BGR2GRAY);
                break;
        }

        return gray;
    }

    /// <summary>
    /// Görüntüyü 3 kanallı BGR'ye çevirir (Bitmap'e dönüştürüp üzerine çizim yapabilmek için).
    /// </summary>
    public static Mat ToBgr(Mat source)
    {
        var bgr = new Mat();
        switch (source.Channels())
        {
            case 1:
                Cv2.CvtColor(source, bgr, ColorConversionCodes.GRAY2BGR);
                break;
            case 4:
                Cv2.CvtColor(source, bgr, ColorConversionCodes.BGRA2BGR);
                break;
            default:
                source.CopyTo(bgr);
                break;
        }

        return bgr;
    }

    /// <summary>
    /// System.Drawing.Rectangle'ı, görüntü sınırları içinde kalacak şekilde
    /// OpenCV Rect'e çevirir (yuvarlama taşmalarına karşı kırpılır).
    /// </summary>
    public static CvRect ToCvRect(Rectangle bounds, Mat image)
    {
        int x = Math.Clamp(bounds.X, 0, image.Cols - 1);
        int y = Math.Clamp(bounds.Y, 0, image.Rows - 1);
        int width = Math.Clamp(bounds.Width, 1, image.Cols - x);
        int height = Math.Clamp(bounds.Height, 1, image.Rows - y);
        return new CvRect(x, y, width, height);
    }
}
