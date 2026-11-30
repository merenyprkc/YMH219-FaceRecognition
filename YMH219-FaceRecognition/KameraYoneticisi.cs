using System;
using System.Collections.Generic;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // VideoCapture'ı sarmalar: açma, kare okuma ve serbest bırakma burada yapılır.
    public class KameraYoneticisi : IDisposable
    {
        private VideoCapture kamera;

        // Kameralar hangi sürücü arayüzüyle bulunduysa Baslat da aynısını kullanır.
        // DroidCam gibi sanal kameralar genellikle sadece DirectShow (DSHOW) ile görünür.
        private static VideoCaptureAPIs kullanilanApi = VideoCaptureAPIs.DSHOW;

        // Açılabilen kamera numaralarını bulur (en fazla enFazla numara denenir).
        // Önce DirectShow denenir; hiç kamera bulunamazsa OpenCV'nin varsayılan arayüzü denenir.
        public static List<int> MevcutKameralar(int enFazla)
        {
            var liste = Tara(enFazla, VideoCaptureAPIs.DSHOW);
            kullanilanApi = VideoCaptureAPIs.DSHOW;
            if (liste.Count == 0)
            {
                liste = Tara(enFazla, VideoCaptureAPIs.ANY);
                kullanilanApi = VideoCaptureAPIs.ANY;
            }
            return liste;
        }

        private static List<int> Tara(int enFazla, VideoCaptureAPIs api)
        {
            var liste = new List<int>();
            for (int i = 0; i < enFazla; i++)
            {
                try
                {
                    using (var deneme = new VideoCapture(i, api))
                    {
                        if (deneme.IsOpened())
                            liste.Add(i);
                    }
                }
                catch
                {
                    // Bu numarada kamera yok, sıradakine geç
                }
            }
            return liste;
        }

        public bool Acik
        {
            get { return kamera != null && kamera.IsOpened(); }
        }

        public void Baslat(int kameraNo)
        {
            Durdur();
            kamera = new VideoCapture(kameraNo, kullanilanApi);
            if (!kamera.IsOpened())
            {
                Durdur();
                throw new InvalidOperationException(
                    "Kamera açılamadı. Kameranın bağlı olduğundan ve başka bir uygulama tarafından kullanılmadığından emin olun.");
            }
        }

        // Kameradan bir kare okur; kare alınamazsa false döner.
        public bool KareOku(Mat hedef)
        {
            if (!Acik)
                return false;
            return kamera.Read(hedef) && !hedef.Empty();
        }

        public void Durdur()
        {
            if (kamera != null)
            {
                kamera.Release();
                kamera.Dispose();
                kamera = null;
            }
        }

        public void Dispose()
        {
            Durdur();
        }
    }
}
