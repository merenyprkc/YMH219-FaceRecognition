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
        private KameraYoneticisi kamera = new KameraYoneticisi();

        public Form1()
        {
            InitializeComponent();
            // Tasarımcı içinde dosya/kaynak yüklemesi yapılmasın
            if (!DesignMode)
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
                btnKameraBaslat.Enabled = false;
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

        private void btnKameraBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                kamera.Baslat(0);
                timerKamera.Start();
                ButonDurumlariniAyarla(true);
                lblDurum.Text = "Kamera açık.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblDurum.Text = "Kamera açılamadı.";
            }
        }

        private void btnKameraDurdur_Click(object sender, EventArgs e)
        {
            KamerayiDurdur();
            lblDurum.Text = "Kamera durduruldu.";
        }

        private void KamerayiDurdur()
        {
            timerKamera.Stop();
            kamera.Durdur();
            ButonDurumlariniAyarla(false);
        }

        private void ButonDurumlariniAyarla(bool kameraAcik)
        {
            btnKameraBaslat.Enabled = !kameraAcik;
            btnKameraDurdur.Enabled = kameraAcik;
            btnGoruntuSec.Enabled = !kameraAcik;
        }

        // Timer, arayüz thread'inde çalışır. Kareyi burada okuyup PictureBox'a koyduğumuz için
        // Invoke gerekmez. Arka plan thread'inden okunsaydı PictureBox'a Invoke ile erişilmesi gerekirdi.
        private void timerKamera_Tick(object sender, EventArgs e)
        {
            try
            {
                using (var kare = new Mat())
                {
                    if (!kamera.KareOku(kare))
                        return;

                    Rect[] yuzler = algilayici.YuzleriBul(kare);
                    algilayici.Isaretle(kare, yuzler);
                    ResmiGoster(kare);
                    lblDurum.Text = yuzler.Length + " yüz bulundu.";
                }
            }
            catch (Exception ex)
            {
                KamerayiDurdur();
                MessageBox.Show("Kamera görüntüsü işlenirken hata oluştu:\n" + ex.Message, "Hata",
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
            // Form kapanırken kamera serbest bırakılır
            timerKamera.Stop();
            kamera.Dispose();
            if (algilayici != null)
                algilayici.Dispose();
            if (pictureBox.Image != null)
                pictureBox.Image.Dispose();
        }
    }
}
