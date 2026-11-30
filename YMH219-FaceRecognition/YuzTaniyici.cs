using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace YMH219_FaceRecognition
{
    // LBPH ile yüz örneklerinden model eğitir (SFace modeli bulunamazsa kullanılan yedek yöntem).
    // Örnekler Ornekler/<etiket>/*.png klasör yapısında tutulur.
    public class YuzTaniyici : IYuzTaniyici
    {
        // Kaydedilen yüz örnekleri bu boyuta getirilir (renkli kırpıntı)
        public const int OrnekBoyutu = 112;
        // LBPH bu boyutta gri tonlamalı görüntüyle eğitilir
        private const int LbphBoyutu = 100;

        private LBPHFaceRecognizer tanimlayici;
        // Sayısal etiket (0,1,2...) -> klasör adı eşlemesi
        private List<string> etiketler = new List<string>();

        public string ModelAdi
        {
            get { return "LBPH"; }
        }

        public string ModelDosyaAdi
        {
            get { return "model.yml"; }
        }

        // Modelin tanıdığı kişilerin adları
        public IList<string> Etiketler
        {
            get { return etiketler.AsReadOnly(); }
        }

        public bool EgitilmisMi
        {
            get { return tanimlayici != null && etiketler.Count >= 2; }
        }

        // Kameradaki yüzü kırpıp 112x112 renkli örnek haline getirir.
        // Her iki tanıyıcı da bu örnekleri kullanır (LBPH gri tonlamaya kendisi çevirir).
        public static Mat YuzuHazirla(Mat kare, Rect yuz)
        {
            using (var kirpilan = new Mat(kare, yuz))
            using (var renkli = new Mat())
            {
                if (kirpilan.Channels() == 1)
                    Cv2.CvtColor(kirpilan, renkli, ColorConversionCodes.GRAY2BGR);
                else
                    kirpilan.CopyTo(renkli);

                var sonuc = new Mat();
                Cv2.Resize(renkli, sonuc, new Size(OrnekBoyutu, OrnekBoyutu));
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
            etiket = etiket.Trim();
            // "." veya ".." gibi adlar klasör yolunu bozabilir, geçersiz say
            if (etiket.Trim('.') == "")
                return "";
            return etiket;
        }

        // LBPH için görüntüyü gri tonlamalı, sabit boyutlu ve ışığı dengelenmiş hale getirir.
        private static Mat LbphHazirla(Mat renkliOrnek)
        {
            var gri = new Mat();
            if (renkliOrnek.Channels() == 1)
                renkliOrnek.CopyTo(gri);
            else
                Cv2.CvtColor(renkliOrnek, gri, ColorConversionCodes.BGR2GRAY);

            Cv2.Resize(gri, gri, new Size(LbphBoyutu, LbphBoyutu));
            // Işık farklarını azaltmak için histogram eşitleme (eğitimde ve tahminde aynı işlem)
            Cv2.EqualizeHist(gri, gri);
            return gri;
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
                        using (Mat okunan = Cv2.ImRead(dosya))
                        {
                            if (okunan.Empty())
                                continue;
                            resimler.Add(LbphHazirla(okunan));
                            idler.Add(id);
                        }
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
        // Bu değerin üstünde kalan yüzler bilinmeyen sayılır.
        public const double EsikMesafe = 130;

        // Güven yüzdesi basit bir dönüşümle hesaplanır:
        // güven % = max(0, 100 * (1 - distance / eşik)). Mesafe 0 ise %100, eşikte %0 olur.
        public TahminSonucu Tahmin(Mat kare, Rect yuz)
        {
            var sonuc = new TahminSonucu { Etiket = null, Guven = 0, Detay = "" };
            if (!EgitilmisMi)
                return sonuc;

            using (Mat ornek = YuzuHazirla(kare, yuz))
            using (Mat hazir = LbphHazirla(ornek))
            {
                int id;
                double mesafe;
                tanimlayici.Predict(hazir, out id, out mesafe);

                sonuc.Guven = Math.Max(0, 100 * (1 - mesafe / EsikMesafe));
                sonuc.Detay = "d=" + mesafe.ToString("0");
                if (mesafe <= EsikMesafe && id >= 0 && id < etiketler.Count)
                    sonuc.Etiket = etiketler[id];
            }
            return sonuc;
        }

        public void Dispose()
        {
            if (tanimlayici != null)
                tanimlayici.Dispose();
        }
    }
}
