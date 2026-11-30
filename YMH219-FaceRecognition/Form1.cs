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
        private YuzTaniyici taniyici = new YuzTaniyici();

        // Örnekler uygulamanın yanındaki Ornekler/<etiket>/ klasörlerine kaydedilir
        private readonly string ornekKlasoru = Path.Combine(Application.StartupPath, "Ornekler");

        private readonly string modelYolu = Path.Combine(Application.StartupPath, "model.yml");

        // Kameradaki son karenin işaretlenmemiş kopyası ve o karedeki yüzler (örnek kaydetmek için)
        private Mat sonKare;
        private Rect[] sonYuzler = new Rect[0];

        public Form1()
        {
            InitializeComponent();
            // Tasarımcı içinde dosya/kaynak yüklemesi yapılmasın
            if (!DesignMode)
            {
                CascadeYukle();
                EtiketleriYenile();
                KayitliModeliYukle();
            }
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

                        // Tahmin temiz görüntü üzerinden yapılır, çizimler üstüne eklenir
                        using (Mat temiz = kare.Clone())
                        {
                            algilayici.Isaretle(kare, yuzler);
                            YuzleriTani(kare, temiz, yuzler);
                        }
                        ResmiGoster(kare);

                        string bilgi = yuzler.Length + " yüz bulundu.";
                        if (yuzler.Length > 0 && !taniyici.EgitilmisMi)
                            bilgi += " (Tanıma için önce modeli eğitin.)";
                        lblDurum.Text = bilgi;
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
            btnOrnekKaydet.Enabled = kameraAcik;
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

                    // İşaretlemeden önce temiz kareyi sakla
                    if (sonKare != null)
                        sonKare.Dispose();
                    sonKare = kare.Clone();
                    sonYuzler = yuzler;

                    algilayici.Isaretle(kare, yuzler);
                    YuzleriTani(kare, sonKare, yuzler);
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

        // Kameradaki en büyük yüzü seçili etiketin klasörüne 100x100 gri kırpıntı olarak kaydeder.
        private void btnOrnekKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                string etiket = YuzTaniyici.EtiketAdiniTemizle(cmbEtiket.Text);
                if (etiket == "")
                {
                    MessageBox.Show("Lütfen bir etiket (kişi adı) yazın veya seçin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (sonKare == null || sonYuzler.Length == 0)
                {
                    MessageBox.Show("Kamerada yüz bulunamadı. Yüzünüzü kameraya çevirip tekrar deneyin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Birden fazla yüz varsa alanı en büyük olanı al
                Rect yuz = sonYuzler[0];
                foreach (Rect r in sonYuzler)
                    if (r.Width * r.Height > yuz.Width * yuz.Height)
                        yuz = r;

                string klasor = Path.Combine(ornekKlasoru, etiket);
                Directory.CreateDirectory(klasor);
                string dosya = Path.Combine(klasor, DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png");

                using (Mat hazir = YuzTaniyici.YuzuHazirla(sonKare, yuz))
                {
                    if (!Cv2.ImWrite(dosya, hazir))
                        throw new IOException("Örnek dosyası yazılamadı: " + dosya);
                }

                EtiketleriYenile();
                int adet = Directory.GetFiles(klasor, "*.png").Length;
                lblDurum.Text = etiket + " için örnek kaydedildi (toplam " + adet + ").";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Örnek kaydedilirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModeliEgit_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                taniyici.Egit(ornekKlasoru);
                taniyici.Kaydet(modelYolu);
                lblDurum.Text = "Model eğitildi ve kaydedildi.";
            }
            catch (InvalidOperationException ex)
            {
                // Örnek yok veya etiket sayısı yetersiz: kullanıcıyı uyar
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblDurum.Text = "Model eğitilemedi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Model eğitilirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // Açılışta kayıtlı model varsa yüklenir. Yoksa veya bozuksa uygulama çökmez, durum çubuğunda bilgi verilir.
        private void KayitliModeliYukle()
        {
            try
            {
                if (taniyici.Yukle(modelYolu))
                    lblDurum.Text = "Kayıtlı model yüklendi.";
                else
                    lblDurum.Text = "Model bulunamadı. Önce Örnek Kaydet, sonra Modeli Eğit kullanın.";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Kayıtlı model yüklenemedi, yeniden eğitin.";
                MessageBox.Show("Kayıtlı model yüklenemedi:\n" + ex.Message, "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Ornekler altındaki klasör adlarını ComboBox'a doldurur.
        private void EtiketleriYenile()
        {
            string secili = cmbEtiket.Text;
            cmbEtiket.Items.Clear();
            if (Directory.Exists(ornekKlasoru))
            {
                foreach (string klasor in Directory.GetDirectories(ornekKlasoru))
                    cmbEtiket.Items.Add(Path.GetFileName(klasor));
            }
            cmbEtiket.Text = secili;
        }

        // Model eğitilmişse her yüzün üstüne tahmin edilen etiketi ve güven yüzdesini yazar.
        // Tahmin işaretlenmemiş (temiz) kare üzerinden yapılır, çizim ise gösterilecek kareye yapılır.
        private void YuzleriTani(Mat gosterilecek, Mat temizKare, Rect[] yuzler)
        {
            if (!taniyici.EgitilmisMi)
                return;

            foreach (Rect yuz in yuzler)
            {
                string etiket;
                double guven;
                taniyici.Tahmin(temizKare, yuz, out etiket, out guven);
                algilayici.MetinYaz(gosterilecek, yuz, etiket + " %" + guven.ToString("0"));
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
            if (sonKare != null)
                sonKare.Dispose();
            taniyici.Dispose();
            if (algilayici != null)
                algilayici.Dispose();
            if (pictureBox.Image != null)
                pictureBox.Image.Dispose();
        }
    }
}
