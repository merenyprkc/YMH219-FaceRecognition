using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using OpenCvSharp;
using OpenCvSharp.Dnn;

namespace YMH219_FaceRecognition
{
    // OpenCV'nin SFace derin öğrenme modeli (ONNX) ile yüz tanıma (OpenCV dnn modülüyle çalıştırılır).
    // Her yüz örneği 128 sayıdan oluşan bir "yüz vektörüne" çevrilir.
    // Tahmin edilecek yüzün vektörü, kayıtlı örneklerin vektörleriyle kosinüs benzerliğiyle karşılaştırılır.
    // LBPH'ye göre ışık, açı ve mesafe farklarına çok daha dayanıklıdır.
    public class YuzTaniyiciSFace : IYuzTaniyici
    {
        // Kosinüs benzerliği bu değerin altındaysa yüz bilinmeyen sayılır (OpenCV'nin önerdiği eşik 0.363)
        public const double EsikSkor = 0.363;
        private const int VektorBoyutu = 128;

        private Net model;

        // Her örneğin yüz vektörü ve hangi kişiye ait olduğu
        private List<float[]> vektorler = new List<float[]>();
        private List<int> kisiIdleri = new List<int>();
        private List<string> etiketler = new List<string>();

        public YuzTaniyiciSFace(string onnxYolu)
        {
            if (!File.Exists(onnxYolu))
                throw new FileNotFoundException("SFace model dosyası bulunamadı: " + onnxYolu);
            model = CvDnn.ReadNetFromOnnx(onnxYolu);
        }

        public string ModelAdi
        {
            get { return "SFace"; }
        }

        public string ModelDosyaAdi
        {
            get { return "model_sface.bin"; }
        }

        public IList<string> Etiketler
        {
            get { return etiketler.AsReadOnly(); }
        }

        public bool EgitilmisMi
        {
            get { return vektorler.Count > 0 && etiketler.Count >= 2; }
        }

        // 112x112 renkli yüz örneğinden 128 boyutlu yüz vektörü çıkarır.
        private float[] VektorCikar(Mat ornek)
        {
            // SFace girişi: 112x112, B-G-R sırasını R-G-B'ye çeviren (swapRB) blob
            using (Mat blob = CvDnn.BlobFromImage(ornek, 1.0, new Size(112, 112), new Scalar(0, 0, 0), true, false))
            {
                model.SetInput(blob);
                using (Mat cikti = model.Forward())
                {
                    var dizi = new float[VektorBoyutu];
                    Marshal.Copy(cikti.Data, dizi, 0, VektorBoyutu);
                    return dizi;
                }
            }
        }

        // İki yüz vektörünün kosinüs benzerliği: 1'e yakın = aynı kişi, 0'a yakın = farklı.
        private static double Benzerlik(float[] a, float[] b)
        {
            double nokta = 0, na = 0, nb = 0;
            for (int i = 0; i < a.Length; i++)
            {
                nokta += a[i] * b[i];
                na += a[i] * a[i];
                nb += b[i] * b[i];
            }
            if (na == 0 || nb == 0)
                return 0;
            return nokta / (Math.Sqrt(na) * Math.Sqrt(nb));
        }

        public void Egit(string ornekKlasoru)
        {
            if (!Directory.Exists(ornekKlasoru))
                throw new InvalidOperationException("Henüz örnek kaydedilmemiş. Önce \"Örnek Kaydet\" ile örnek ekleyin.");

            var yeniVektorler = new List<float[]>();
            var yeniIdler = new List<int>();
            var yeniEtiketler = new List<string>();

            foreach (string klasor in Directory.GetDirectories(ornekKlasoru))
            {
                string[] dosyalar = Directory.GetFiles(klasor, "*.png");
                if (dosyalar.Length == 0)
                    continue;

                int id = yeniEtiketler.Count;
                yeniEtiketler.Add(Path.GetFileName(klasor));

                foreach (string dosya in dosyalar)
                {
                    using (Mat okunan = Cv2.ImRead(dosya))
                    {
                        if (okunan.Empty())
                            continue;
                        // Eski (100x100 gri) örnekler de 112x112 renkli biçime getirilir
                        using (Mat ornek = new Mat())
                        {
                            Cv2.Resize(okunan, ornek, new Size(YuzTaniyici.OrnekBoyutu, YuzTaniyici.OrnekBoyutu));
                            yeniVektorler.Add(VektorCikar(ornek));
                            yeniIdler.Add(id);
                        }
                    }
                }
            }

            if (yeniEtiketler.Count < 2)
                throw new InvalidOperationException(
                    "Eğitim için en az 2 farklı etiket (kişi) gerekir. Şu an " + yeniEtiketler.Count + " etiket var.");

            vektorler = yeniVektorler;
            kisiIdleri = yeniIdler;
            etiketler = yeniEtiketler;
        }

        // Yüz vektörlerini ve kişi adlarını tek dosyaya yazar.
        public void Kaydet(string modelYolu)
        {
            if (!EgitilmisMi)
                throw new InvalidOperationException("Kaydedilecek eğitilmiş model yok.");

            using (var yazici = new BinaryWriter(File.Create(modelYolu)))
            {
                yazici.Write(etiketler.Count);
                foreach (string ad in etiketler)
                    yazici.Write(ad);

                yazici.Write(vektorler.Count);
                for (int i = 0; i < vektorler.Count; i++)
                {
                    yazici.Write(kisiIdleri[i]);
                    foreach (float f in vektorler[i])
                        yazici.Write(f);
                }
            }
        }

        public bool Yukle(string modelYolu)
        {
            if (!File.Exists(modelYolu))
                return false;

            var yeniEtiketler = new List<string>();
            var yeniVektorler = new List<float[]>();
            var yeniIdler = new List<int>();

            using (var okuyucu = new BinaryReader(File.OpenRead(modelYolu)))
            {
                int kisiSayisi = okuyucu.ReadInt32();
                for (int i = 0; i < kisiSayisi; i++)
                    yeniEtiketler.Add(okuyucu.ReadString());

                int ornekSayisi = okuyucu.ReadInt32();
                for (int i = 0; i < ornekSayisi; i++)
                {
                    yeniIdler.Add(okuyucu.ReadInt32());
                    var v = new float[VektorBoyutu];
                    for (int j = 0; j < VektorBoyutu; j++)
                        v[j] = okuyucu.ReadSingle();
                    yeniVektorler.Add(v);
                }
            }

            etiketler = yeniEtiketler;
            vektorler = yeniVektorler;
            kisiIdleri = yeniIdler;
            return true;
        }

        // Yüzü her kişinin örnekleriyle karşılaştırır; en yüksek benzerlikli kişiyi seçer.
        // Skor eşiğin altındaysa bilinmeyen sayılır. Güven yüzdesi = skor x 100 (en fazla 100).
        public TahminSonucu Tahmin(Mat kare, Rect yuz)
        {
            var sonuc = new TahminSonucu { Etiket = null, Guven = 0, Detay = "" };
            if (!EgitilmisMi)
                return sonuc;

            float[] aranan;
            using (Mat ornek = YuzTaniyici.YuzuHazirla(kare, yuz))
                aranan = VektorCikar(ornek);

            double enIyiSkor = -1;
            int enIyiId = -1;
            for (int i = 0; i < vektorler.Count; i++)
            {
                double skor = Benzerlik(aranan, vektorler[i]);
                if (skor > enIyiSkor)
                {
                    enIyiSkor = skor;
                    enIyiId = kisiIdleri[i];
                }
            }

            sonuc.Guven = Math.Min(100, Math.Max(0, enIyiSkor * 100));
            sonuc.Detay = "skor=" + enIyiSkor.ToString("0.00");
            if (enIyiSkor >= EsikSkor && enIyiId >= 0 && enIyiId < etiketler.Count)
                sonuc.Etiket = etiketler[enIyiId];
            return sonuc;
        }

        public void Dispose()
        {
            if (model != null)
                model.Dispose();
        }
    }
}
