using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition
{
    // Tanıma = "bu yüz kimin?"
    // Örnek yüzleri etiket klasörlerinde saklar, LBPH modelini eğitir ve tahmin yapar.
    //
    // Veri seti yapısı (proje klasöründe değil, kullanıcının AppData klasöründe;
    // böylece yüz fotoğrafları yanlışlıkla GitHub'a yüklenmez):
    //   %AppData%\YMH219-FaceRecognition\yuzler\<etiket>\<zaman>.png
    public class YuzTaniyici : IDisposable
    {
        public const int YuzBoyutu = 100;          // tüm yüzler 100x100 griye çevrilir
        // LBPH mesafesi bundan büyükse "Bilinmiyor".
        // Testte tanınan yüzlerde mesafe ~70, bazı karelerde ~86 çıktı; 80 fazla katıydı.
        // Yükseltmek: daha az "Bilinmiyor" ama yabancıyı kabul etme riski artar.
        public const double TanimaEsigi = 95;

        private LBPHFaceRecognizer? model;
        private readonly Dictionary<int, string> etiketAdlari = new Dictionary<int, string>();

        public string VeriKlasoru { get; }
        public bool Egitildi => model != null;

        public YuzTaniyici(string veriKlasoru)
        {
            VeriKlasoru = veriKlasoru;
            Directory.CreateDirectory(VeriKlasoru);
        }

        // Kırpılmış gri yüzü standart hale getirir: aynı boyut + ışık dengeleme
        public static Mat YuzuHazirla(Mat griYuz)
        {
            Mat hazir = new Mat();
            Cv2.Resize(griYuz, hazir, new OpenCvSharp.Size(YuzBoyutu, YuzBoyutu));
            Cv2.EqualizeHist(hazir, hazir);
            return hazir;
        }

        // Bir yüz örneğini etiketin klasörüne PNG olarak kaydeder
        public void OrnekKaydet(Mat griYuz, string etiket)
        {
            string klasor = Path.Combine(VeriKlasoru, GuvenliAd(etiket));
            Directory.CreateDirectory(klasor);

            using Mat hazir = YuzuHazirla(griYuz);
            string dosya = Path.Combine(klasor, $"{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
            if (!Cv2.ImWrite(dosya, hazir))
                throw new IOException($"Yüz örneği kaydedilemedi: {dosya}");
        }

        // Bir etiketin tüm örneklerini siler. Model sonraki eğitimde güncellenir.
        public void EtiketSil(string etiket)
        {
            string klasor = Path.Combine(VeriKlasoru, GuvenliAd(etiket));
            if (Directory.Exists(klasor))
                Directory.Delete(klasor, recursive: true);
        }

        // Model artık geçerli değil (ör. etiket silindi); yeniden eğitilene kadar tahmin yapılmaz
        public void ModeliSifirla()
        {
            model?.Dispose();
            model = null;
            etiketAdlari.Clear();
        }

        // Her etiket için kaç örnek olduğunu döndürür
        public Dictionary<string, int> EtiketOzeti()
        {
            Dictionary<string, int> ozet = new Dictionary<string, int>();
            foreach (string klasor in Directory.GetDirectories(VeriKlasoru))
                ozet[Path.GetFileName(klasor)] = Directory.GetFiles(klasor, "*.png").Length;
            return ozet;
        }

        // Klasördeki tüm örneklerle modeli baştan eğitir
        public void Egit()
        {
            List<Mat> goruntuler = new List<Mat>();
            List<int> etiketler = new List<int>();
            etiketAdlari.Clear();

            try
            {
                int numara = 0;
                foreach (string klasor in Directory.GetDirectories(VeriKlasoru).OrderBy(k => k))
                {
                    string[] dosyalar = Directory.GetFiles(klasor, "*.png");
                    if (dosyalar.Length == 0)
                        continue;

                    etiketAdlari[numara] = Path.GetFileName(klasor);
                    foreach (string dosya in dosyalar)
                    {
                        Mat resim = Cv2.ImRead(dosya, ImreadModes.Grayscale);
                        if (resim.Empty())
                        {
                            resim.Dispose();   // bozuk dosyayı atla
                            continue;
                        }
                        goruntuler.Add(resim);
                        etiketler.Add(numara);
                    }
                    numara++;
                }

                if (etiketAdlari.Count < 2)
                    throw new InvalidOperationException(
                        "Eğitim için en az 2 farklı etikette yüz örneği gerekli " +
                        $"(şu an {etiketAdlari.Count} etiket var).");

                model?.Dispose();
                model = LBPHFaceRecognizer.Create();
                model.Train(goruntuler, etiketler);
            }
            finally
            {
                foreach (Mat m in goruntuler)
                    m.Dispose();
            }
        }

        // Yüzün kime ait olduğunu tahmin eder.
        // Mesafe: 0'a ne kadar yakınsa o kadar benzer. Eşikten büyükse "Bilinmiyor".
        public (string Etiket, double Mesafe) Tahmin(Mat griYuz)
        {
            if (model == null)
                throw new InvalidOperationException("Model henüz eğitilmedi.");

            using Mat hazir = YuzuHazirla(griYuz);
            model.Predict(hazir, out int numara, out double mesafe);

            if (mesafe > TanimaEsigi || !etiketAdlari.TryGetValue(numara, out string? ad))
                return ("Bilinmiyor", mesafe);

            return (ad, mesafe);
        }

        // Mesafeyi kullanıcıya anlamlı gelecek bir yüzdeye çevirir (yaklaşık bir gösterge)
        public static int GuvenYuzdesi(double mesafe)
        {
            double yuzde = 100 - mesafe;
            return (int)Math.Clamp(yuzde, 0, 100);
        }

        // Etiket adını klasör adı olarak kullanılabilir hale getirir
        private static string GuvenliAd(string etiket)
        {
            string ad = etiket.Trim();
            foreach (char c in Path.GetInvalidFileNameChars())
                ad = ad.Replace(c, '_');
            return ad;
        }

        public void Dispose()
        {
            model?.Dispose();
        }
    }
}
