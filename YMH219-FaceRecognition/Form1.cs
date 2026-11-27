using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace YMH219_FaceRecognition
{
    // Form sadece arayüzü ve olayları yönetir; algılama YuzAlgilayici sınıfındadır.
    public partial class Form1 : Form
    {
        private YuzAlgilayici algilayici;

        public Form1()
        {
            InitializeComponent();
            CascadeYukle();
        }

        // Cascade dosyası yoksa uygulama çökmesin, kullanıcıya bildirilsin.
        private void CascadeYukle()
        {
            try
            {
                string yol = Path.Combine(Application.StartupPath, "haarcascade_frontalface_default.xml");
                algilayici = new YuzAlgilayici(yol);
            }
            catch (Exception ex)
            {
                btnGoruntuSec.Enabled = false;
                lblDurum.Text = "Cascade yüklenemedi.";
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGoruntuSec_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dialog = new OpenFileDialog())
                {
                    dialog.Title = "Görüntü Seç";
                    dialog.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*";
                    if (dialog.ShowDialog() != DialogResult.OK)
                        return;

                    using (var kare = Cv2.ImRead(dialog.FileName))
                    {
                        if (kare.Empty())
                        {
                            MessageBox.Show("Seçilen dosya resim olarak açılamadı.", "Hata",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        Rect[] yuzler = algilayici.YuzleriBul(kare);
                        algilayici.Isaretle(kare, yuzler);
                        ResmiGoster(kare);
                        lblDurum.Text = yuzler.Length + " yüz bulundu.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görüntü işlenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mat'i Bitmap'e çevirip PictureBox'ta gösterir, eski Bitmap'i temizler.
        private void ResmiGoster(Mat kare)
        {
            Image eski = pictureBox.Image;
            pictureBox.Image = BitmapConverter.ToBitmap(kare);
            if (eski != null)
                eski.Dispose();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (algilayici != null)
                algilayici.Dispose();
            if (pictureBox.Image != null)
                pictureBox.Image.Dispose();
        }
    }
}
