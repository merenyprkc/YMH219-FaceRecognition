using System;
using OpenCvSharp;

namespace YMH219_FaceRecognition
{
    // VideoCapture'ı sarmalar: açma, kare okuma ve serbest bırakma burada yapılır.
    public class KameraYoneticisi : IDisposable
    {
        private VideoCapture kamera;

        public bool Acik
        {
            get { return kamera != null && kamera.IsOpened(); }
        }

        public void Baslat(int kameraNo)
        {
            Durdur();
            kamera = new VideoCapture(kameraNo);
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
