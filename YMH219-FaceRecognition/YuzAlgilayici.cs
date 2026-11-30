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
        public Rect[] YuzleriBul(Mat kare, bool gevsek = false)
        {
            using (var gri = new Mat())
            {
                Cv2.CvtColor(kare, gri, ColorConversionCodes.BGR2GRAY);
                // Aydınlatma farklarını azaltmak için histogram eşitleme
                Cv2.EqualizeHist(gri, gri);
                // Yanlış algılamaları azaltmak için:
                // - minNeighbors yüksek tutulur (8): bir bölge ancak çok sayıda komşu pencere onaylarsa yüz sayılır
                // - minimum yüz boyutu görüntünün kısa kenarına göre belirlenir (küçük gürültü bölgeleri elenir)
                // gevsek=true: fotoğraflarda yüz bulunamazsa ikinci denemede kullanılan daha hoşgörülü ayar
                int enKucuk = gevsek
                    ? Math.Max(30, Math.Min(kare.Width, kare.Height) / 12)
                    : Math.Max(60, Math.Min(kare.Width, kare.Height) / 6);
                int komsu = gevsek ? 4 : 8;
                Rect[] bulunanlar = cascade.DetectMultiScale(gri, 1.1, komsu, HaarDetectionTypes.ScaleImage, new Size(enKucuk, enKucuk));
                return IcIceOlanlariEle(bulunanlar);
            }
        }

        // Başka bir yüzün içinde kalan küçük kareleri eler (örn. çene veya adem elması yüz sanılabiliyor).
        // Bir karenin merkezi, daha büyük bir karenin içindeyse o kare yanlış algılama sayılır.
        private static Rect[] IcIceOlanlariEle(Rect[] yuzler)
        {
            var kalanlar = new System.Collections.Generic.List<Rect>();
            foreach (Rect a in yuzler)
            {
                bool icte = false;
                int merkezX = a.X + a.Width / 2;
                int merkezY = a.Y + a.Height / 2;
                foreach (Rect b in yuzler)
                {
                    bool bDahaBuyuk = b.Width * b.Height > a.Width * a.Height;
                    bool merkezIcinde = merkezX > b.X && merkezX < b.X + b.Width &&
                                        merkezY > b.Y && merkezY < b.Y + b.Height;
                    if (bDahaBuyuk && merkezIcinde)
                    {
                        icte = true;
                        break;
                    }
                }
                if (!icte)
                    kalanlar.Add(a);
            }
            return kalanlar.ToArray();
        }

        // Birden fazla yüz varsa alanı en büyük olanı döndürür.
        public static Rect EnBuyukYuz(Rect[] yuzler)
        {
            Rect enBuyuk = yuzler[0];
            foreach (Rect r in yuzler)
                if (r.Width * r.Height > enBuyuk.Width * enBuyuk.Height)
                    enBuyuk = r;
            return enBuyuk;
        }

        // Verilen yüzü seçilen renkte dikdörtgenle işaretler.
        public void Isaretle(Mat kare, Rect yuz, Scalar renk)
        {
            Cv2.Rectangle(kare, yuz, renk, 2);
        }

        // Yüzün üstüne metin yazar. OpenCV'nin yazı tipi Türkçe karakterleri çizemez,
        // bu yüzden metin önce ASCII karşılıklarına çevrilir.
        public void MetinYaz(Mat kare, Rect yuz, string metin, Scalar renk)
        {
            const string kaynak = "çğıöşüÇĞİÖŞÜ";
            const string hedef = "cgiosuCGIOSU";
            for (int i = 0; i < kaynak.Length; i++)
                metin = metin.Replace(kaynak[i], hedef[i]);

            int y = Math.Max(15, yuz.Y - 8);
            Cv2.PutText(kare, metin, new Point(yuz.X, y), HersheyFonts.HersheySimplex, 0.6, renk, 2);
        }

        public void Dispose()
        {
            cascade.Dispose();
        }
    }
}
