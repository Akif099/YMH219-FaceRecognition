namespace FaceRecognition
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            picGoruntu = new PictureBox();
            grpKaynak = new GroupBox();
            btnKameraBaslat = new Button();
            btnKameraDurdur = new Button();
            btnGorselSec = new Button();
            grpTanima = new GroupBox();
            lblEtiket = new Label();
            txtEtiket = new TextBox();
            btnYuzKaydet = new Button();
            btnEgit = new Button();
            lstEtiketler = new ListBox();
            btnEtiketSil = new Button();
            lblModel = new Label();
            grpSonuc = new GroupBox();
            lblSonuc = new Label();
            lblGuven = new Label();
            lblDurum = new Label();
            kameraTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
            grpKaynak.SuspendLayout();
            grpTanima.SuspendLayout();
            grpSonuc.SuspendLayout();
            SuspendLayout();
            //
            // picGoruntu
            //
            picGoruntu.BackColor = Color.Black;
            picGoruntu.BorderStyle = BorderStyle.FixedSingle;
            picGoruntu.Location = new Point(12, 12);
            picGoruntu.Name = "picGoruntu";
            picGoruntu.Size = new Size(640, 480);
            picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            picGoruntu.TabIndex = 0;
            picGoruntu.TabStop = false;
            //
            // grpKaynak
            //
            grpKaynak.Controls.Add(btnKameraBaslat);
            grpKaynak.Controls.Add(btnKameraDurdur);
            grpKaynak.Controls.Add(btnGorselSec);
            grpKaynak.Location = new Point(670, 12);
            grpKaynak.Name = "grpKaynak";
            grpKaynak.Size = new Size(295, 112);
            grpKaynak.TabIndex = 1;
            grpKaynak.TabStop = false;
            grpKaynak.Text = "Görüntü Kaynağı";
            //
            // btnKameraBaslat
            //
            btnKameraBaslat.Location = new Point(15, 25);
            btnKameraBaslat.Name = "btnKameraBaslat";
            btnKameraBaslat.Size = new Size(125, 32);
            btnKameraBaslat.TabIndex = 0;
            btnKameraBaslat.Text = "Kamera Başlat";
            btnKameraBaslat.UseVisualStyleBackColor = true;
            //
            // btnKameraDurdur
            //
            btnKameraDurdur.Location = new Point(150, 25);
            btnKameraDurdur.Name = "btnKameraDurdur";
            btnKameraDurdur.Size = new Size(125, 32);
            btnKameraDurdur.TabIndex = 1;
            btnKameraDurdur.Text = "Kamera Durdur";
            btnKameraDurdur.UseVisualStyleBackColor = true;
            //
            // btnGorselSec
            //
            btnGorselSec.Location = new Point(15, 66);
            btnGorselSec.Name = "btnGorselSec";
            btnGorselSec.Size = new Size(260, 32);
            btnGorselSec.TabIndex = 2;
            btnGorselSec.Text = "Görüntü Seç...";
            btnGorselSec.UseVisualStyleBackColor = true;
            //
            // grpTanima
            //
            grpTanima.Controls.Add(lblEtiket);
            grpTanima.Controls.Add(txtEtiket);
            grpTanima.Controls.Add(btnYuzKaydet);
            grpTanima.Controls.Add(btnEgit);
            grpTanima.Controls.Add(lstEtiketler);
            grpTanima.Controls.Add(btnEtiketSil);
            grpTanima.Controls.Add(lblModel);
            grpTanima.Location = new Point(670, 132);
            grpTanima.Name = "grpTanima";
            grpTanima.Size = new Size(295, 250);
            grpTanima.TabIndex = 2;
            grpTanima.TabStop = false;
            grpTanima.Text = "Yüz Örnekleri ve Model";
            //
            // lblEtiket
            //
            lblEtiket.AutoSize = true;
            lblEtiket.Location = new Point(15, 26);
            lblEtiket.Name = "lblEtiket";
            lblEtiket.Size = new Size(77, 15);
            lblEtiket.TabIndex = 0;
            lblEtiket.Text = "Etiket (isim):";
            //
            // txtEtiket
            //
            txtEtiket.Location = new Point(15, 46);
            txtEtiket.Name = "txtEtiket";
            txtEtiket.Size = new Size(260, 23);
            txtEtiket.TabIndex = 1;
            //
            // btnYuzKaydet
            //
            btnYuzKaydet.Location = new Point(15, 78);
            btnYuzKaydet.Name = "btnYuzKaydet";
            btnYuzKaydet.Size = new Size(125, 32);
            btnYuzKaydet.TabIndex = 2;
            btnYuzKaydet.Text = "15 Örnek Kaydet";
            btnYuzKaydet.UseVisualStyleBackColor = true;
            //
            // btnEgit
            //
            btnEgit.Location = new Point(150, 78);
            btnEgit.Name = "btnEgit";
            btnEgit.Size = new Size(125, 32);
            btnEgit.TabIndex = 3;
            btnEgit.Text = "Modeli Eğit";
            btnEgit.UseVisualStyleBackColor = true;
            //
            // lstEtiketler
            //
            lstEtiketler.FormattingEnabled = true;
            lstEtiketler.Location = new Point(15, 120);
            lstEtiketler.Name = "lstEtiketler";
            lstEtiketler.Size = new Size(260, 64);
            lstEtiketler.TabIndex = 4;
            //
            // btnEtiketSil
            //
            btnEtiketSil.Location = new Point(15, 188);
            btnEtiketSil.Name = "btnEtiketSil";
            btnEtiketSil.Size = new Size(260, 28);
            btnEtiketSil.TabIndex = 6;
            btnEtiketSil.Text = "Seçili Etiketi Sil";
            btnEtiketSil.UseVisualStyleBackColor = true;
            //
            // lblModel
            //
            lblModel.Location = new Point(15, 220);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(260, 20);
            lblModel.TabIndex = 5;
            lblModel.Text = "Model: eğitilmedi";
            //
            // grpSonuc
            //
            grpSonuc.Controls.Add(lblSonuc);
            grpSonuc.Controls.Add(lblGuven);
            grpSonuc.Location = new Point(670, 392);
            grpSonuc.Name = "grpSonuc";
            grpSonuc.Size = new Size(295, 100);
            grpSonuc.TabIndex = 3;
            grpSonuc.TabStop = false;
            grpSonuc.Text = "Sonuç";
            //
            // lblSonuc
            //
            lblSonuc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSonuc.Location = new Point(15, 24);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(265, 32);
            lblSonuc.TabIndex = 0;
            lblSonuc.Text = "-";
            //
            // lblGuven
            //
            lblGuven.Location = new Point(15, 62);
            lblGuven.Name = "lblGuven";
            lblGuven.Size = new Size(265, 25);
            lblGuven.TabIndex = 1;
            //
            // lblDurum
            //
            lblDurum.Location = new Point(12, 502);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(953, 20);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Hazır";
            //
            // kameraTimer
            //
            kameraTimer.Interval = 33;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 532);
            Controls.Add(lblDurum);
            Controls.Add(grpSonuc);
            Controls.Add(grpTanima);
            Controls.Add(grpKaynak);
            Controls.Add(picGoruntu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Yüz Algılama ve Tanıma (OpenCV)";
            ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
            grpKaynak.ResumeLayout(false);
            grpTanima.ResumeLayout(false);
            grpTanima.PerformLayout();
            grpSonuc.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picGoruntu;
        private GroupBox grpKaynak;
        private Button btnKameraBaslat;
        private Button btnKameraDurdur;
        private Button btnGorselSec;
        private GroupBox grpTanima;
        private Label lblEtiket;
        private TextBox txtEtiket;
        private Button btnYuzKaydet;
        private Button btnEgit;
        private ListBox lstEtiketler;
        private Button btnEtiketSil;
        private Label lblModel;
        private GroupBox grpSonuc;
        private Label lblSonuc;
        private Label lblGuven;
        private Label lblDurum;
        private System.Windows.Forms.Timer kameraTimer;
    }
}
