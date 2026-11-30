using System;
using System.Collections.Generic;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // Bir yüz için tahmin sonucu
    public class TahminSonucu
    {
        // Tanınan kişinin adı; bilinmeyen yüzde null
        public string Etiket;
        // Kullanıcıya gösterilen güven yüzdesi (0-100)
        public double Guven;
        // Ekranda gösterilen ham değer (örn. "d=95" veya "skor=0.61")
        public string Detay;
    }

    // Hem LBPH hem SFace tanıyıcısı aynı arayüzü kullanır, böylece form hangisinin çalıştığını bilmek zorunda kalmaz.
    public interface IYuzTaniyici : IDisposable
    {
        string ModelAdi { get; }
        // Eğitilmiş modelin kaydedileceği dosya adı
        string ModelDosyaAdi { get; }
        IList<string> Etiketler { get; }
        bool EgitilmisMi { get; }
        void Egit(string ornekKlasoru);
        void Kaydet(string modelYolu);
        bool Yukle(string modelYolu);
        TahminSonucu Tahmin(Mat kare, Rect yuz);
    }
}
