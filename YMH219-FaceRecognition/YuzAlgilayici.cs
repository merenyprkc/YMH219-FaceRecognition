using System;
using System.IO;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // Haar cascade ile görüntüdeki yüzleri bulur.
    public class YuzAlgilayici : IDisposable
    {
        private readonly CascadeClassifier cascade;

        public YuzAlgilayici(string cascadeYolu)
        {
            if (!File.Exists(cascadeYolu))
                throw new FileNotFoundException(
                    "Cascade dosyası bulunamadı: " + cascadeYolu +
                    "\nhaarcascade_frontalface_default.xml dosyası uygulamanın yanında olmalıdır.");

            cascade = new CascadeClassifier(cascadeYolu);
            if (cascade.Empty())
                throw new InvalidDataException("Cascade dosyası yüklenemedi: " + cascadeYolu);
        }

        // Verilen kare üzerindeki yüzlerin dikdörtgenlerini döndürür.
        public Rect[] YuzleriBul(Mat kare)
        {
            using (var gri = new Mat())
            {
                Cv2.CvtColor(kare, gri, ColorConversionCodes.BGR2GRAY);
                // Aydınlatma farklarını azaltmak için histogram eşitleme
                Cv2.EqualizeHist(gri, gri);
                return cascade.DetectMultiScale(gri, 1.1, 5, HaarDetectionTypes.ScaleImage, new Size(30, 30));
            }
        }

        // Bulunan her yüzü kare üzerinde dikdörtgenle işaretler.
        public void Isaretle(Mat kare, Rect[] yuzler)
        {
            foreach (var yuz in yuzler)
                Cv2.Rectangle(kare, yuz, Scalar.LimeGreen, 2);
        }

        // Yüzün üstüne metin yazar. OpenCV'nin yazı tipi Türkçe karakterleri çizemez,
        // bu yüzden metin önce ASCII karşılıklarına çevrilir.
        public void MetinYaz(Mat kare, Rect yuz, string metin)
        {
            const string kaynak = "çğıöşüÇĞİÖŞÜ";
            const string hedef = "cgiosuCGIOSU";
            for (int i = 0; i < kaynak.Length; i++)
                metin = metin.Replace(kaynak[i], hedef[i]);

            int y = Math.Max(15, yuz.Y - 8);
            Cv2.PutText(kare, metin, new Point(yuz.X, y), HersheyFonts.HersheySimplex, 0.6, Scalar.LimeGreen, 2);
        }

        public void Dispose()
        {
            cascade.Dispose();
        }
    }
}
