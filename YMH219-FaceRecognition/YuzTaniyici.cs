using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition
{
    // LBPH ile yüz örneklerinden model eğitir.
    // Örnekler Ornekler/<etiket>/*.png klasör yapısında tutulur.
    public class YuzTaniyici : IDisposable
    {
        // Tüm yüz kırpıntıları bu boyuta getirilir
        public const int YuzBoyutu = 100;

        private LBPHFaceRecognizer tanimlayici;
        // Sayısal etiket (0,1,2...) -> klasör adı eşlemesi
        private List<string> etiketler = new List<string>();

        public bool EgitilmisMi
        {
            get { return tanimlayici != null && etiketler.Count >= 2; }
        }

        // Kameradaki yüzü gri tonlamalı ve 100x100 boyutunda kırpıntıya çevirir.
        public static Mat YuzuHazirla(Mat kare, Rect yuz)
        {
            using (var kirpilan = new Mat(kare, yuz))
            using (var gri = new Mat())
            {
                if (kirpilan.Channels() == 1)
                    kirpilan.CopyTo(gri);
                else
                    Cv2.CvtColor(kirpilan, gri, ColorConversionCodes.BGR2GRAY);

                var sonuc = new Mat();
                Cv2.Resize(gri, sonuc, new Size(YuzBoyutu, YuzBoyutu));
                return sonuc;
            }
        }

        // Klasör adında kullanılamayacak karakterleri temizler.
        public static string EtiketAdiniTemizle(string etiket)
        {
            if (string.IsNullOrWhiteSpace(etiket))
                return "";
            foreach (char c in Path.GetInvalidFileNameChars())
                etiket = etiket.Replace(c.ToString(), "");
            return etiket.Trim();
        }

        // Ornekler klasöründen modeli eğitir. Yeterli veri yoksa açıklayıcı hata fırlatır.
        public void Egit(string ornekKlasoru)
        {
            if (!Directory.Exists(ornekKlasoru))
                throw new InvalidOperationException("Henüz örnek kaydedilmemiş. Önce \"Örnek Kaydet\" ile örnek ekleyin.");

            var resimler = new List<Mat>();
            var idler = new List<int>();
            var yeniEtiketler = new List<string>();

            try
            {
                foreach (string klasor in Directory.GetDirectories(ornekKlasoru))
                {
                    string[] dosyalar = Directory.GetFiles(klasor, "*.png");
                    if (dosyalar.Length == 0)
                        continue;

                    int id = yeniEtiketler.Count;
                    yeniEtiketler.Add(Path.GetFileName(klasor));

                    foreach (string dosya in dosyalar)
                    {
                        Mat resim = Cv2.ImRead(dosya, ImreadModes.Grayscale);
                        if (resim.Empty())
                        {
                            resim.Dispose();
                            continue;
                        }
                        resimler.Add(resim);
                        idler.Add(id);
                    }
                }

                if (yeniEtiketler.Count < 2)
                    throw new InvalidOperationException(
                        "Eğitim için en az 2 farklı etiket (kişi) gerekir. Şu an " + yeniEtiketler.Count + " etiket var.");

                var yeni = LBPHFaceRecognizer.Create();
                yeni.Train(resimler, idler);

                if (tanimlayici != null)
                    tanimlayici.Dispose();
                tanimlayici = yeni;
                etiketler = yeniEtiketler;
            }
            finally
            {
                foreach (Mat m in resimler)
                    m.Dispose();
            }
        }

        // Eğitilmiş modeli ve etiket listesini dosyaya yazar (model.yml + model.yml.etiketler).
        public void Kaydet(string modelYolu)
        {
            if (!EgitilmisMi)
                throw new InvalidOperationException("Kaydedilecek eğitilmiş model yok.");
            tanimlayici.Write(modelYolu);
            File.WriteAllLines(modelYolu + ".etiketler", etiketler);
        }

        // Kayıtlı model varsa yükler. Dosyalar yoksa false döner (hata değildir).
        public bool Yukle(string modelYolu)
        {
            string etiketYolu = modelYolu + ".etiketler";
            if (!File.Exists(modelYolu) || !File.Exists(etiketYolu))
                return false;

            var yeni = LBPHFaceRecognizer.Create();
            yeni.Read(modelYolu);

            if (tanimlayici != null)
                tanimlayici.Dispose();
            tanimlayici = yeni;
            etiketler = File.ReadAllLines(etiketYolu).ToList();
            return true;
        }

        // LBPH "distance" döndürür: düşük değer = daha benzer.
        // Bu değerin üstünde kalan yüzler "Bilinmiyor" sayılır.
        public const double EsikMesafe = 80;

        // Yüzü tahmin eder. Güven yüzdesi basit bir dönüşümle hesaplanır:
        // güven % = max(0, 100 - distance). Mesafe 0 ise %100, 100 ve üstüyse %0 olur.
        public void Tahmin(Mat kare, Rect yuz, out string etiket, out double guven)
        {
            etiket = "Bilinmiyor";
            guven = 0;
            if (!EgitilmisMi)
                return;

            using (Mat hazir = YuzuHazirla(kare, yuz))
            {
                int id;
                double mesafe;
                tanimlayici.Predict(hazir, out id, out mesafe);

                guven = Math.Max(0, 100 - mesafe);
                if (mesafe <= EsikMesafe && id >= 0 && id < etiketler.Count)
                    etiket = etiketler[id];
            }
        }

        public void Dispose()
        {
            if (tanimlayici != null)
                tanimlayici.Dispose();
        }
    }
}
