namespace YMH219_FaceRecognition
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.btnGoruntuSec = new System.Windows.Forms.Button();
            this.btnKameraBaslat = new System.Windows.Forms.Button();
            this.btnKameraDurdur = new System.Windows.Forms.Button();
            this.cmbKamera = new System.Windows.Forms.ComboBox();
            this.btnKameralariYenile = new System.Windows.Forms.Button();
            this.cmbEtiket = new System.Windows.Forms.ComboBox();
            this.btnOrnekKaydet = new System.Windows.Forms.Button();
            this.btnModeliEgit = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblDurum = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerKamera = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // pictureBox
            //
            this.pictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox.BackColor = System.Drawing.Color.Black;
            this.pictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox.Location = new System.Drawing.Point(12, 12);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(776, 380);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox.TabIndex = 0;
            this.pictureBox.TabStop = false;
            //
            // btnGoruntuSec
            //
            this.btnGoruntuSec.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGoruntuSec.Location = new System.Drawing.Point(12, 402);
            this.btnGoruntuSec.Name = "btnGoruntuSec";
            this.btnGoruntuSec.Size = new System.Drawing.Size(120, 34);
            this.btnGoruntuSec.TabIndex = 1;
            this.btnGoruntuSec.Text = "Görüntü Seç";
            this.btnGoruntuSec.UseVisualStyleBackColor = true;
            this.btnGoruntuSec.Click += new System.EventHandler(this.btnGoruntuSec_Click);
            //
            // btnKameraBaslat
            //
            this.btnKameraBaslat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKameraBaslat.Location = new System.Drawing.Point(142, 402);
            this.btnKameraBaslat.Name = "btnKameraBaslat";
            this.btnKameraBaslat.Size = new System.Drawing.Size(120, 34);
            this.btnKameraBaslat.TabIndex = 2;
            this.btnKameraBaslat.Text = "Kamera Başlat";
            this.btnKameraBaslat.UseVisualStyleBackColor = true;
            this.btnKameraBaslat.Click += new System.EventHandler(this.btnKameraBaslat_Click);
            //
            // btnKameraDurdur
            //
            this.btnKameraDurdur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKameraDurdur.Enabled = false;
            this.btnKameraDurdur.Location = new System.Drawing.Point(272, 402);
            this.btnKameraDurdur.Name = "btnKameraDurdur";
            this.btnKameraDurdur.Size = new System.Drawing.Size(120, 34);
            this.btnKameraDurdur.TabIndex = 3;
            this.btnKameraDurdur.Text = "Kamera Durdur";
            this.btnKameraDurdur.UseVisualStyleBackColor = true;
            this.btnKameraDurdur.Click += new System.EventHandler(this.btnKameraDurdur_Click);
            //
            // cmbKamera
            //
            this.cmbKamera.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbKamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKamera.Location = new System.Drawing.Point(402, 409);
            this.cmbKamera.Name = "cmbKamera";
            this.cmbKamera.Size = new System.Drawing.Size(120, 21);
            this.cmbKamera.TabIndex = 9;
            //
            // btnKameralariYenile
            //
            this.btnKameralariYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKameralariYenile.Location = new System.Drawing.Point(530, 402);
            this.btnKameralariYenile.Name = "btnKameralariYenile";
            this.btnKameralariYenile.Size = new System.Drawing.Size(130, 34);
            this.btnKameralariYenile.TabIndex = 10;
            this.btnKameralariYenile.Text = "Kameraları Yenile";
            this.btnKameralariYenile.UseVisualStyleBackColor = true;
            this.btnKameralariYenile.Click += new System.EventHandler(this.btnKameralariYenile_Click);
            //
            // cmbEtiket
            //
            this.cmbEtiket.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cmbEtiket.Location = new System.Drawing.Point(12, 449);
            this.cmbEtiket.Name = "cmbEtiket";
            this.cmbEtiket.Size = new System.Drawing.Size(120, 21);
            this.cmbEtiket.TabIndex = 4;
            //
            // btnOrnekKaydet
            //
            this.btnOrnekKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOrnekKaydet.Enabled = false;
            this.btnOrnekKaydet.Location = new System.Drawing.Point(142, 442);
            this.btnOrnekKaydet.Name = "btnOrnekKaydet";
            this.btnOrnekKaydet.Size = new System.Drawing.Size(120, 34);
            this.btnOrnekKaydet.TabIndex = 5;
            this.btnOrnekKaydet.Text = "Örnek Kaydet";
            this.btnOrnekKaydet.UseVisualStyleBackColor = true;
            this.btnOrnekKaydet.Click += new System.EventHandler(this.btnOrnekKaydet_Click);
            //
            // btnModeliEgit
            //
            this.btnModeliEgit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnModeliEgit.Location = new System.Drawing.Point(272, 442);
            this.btnModeliEgit.Name = "btnModeliEgit";
            this.btnModeliEgit.Size = new System.Drawing.Size(120, 34);
            this.btnModeliEgit.TabIndex = 6;
            this.btnModeliEgit.Text = "Modeli Eğit";
            this.btnModeliEgit.UseVisualStyleBackColor = true;
            this.btnModeliEgit.Click += new System.EventHandler(this.btnModeliEgit_Click);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblDurum});
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.TabIndex = 7;
            //
            // lblDurum
            //
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Spring = true;
            this.lblDurum.Text = "Hazır.";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // timerKamera
            //
            this.timerKamera.Interval = 33;
            this.timerKamera.Tick += new System.EventHandler(this.timerKamera_Tick);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 508);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.btnModeliEgit);
            this.Controls.Add(this.btnOrnekKaydet);
            this.Controls.Add(this.btnKameralariYenile);
            this.Controls.Add(this.cmbKamera);
            this.Controls.Add(this.cmbEtiket);
            this.Controls.Add(this.btnKameraDurdur);
            this.Controls.Add(this.btnKameraBaslat);
            this.Controls.Add(this.btnGoruntuSec);
            this.Controls.Add(this.pictureBox);
            this.MinimumSize = new System.Drawing.Size(600, 450);
            this.Name = "Form1";
            this.Text = "Yüz Algılama ve Tanıma";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button btnGoruntuSec;
        private System.Windows.Forms.Button btnKameraBaslat;
        private System.Windows.Forms.Button btnKameraDurdur;
        private System.Windows.Forms.ComboBox cmbKamera;
        private System.Windows.Forms.Button btnKameralariYenile;
        private System.Windows.Forms.ComboBox cmbEtiket;
        private System.Windows.Forms.Button btnOrnekKaydet;
        private System.Windows.Forms.Button btnModeliEgit;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblDurum;
        private System.Windows.Forms.Timer timerKamera;
    }
}

