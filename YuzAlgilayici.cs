using OpenCvSharp;

namespace FaceRecognition
{
    // Bir görüntüdeki yüzlerin yerini bulur (algılama = "yüz nerede?").
    // OpenCV'nin hazır Haar cascade modelini kullanır.
    public class YuzAlgilayici : IDisposable
    {
        private readonly CascadeClassifier siniflandirici;

        public YuzAlgilayici(string modelDosyasi)
        {
            if (!File.Exists(modelDosyasi))
                throw new FileNotFoundException("Yüz algılama model dosyası bulunamadı.", modelDosyasi);

            siniflandirici = new CascadeClassifier(modelDosyasi);
            if (siniflandirici.Empty())
                throw new InvalidDataException($"Model dosyası okunamadı: {modelDosyasi}");
        }

        // Gri tonlu görüntüdeki yüzlerin dikdörtgenlerini döndürür
        public Rect[] YuzleriBul(Mat gri)
        {
            return siniflandirici.DetectMultiScale(
                gri,
                scaleFactor: 1.1,          // her adımda görüntüyü %10 küçülterek farklı boyutlarda arar
                minNeighbors: 5,           // yüksek değer = daha az yanlış alarm
                minSize: new OpenCvSharp.Size(60, 60));
        }

        public void Dispose()
        {
            siniflandirici.Dispose();
        }
    }
}
