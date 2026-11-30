using System;
using System.Collections.Generic;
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
        // Tanıyıcı: SFace modeli (onnx) varsa o, yoksa LBPH kullanılır
        private IYuzTaniyici taniyici;

        // Örnekler uygulamanın yanındaki Ornekler/<etiket>/ klasörlerine kaydedilir
        private readonly string ornekKlasoru = Path.Combine(Application.StartupPath, "Ornekler");

        private string modelYolu;

        // Kameradaki son karenin işaretlenmemiş kopyası ve o karedeki yüzler (örnek kaydetmek için)
        private Mat sonKare;
        private Rect[] sonYuzler = new Rect[0];

        // Örnek Kaydet ile alınmakta olan seri kayıt durumu
        private string ornekEtiketi;
        private int kalanOrnek;
        private int kareSayaci;

        public Form1()
        {
            InitializeComponent();
            // Tasarımcı içinde dosya/kaynak yüklemesi yapılmasın
            if (!DesignMode)
            {
                CascadeYukle();
                TaniyiciSec();
                EtiketleriYenile();
                KameralariListele();
                KayitliModeliYukle();
            }
        }

        // SFace modeli dosyası uygulamanın yanındaysa SFace, değilse LBPH kullanılır.
        // Böylece model dosyası eksik olsa da uygulama çalışmaya devam eder.
        private void TaniyiciSec()
        {
            string onnx = Path.Combine(Application.StartupPath, "face_recognition_sface_2021dec.onnx");
            try
            {
                taniyici = new YuzTaniyiciSFace(onnx);
            }
            catch (Exception ex)
            {
                taniyici = new YuzTaniyici();
                MessageBox.Show("SFace modeli yüklenemedi, daha zayıf olan LBPH yöntemi kullanılacak.\n" + ex.Message,
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            modelYolu = Path.Combine(Application.StartupPath, taniyici.ModelDosyaAdi);
            Text = "Yüz Algılama ve Tanıma (" + taniyici.ModelAdi + ")";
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
                            YuzleriCiz(kare, temiz, yuzler);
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

        // Kamera seçim kutusundaki sıra ile gerçek kamera numarası eşleşmesi
        private List<int> kameraNumaralari = new List<int>();

        // Açılabilen kameraları bulup kutuya doldurur. Hiç kamera yoksa uygulama çökmez, durum çubuğunda bildirilir.
        private void KameralariListele()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                kameraNumaralari = KameraYoneticisi.MevcutKameralar(8);
                cmbKamera.Items.Clear();
                foreach (int no in kameraNumaralari)
                    cmbKamera.Items.Add("Kamera " + (no + 1));

                if (cmbKamera.Items.Count > 0)
                    cmbKamera.SelectedIndex = 0;
                else
                    lblDurum.Text = "Kamera bulunamadı. Telefon kamerası kullanıyorsanız önce uygulamasını bağlayıp Kameraları Yenile'ye basın.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kameralar listelenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnKameralariYenile_Click(object sender, EventArgs e)
        {
            KameralariListele();
            if (cmbKamera.Items.Count > 0)
                lblDurum.Text = cmbKamera.Items.Count + " kamera bulundu.";
        }

        private void btnKameraBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbKamera.SelectedIndex < 0)
                    throw new InvalidOperationException("Kamera bulunamadı. Bir kamera bağlayıp Kameraları Yenile düğmesine basın.");
                kamera.Baslat(kameraNumaralari[cmbKamera.SelectedIndex]);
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
            kalanOrnek = 0;
            kamera.Durdur();
            ButonDurumlariniAyarla(false);
        }

        private void ButonDurumlariniAyarla(bool kameraAcik)
        {
            btnKameraBaslat.Enabled = !kameraAcik;
            btnKameraDurdur.Enabled = kameraAcik;
            cmbKamera.Enabled = !kameraAcik;
            btnKameralariYenile.Enabled = !kameraAcik;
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

                    // Seri örnek alma: karede tam 1 yüz varsa her 5 karede bir kaydet
                    if (kalanOrnek > 0 && yuzler.Length == 1 && ++kareSayaci % 5 == 0)
                    {
                        OrnekKaydet(ornekEtiketi, sonKare, yuzler[0]);
                        kalanOrnek--;
                        if (kalanOrnek == 0)
                        {
                            EtiketleriYenile();
                            int adet = Directory.GetFiles(Path.Combine(ornekKlasoru, ornekEtiketi), "*.png").Length;
                            lblDurum.Text = ornekEtiketi + " için örnekler kaydedildi (toplam " + adet + ").";
                        }
                    }

                    YuzleriCiz(kare, sonKare, yuzler);
                    ResmiGoster(kare);
                    if (kalanOrnek == 0 && ornekEtiketi == null)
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

        // Örnek Kaydet bir seferde 15 örnek alır: yaklaşık 2.5 saniye boyunca, her 5 karede bir kayıt yapılır.
        // Bu sürede yüzü hafifçe oynatmak (yaklaşıp uzaklaşmak, hafif döndürmek) tanımayı iyileştirir.
        // Kayıt işlemi timerKamera_Tick içinde yapılır.
        private void btnOrnekKaydet_Click(object sender, EventArgs e)
        {
            string etiket = YuzTaniyici.EtiketAdiniTemizle(cmbEtiket.Text);
            if (etiket == "")
            {
                MessageBox.Show("Lütfen bir etiket (kişi adı) yazın veya seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ornekEtiketi = etiket;
            kalanOrnek = 15;
            kareSayaci = 0;
            lblDurum.Text = etiket + " için örnek alınıyor, yüzünüzü hafifçe oynatın...";
        }

        // Kameradaki tek yüzü etiketin klasörüne 100x100 gri kırpıntı olarak kaydeder.
        private void OrnekKaydet(string etiket, Mat kare, Rect yuz)
        {
            string klasor = Path.Combine(ornekKlasoru, etiket);
            Directory.CreateDirectory(klasor);
            string dosya = Path.Combine(klasor, Guid.NewGuid().ToString("N") + ".png");

            using (Mat hazir = YuzTaniyici.YuzuHazirla(kare, yuz))
            {
                if (!Cv2.ImWrite(dosya, hazir))
                    throw new IOException("Örnek dosyası yazılamadı: " + dosya);
            }
        }

        // Model eğitimi ayrı bir pencerede yapılır: kişi seçilir, fotoğrafları eklenir, model eğitilir.
        private void btnModeliEgit_Click(object sender, EventArgs e)
        {
            try
            {
                using (var pencere = new EgitimForm(algilayici, taniyici, ornekKlasoru, modelYolu))
                {
                    pencere.ShowDialog(this);
                }
                EtiketleriYenile();
                lblDurum.Text = ModelDurumuMetni();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eğitim penceresi açılırken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ModelDurumuMetni()
        {
            if (taniyici.EgitilmisMi)
                return "Model hazır. Bilinen kişiler: " + string.Join(", ", taniyici.Etiketler);
            return "Model eğitilmedi. Modeli Eğit ile en az 2 kişi için fotoğraf ekleyip eğitin.";
        }

        // Açılışta kayıtlı model varsa yüklenir. Yoksa veya bozuksa uygulama çökmez, durum çubuğunda bilgi verilir.
        private void KayitliModeliYukle()
        {
            try
            {
                if (taniyici.Yukle(modelYolu))
                    lblDurum.Text = "Kayıtlı model yüklendi. " + ModelDurumuMetni();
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

        // Her yüzü işaretler. Model eğitilmişse:
        //   bilinen kişi  -> yeşil kare + isim ve güven yüzdesi
        //   bilinmeyen    -> kırmızı kare + "Bilinmeyen Kisi"
        // Model yoksa sarı kare ve "Model egitilmedi" yazılır.
        // Tahmin işaretlenmemiş (temiz) kare üzerinden yapılır, çizim ise gösterilecek kareye yapılır.
        private void YuzleriCiz(Mat gosterilecek, Mat temizKare, Rect[] yuzler)
        {
            foreach (Rect yuz in yuzler)
            {
                if (!taniyici.EgitilmisMi)
                {
                    // Model yokken tanıma yapılamaz; sarı kare ve uyarı yazısı gösterilir
                    algilayici.Isaretle(gosterilecek, yuz, Scalar.Yellow);
                    algilayici.MetinYaz(gosterilecek, yuz, "Model egitilmedi", Scalar.Yellow);
                    continue;
                }

                TahminSonucu sonuc = taniyici.Tahmin(temizKare, yuz);

                if (sonuc.Etiket != null)
                {
                    algilayici.Isaretle(gosterilecek, yuz, Scalar.LimeGreen);
                    algilayici.MetinYaz(gosterilecek, yuz, sonuc.Etiket + " %" + sonuc.Guven.ToString("0") + " (" + sonuc.Detay + ")", Scalar.LimeGreen);
                }
                else
                {
                    // OpenCV renkleri B, G, R sırasındadır: kırmızı = (0, 0, 255)
                    algilayici.Isaretle(gosterilecek, yuz, Scalar.Red);
                    algilayici.MetinYaz(gosterilecek, yuz, "Bilinmeyen Kisi (" + sonuc.Detay + ")", Scalar.Red);
                }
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
            if (taniyici != null)
                taniyici.Dispose();
            if (algilayici != null)
                algilayici.Dispose();
            if (pictureBox.Image != null)
                pictureBox.Image.Dispose();
        }
    }
}
