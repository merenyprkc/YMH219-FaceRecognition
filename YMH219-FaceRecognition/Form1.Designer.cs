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
            this.lblDurum = new System.Windows.Forms.Label();
            this.timerKamera = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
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
            // lblDurum
            //
            this.lblDurum.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDurum.AutoEllipsis = true;
            this.lblDurum.Location = new System.Drawing.Point(12, 444);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(776, 24);
            this.lblDurum.TabIndex = 4;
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
            this.ClientSize = new System.Drawing.Size(800, 480);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.btnKameraDurdur);
            this.Controls.Add(this.btnKameraBaslat);
            this.Controls.Add(this.btnGoruntuSec);
            this.Controls.Add(this.pictureBox);
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "Form1";
            this.Text = "Yüz Algılama ve Tanıma";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button btnGoruntuSec;
        private System.Windows.Forms.Button btnKameraBaslat;
        private System.Windows.Forms.Button btnKameraDurdur;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Timer timerKamera;
    }
}

