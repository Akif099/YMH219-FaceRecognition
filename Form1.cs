using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private YuzAlgilayici? algilayici;
        private VideoCapture? kamera;
        private readonly Mat kare = new Mat();   // kameradan okunan son kare

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            kameraTimer.Tick += kameraTimer_Tick;
            btnKameraBaslat.Click += btnKameraBaslat_Click;
            btnKameraDurdur.Click += btnKameraDurdur_Click;
            btnGorselSec.Click += btnGorselSec_Click;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Yüz algılama modeli exe'nin yanında olmalı; yoksa kullanıcıya bildir
            string modelYolu = Path.Combine(AppContext.BaseDirectory, "haarcascade_frontalface_default.xml");
            try
            {
                algilayici = new YuzAlgilayici(modelYolu);
                DurumYaz("Yüz algılama modeli yüklendi. Kamerayı başlatın veya bir görüntü seçin.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yüz algılama modeli yüklenemedi:\n{ex.Message}", "Model bulunamadı",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DurumYaz("Yüz algılama modeli yok; algılama yapılamaz.");
            }

            ButonlariGuncelle();
        }

        // ---- Kamera ----

        private void btnKameraBaslat_Click(object? sender, EventArgs e)
        {
            kamera = new VideoCapture(0, VideoCaptureAPIs.DSHOW);
            if (!kamera.IsOpened())
            {
                kamera.Dispose();
                kamera = null;
                MessageBox.Show("Kamera açılamadı. Kameranın bağlı olduğundan ve başka bir uygulamanın kullanmadığından emin olun.",
                    "Kamera bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            kameraTimer.Start();
            DurumYaz("Kamera çalışıyor.");
            ButonlariGuncelle();
        }

        private void btnKameraDurdur_Click(object? sender, EventArgs e)
        {
            KamerayiKapat();
            DurumYaz("Kamera durduruldu.");
        }

        // Timer her ~33 ms'de bir kameradan yeni kare okur (~30 kare/saniye)
        private void kameraTimer_Tick(object? sender, EventArgs e)
        {
            if (kamera == null)
                return;

            if (!kamera.Read(kare) || kare.Empty())
            {
                KamerayiKapat();
                MessageBox.Show("Kameradan görüntü alınamadı.", "Kamera hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            GoruntuyuIsle(kare);
        }

        private void KamerayiKapat()
        {
            kameraTimer.Stop();
            kamera?.Release();
            kamera?.Dispose();
            kamera = null;
            ButonlariGuncelle();
        }

        // ---- Dosyadan görüntü ----

        private void btnGorselSec_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            KamerayiKapat();

            using Mat resim = Cv2.ImRead(dialog.FileName, ImreadModes.Color);
            if (resim.Empty())
            {
                MessageBox.Show("Görüntü okunamadı. Dosya bozuk ya da desteklenmeyen bir biçimde olabilir.",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            GoruntuyuIsle(resim);
            DurumYaz($"Görüntü açıldı: {Path.GetFileName(dialog.FileName)}");
        }

        // ---- Ortak işleme: yüzleri bul, dikdörtgen çiz, ekranda göster ----

        private void GoruntuyuIsle(Mat renkli)
        {
            using Mat cizim = renkli.Clone();

            if (algilayici != null)
            {
                using Mat gri = new Mat();
                Cv2.CvtColor(renkli, gri, ColorConversionCodes.BGR2GRAY);
                Cv2.EqualizeHist(gri, gri);   // ışık farklarını azaltır

                Rect[] yuzler = algilayici.YuzleriBul(gri);

                foreach (Rect yuz in yuzler)
                    Cv2.Rectangle(cizim, yuz, Scalar.LimeGreen, 2);

                lblSonuc.Text = yuzler.Length == 0 ? "Yüz yok" : $"{yuzler.Length} yüz algılandı";
            }

            GoruntuyuGoster(cizim);
        }

        private void GoruntuyuGoster(Mat goruntu)
        {
            // PictureBox'taki eski Bitmap'i serbest bırak; yoksa her karede bellek sızar
            Image? eski = picGoruntu.Image;
            picGoruntu.Image = BitmapConverter.ToBitmap(goruntu);
            eski?.Dispose();
        }

        // ---- Yardımcılar ----

        private void ButonlariGuncelle()
        {
            bool kameraAcik = kamera != null;
            btnKameraBaslat.Enabled = !kameraAcik;
            btnKameraDurdur.Enabled = kameraAcik;
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = $"{DateTime.Now:HH:mm:ss}  {mesaj}";
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            KamerayiKapat();
            algilayici?.Dispose();
            kare.Dispose();
        }
    }
}
