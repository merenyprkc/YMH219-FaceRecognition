using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using OpenCvSharp;
// Hem System.Drawing hem OpenCvSharp'ta Point ve Size var; arayüz için System.Drawing olanlar kullanılır
using Point = System.Drawing.Point;
using Size = System.Drawing.Size;

namespace YMH219_FaceRecognition
{
    // Model eğitim penceresi: kişi adı seçilir, o kişiye ait fotoğraflar eklenir, model eğitilir.
    // Seçilen fotoğraflardaki yüz, yazılan kişiye ait kabul edilir.
    // Bu yüzden bir fotoğrafta tam olarak 1 yüz olmalıdır (birden fazla yüz varsa kim olduğu belli olmaz).
    public class EgitimForm : Form
    {
        private readonly YuzAlgilayici algilayici;
        private readonly IYuzTaniyici taniyici;
        private readonly string ornekKlasoru;
        private readonly string modelYolu;

        private ComboBox cmbKisi;
        private Button btnFotografEkle;
        private ListBox lstKisiler;
        private Button btnKisiSil;
        private Button btnEgit;
        private Button btnKapat;
        private Label lblBilgi;

        public EgitimForm(YuzAlgilayici algilayici, IYuzTaniyici taniyici, string ornekKlasoru, string modelYolu)
        {
            this.algilayici = algilayici;
            this.taniyici = taniyici;
            this.ornekKlasoru = ornekKlasoru;
            this.modelYolu = modelYolu;

            ArayuzuKur();
            KisileriYenile();
        }

        // Kontroller kodla yerleştirilir (ayrı Designer dosyası gerekmez).
        private void ArayuzuKur()
        {
            Text = "Model Eğitimi";
            ClientSize = new Size(460, 360);
            MinimumSize = new Size(420, 340);
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedDialog;

            var lblKisi = new Label { Text = "Kişi adı:", Location = new Point(12, 17), AutoSize = true };
            cmbKisi = new ComboBox { Location = new Point(75, 13), Size = new Size(200, 21) };
            btnFotografEkle = new Button { Text = "Fotoğraf Ekle...", Location = new Point(285, 10), Size = new Size(160, 28) };
            btnFotografEkle.Click += btnFotografEkle_Click;

            var lblListe = new Label { Text = "Kayıtlı kişiler (örnek sayısı):", Location = new Point(12, 52), AutoSize = true };
            lstKisiler = new ListBox { Location = new Point(12, 72), Size = new Size(433, 170) };
            lstKisiler.SelectedIndexChanged += delegate
            {
                // Listeden kişi seçilince adı kutuya yazılır
                string secili = SeciliKisi();
                if (secili != null)
                    cmbKisi.Text = secili;
            };

            btnKisiSil = new Button { Text = "Seçili Kişiyi Sil", Location = new Point(12, 250), Size = new Size(140, 28) };
            btnKisiSil.Click += btnKisiSil_Click;

            btnEgit = new Button { Text = "Modeli Eğit", Location = new Point(12, 290), Size = new Size(140, 34) };
            btnEgit.Click += btnEgit_Click;

            btnKapat = new Button { Text = "Kapat", Location = new Point(305, 290), Size = new Size(140, 34) };
            btnKapat.DialogResult = DialogResult.Cancel;
            CancelButton = btnKapat;

            lblBilgi = new Label
            {
                Location = new Point(12, 332),
                Size = new Size(433, 22),
                AutoEllipsis = true,
                Text = "Kişi adını yazın, fotoğraflarını ekleyin. En az 2 kişi gerekir."
            };

            Controls.AddRange(new Control[]
            {
                lblKisi, cmbKisi, btnFotografEkle, lblListe, lstKisiler, btnKisiSil, btnEgit, btnKapat, lblBilgi
            });
        }

        private string SeciliKisi()
        {
            if (lstKisiler.SelectedItem == null)
                return null;
            // Liste öğesi "isim (N)" biçimindedir; klasör adı SelectedIndex ile bulunur
            return kisiAdlari[lstKisiler.SelectedIndex];
        }

        private string[] kisiAdlari = new string[0];

        // Ornekler klasöründeki kişileri ve örnek sayılarını listeler.
        private void KisileriYenile()
        {
            lstKisiler.Items.Clear();
            cmbKisi.Items.Clear();

            if (!Directory.Exists(ornekKlasoru))
            {
                kisiAdlari = new string[0];
                return;
            }

            string[] klasorler = Directory.GetDirectories(ornekKlasoru);
            kisiAdlari = new string[klasorler.Length];
            for (int i = 0; i < klasorler.Length; i++)
            {
                string ad = Path.GetFileName(klasorler[i]);
                kisiAdlari[i] = ad;
                int adet = Directory.GetFiles(klasorler[i], "*.png").Length;
                lstKisiler.Items.Add(ad + " (" + adet + ")");
                cmbKisi.Items.Add(ad);
            }
        }

        // Seçilen fotoğraflardaki yüzü bulup kişinin klasörüne 100x100 gri örnek olarak kaydeder.
        private void btnFotografEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string kisi = YuzTaniyici.EtiketAdiniTemizle(cmbKisi.Text);
                if (kisi == "")
                {
                    MessageBox.Show("Önce kişi adını yazın veya listeden seçin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (var dialog = new OpenFileDialog())
                {
                    dialog.Title = kisi + " için fotoğraf seç";
                    dialog.Filter = "Resim dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                    dialog.Multiselect = true;
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                        return;

                    Cursor = Cursors.WaitCursor;
                    string klasor = Path.Combine(ornekKlasoru, kisi);
                    int eklenen = 0, yuzYok = 0, cokYuz = 0, okunamayan = 0;

                    foreach (string dosya in dialog.FileNames)
                    {
                        using (Mat kare = Cv2.ImRead(dosya))
                        {
                            if (kare.Empty())
                            {
                                okunamayan++;
                                continue;
                            }

                            Rect[] yuzler = algilayici.YuzleriBul(kare);
                            if (yuzler.Length == 0)
                                yuzler = algilayici.YuzleriBul(kare, true); // bulunamadıysa gevşek ayarla tekrar dene
                            if (yuzler.Length == 0)
                            {
                                yuzYok++;
                                continue;
                            }

                            Rect yuz = YuzAlgilayici.EnBuyukYuz(yuzler);
                            if (yuzler.Length > 1 && !EnBuyukBaskinMi(yuzler, yuz))
                            {
                                // Benzer boyutta birden fazla yüz: hangisinin bu kişi olduğu belli değil, atla
                                cokYuz++;
                                continue;
                            }

                            Directory.CreateDirectory(klasor);
                            string hedef = Path.Combine(klasor, Guid.NewGuid().ToString("N") + ".png");
                            using (Mat hazir = YuzTaniyici.YuzuHazirla(kare, yuz))
                            {
                                if (Cv2.ImWrite(hedef, hazir))
                                    eklenen++;
                            }
                        }
                    }

                    KisileriYenile();
                    cmbKisi.Text = kisi;
                    string ozet = kisi + ": " + eklenen + " eklendi.\nYüz bulunamayan: " + yuzYok +
                                  "\nBirden çok kişili: " + cokYuz + "\nOkunamayan: " + okunamayan;
                    lblBilgi.Text = ozet.Replace("\n", " | ");
                    MessageBox.Show(ozet, "Fotoğraf Ekleme Sonucu", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fotoğraf eklenirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // En büyük yüz diğerlerinin en az 2 katı alandaysa asıl kişi odur; diğerleri yanlış algılama sayılır.
        private static bool EnBuyukBaskinMi(Rect[] yuzler, Rect enBuyuk)
        {
            foreach (Rect r in yuzler)
            {
                if (r.Equals(enBuyuk))
                    continue;
                if (r.Width * r.Height * 2 > enBuyuk.Width * enBuyuk.Height)
                    return false;
            }
            return true;
        }

        private void btnKisiSil_Click(object sender, EventArgs e)
        {
            try
            {
                string kisi = SeciliKisi();
                if (kisi == null)
                {
                    MessageBox.Show("Listeden silinecek kişiyi seçin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult cevap = MessageBox.Show(kisi + " kişisinin tüm örnekleri silinsin mi?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cevap != DialogResult.Yes)
                    return;

                Directory.Delete(Path.Combine(ornekKlasoru, kisi), true);
                KisileriYenile();
                lblBilgi.Text = kisi + " silindi. Değişikliğin modele yansıması için modeli yeniden eğitin.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kişi silinirken hata oluştu:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEgit_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                taniyici.Egit(ornekKlasoru);
                taniyici.Kaydet(modelYolu);
                lblBilgi.Text = "Model eğitildi: " + string.Join(", ", taniyici.Etiketler);
                MessageBox.Show("Model eğitildi ve kaydedildi.\nBilinen kişiler: " + string.Join(", ", taniyici.Etiketler),
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                // Örnek yok veya kişi sayısı yetersiz: kullanıcıyı uyar
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
    }
}
