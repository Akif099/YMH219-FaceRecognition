using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceRecognition
{
    public partial class Form1 : Form
    {
        private YuzAlgilayici? algilayici;
        private readonly YuzTaniyici taniyici = new YuzTaniyici(
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-FaceRecognition", "yuzler"));

        private VideoCapture? kamera;
        private readonly Mat kare = new Mat();   // kameradan okunan son kare
        private Mat? sonYuz;                     // son karedeki en büyük yüz (gri, kırpılmış) -> "Yüzü Kaydet" bunu kullanır

        public Form1()
        {
            InitializeComponent();

            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            kameraTimer.Tick += kameraTimer_Tick;
            btnKameraBaslat.Click += btnKameraBaslat_Click;
            btnKameraDurdur.Click += btnKameraDurdur_Click;
            btnGorselSec.Click += btnGorselSec_Click;
            btnYuzKaydet.Click += btnYuzKaydet_Click;
            btnEgit.Click += btnEgit_Click;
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

            EtiketleriGoster();

            // Daha önce kaydedilmiş örnekler varsa modeli açılışta otomatik eğit
            if (taniyici.EtiketOzeti().Count(x => x.Value > 0) >= 2)
                ModeliEgit(sessiz: true);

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

        // ---- Yüz örneği kaydetme ve eğitim ----

        private void btnYuzKaydet_Click(object? sender, EventArgs e)
        {
            string etiket = txtEtiket.Text.Trim();
            if (etiket.Length == 0)
            {
                MessageBox.Show("Önce bir etiket (isim) yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEtiket.Focus();
                return;
            }

            if (sonYuz == null)
            {
                MessageBox.Show("Görüntüde yüz algılanmadı. Kameraya bakın veya yüz içeren bir görüntü seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                taniyici.OrnekKaydet(sonYuz, etiket);
                EtiketleriGoster();
                DurumYaz($"\"{etiket}\" için yüz örneği kaydedildi. (Her etiket için 10-20 örnek önerilir.)");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Örnek kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEgit_Click(object? sender, EventArgs e)
        {
            ModeliEgit(sessiz: false);
        }

        private void ModeliEgit(bool sessiz)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                taniyici.Egit();
                lblModel.Text = "Model: eğitildi ✓";
                DurumYaz("Model eğitildi. Algılanan yüzler artık etiketleniyor.");
                if (!sessiz)
                    MessageBox.Show("Model başarıyla eğitildi.", "Eğitim", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblModel.Text = "Model: eğitilmedi";
                if (!sessiz)
                    MessageBox.Show($"Model eğitilemedi:\n{ex.Message}", "Eğitim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void EtiketleriGoster()
        {
            lstEtiketler.Items.Clear();
            foreach (var (etiket, sayi) in taniyici.EtiketOzeti())
                lstEtiketler.Items.Add($"{etiket}  ({sayi} örnek)");

            if (lstEtiketler.Items.Count == 0)
                lstEtiketler.Items.Add("(henüz örnek yok)");
        }

        // ---- Ortak işleme: yüzleri bul, tanı, işaretle, göster ----

        private void GoruntuyuIsle(Mat renkli)
        {
            List<(Rect Alan, string Yazi)> isaretler = new List<(Rect, string)>();

            sonYuz?.Dispose();
            sonYuz = null;

            if (algilayici != null)
            {
                using Mat gri = new Mat();
                Cv2.CvtColor(renkli, gri, ColorConversionCodes.BGR2GRAY);
                Cv2.EqualizeHist(gri, gri);   // ışık farklarını azaltır

                Rect[] yuzler = algilayici.YuzleriBul(gri);

                // En büyük yüz = kameraya en yakın kişi.
                // "Yüzü Kaydet" bunu kullanır ve Sonuç paneli bunun sonucunu gösterir.
                Rect enBuyuk = default;
                if (yuzler.Length > 0)
                {
                    enBuyuk = yuzler.OrderByDescending(r => r.Width * r.Height).First();
                    sonYuz = new Mat(gri, enBuyuk).Clone();
                }

                string? anaSonuc = null;
                string? anaGuven = null;

                foreach (Rect yuz in yuzler)
                {
                    string yazi = "Yüz";
                    if (taniyici.Egitildi)
                    {
                        using Mat yuzGri = new Mat(gri, yuz);
                        var (etiket, mesafe) = taniyici.Tahmin(yuzGri);
                        int guven = YuzTaniyici.GuvenYuzdesi(mesafe);
                        yazi = $"{etiket} (%{guven})";

                        if (yuz == enBuyuk)
                        {
                            anaSonuc = etiket;
                            anaGuven = $"Güven: %{guven}   (LBPH mesafesi: {mesafe:F1})";
                        }
                    }
                    isaretler.Add((yuz, yazi));
                }

                if (yuzler.Length == 0)
                {
                    lblSonuc.Text = "Yüz yok";
                    lblGuven.Text = "";
                }
                else if (!taniyici.Egitildi)
                {
                    lblSonuc.Text = $"{yuzler.Length} yüz algılandı";
                    lblGuven.Text = "Tanıma için önce modeli eğitin.";
                }
                else
                {
                    lblSonuc.Text = anaSonuc!;
                    lblGuven.Text = yuzler.Length > 1 ? $"{anaGuven}  · toplam {yuzler.Length} yüz" : anaGuven!;
                }
            }

            GoruntuyuGoster(renkli, isaretler);
        }

        // Görüntüyü Bitmap'e çevirip yüzleri dikdörtgen ve etiketle işaretler.
        // Yazılar GDI+ ile çizilir; OpenCV'nin PutText'i Türkçe karakterleri gösteremez.
        private void GoruntuyuGoster(Mat goruntu, List<(Rect Alan, string Yazi)> isaretler)
        {
            Bitmap bmp = BitmapConverter.ToBitmap(goruntu);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Pen kalem = new Pen(Color.LimeGreen, 3))
            using (Font font = new Font("Segoe UI", 12, FontStyle.Bold))
            {
                foreach (var (alan, yazi) in isaretler)
                {
                    bool bilinmiyor = yazi.StartsWith("Bilinmiyor");
                    kalem.Color = bilinmiyor ? Color.OrangeRed : Color.LimeGreen;
                    g.DrawRectangle(kalem, alan.X, alan.Y, alan.Width, alan.Height);

                    SizeF olcu = g.MeasureString(yazi, font);
                    float y = Math.Max(0, alan.Y - olcu.Height - 2);
                    using SolidBrush zemin = new SolidBrush(kalem.Color);
                    g.FillRectangle(zemin, alan.X, y, olcu.Width, olcu.Height);
                    g.DrawString(yazi, font, Brushes.Black, alan.X, y);
                }
            }

            // PictureBox'taki eski Bitmap'i serbest bırak; yoksa her karede bellek sızar
            Image? eski = picGoruntu.Image;
            picGoruntu.Image = bmp;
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
            taniyici.Dispose();
            sonYuz?.Dispose();
            kare.Dispose();
        }
    }
}
