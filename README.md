# YMH219 Yüz Algılama ve Tanıma

Windows Forms (.NET Framework 4.7.2, C#) ile yazılmış, OpenCV tabanlı basit bir yüz algılama ve tanıma uygulaması. YMH219 Nesne Tabanlı Programlama dersi ödevidir.

**Ad Soyad:** Muhammed Eren Yaprakcı
**Numara:** 250542006

## Teknolojiler

- C# / Windows Forms (.NET Framework 4.7.2), Visual Studio
- OpenCvSharp4 (NuGet): `OpenCvSharp4`, `OpenCvSharp4.runtime.win`, `OpenCvSharp4.Extensions`
- Yüz bulma: Haar cascade (`haarcascade_frontalface_default.xml`)
- Yüz tanıma: SFace (OpenCV zoo, ONNX, OpenCV dnn ile çalışır). SFace dosyası yoksa yedek olarak LBPH (`LBPHFaceRecognizer`) kullanılır.

## Kurulum ve çalıştırma

1. Projeyi Visual Studio ile açın, platformu **x64** seçin. NuGet paketleri derleme sırasında otomatik yüklenir.
2. SFace model dosyasını indirip proje klasörüne (`YMH219-FaceRecognition/`) koyun: `face_recognition_sface_2021dec.onnx` (OpenCV zoo, `opencv/opencv_zoo` deposunda `models/face_recognition_sface`). Dosya boyutu büyük olduğu için repoda yoktur. Dosya yoksa uygulama LBPH ile çalışır.
3. Derleyip çalıştırın. `haarcascade_frontalface_default.xml` çıktı klasörüne otomatik kopyalanır.
4. **Kamera Başlat** ile kamerayı açın.
5. Etiket kutusuna bir ad yazın (örn. `kisi1`) ve **Örnek Kaydet** ile birkaç örnek alın (farklı açı/ışıkta 15-20 örnek iyi olur).
6. Kamera yerine fotoğrafla da örnek eklenebilir: **Modeli Eğit** düğmesi eğitim penceresini açar. Kişi adını yazıp **Fotoğraf Ekle** ile o kişinin fotoğraflarını seçin. Seçilen fotoğraflardaki yüz o kişiye ait sayılır, bu yüzden her fotoğrafta tek yüz olmalıdır (yüzsüz ve çok yüzlü fotoğraflar atlanır).
7. En az bir kişi daha için aynısını yapın. Tanıma için **en az 2 kişi** gerekir.
8. Eğitim penceresinde **Modeli Eğit** düğmesine basın. Model uygulamanın yanına (`model_sface.bin` veya LBPH için `model.yml`) kaydedilir ve sonraki açılışta otomatik yüklenir.
9. Artık kamerada veya **Görüntü Seç** ile açılan resimde yüzlerin üstünde etiket ve güven yüzdesi görünür.

Örnekler uygulamanın çalıştığı klasörde (`bin/.../Ornekler/<etiket>/`) 112x112 PNG yüz kırpıntıları olarak tutulur.

## Özellikler

- Resim seçip yüz algılama; bulunan tüm yüzler dikdörtgenle işaretlenir, yüz sayısı durum çubuğunda yazar
- Kameradan canlı yüz algılama (Kamera Başlat / Kamera Durdur)
- Kamerada görülen yüzü etiketli örnek olarak kaydetme
- Eğitim penceresinde kişi bazlı fotoğraf ekleme, kişi silme ve model eğitme
- Örneklerden LBPH modeli eğitme
- Yüzün üstünde tahmin edilen etiket ve güven yüzdesi; tanınan yüz yeşil karede ismiyle, tanınmayan yüz kırmızı karede "Bilinmeyen Kisi" yazısıyla gösterilir
- Kamera, cascade veya model dosyası sorunlarında anlaşılır hata mesajı

SFace'te güven yüzdesi, yüz vektörlerinin kosinüs benzerliğidir (skor x 100); skor 0.363'ün altındaysa yüz bilinmeyen sayılır.

LBPH yedek yönteminde güven yüzdesi, LBPH'in döndürdüğü mesafeden `max(0, 100 * (1 - mesafe / eşik))` ile hesaplanır. Mesafe düştükçe güven artar. Mesafe 130'un üstündeyse yüz bilinmeyen sayılır. Yüzün yanındaki `d` değeri ham mesafedir.

## Gizlilik ve kapsam

- Uygulama yalnızca yerel çalışır ve sadece gönüllü olarak verilen örnekleri kullanır.
- Gizli görüntü toplama, izinsiz tanıma veya uzaktan izleme yoktur. Hiçbir veri ağa gönderilmez.
- Yüz örnekleri (`Ornekler/`) ve eğitilmiş model (`model_sface.bin`, `model.yml`) `.gitignore` ile repoya dışarıda tutulur.

## Bilinen sınırlamalar

- Haar cascade yalnızca karşıdan bakan yüzleri iyi bulur; yan profil, gözlük veya zayıf ışıkta başarısı düşer.
- Eşik değerleri sabittir (SFace için 0.363, LBPH için 130), gerekirse koddan değiştirilmelidir. LBPH az örnekle ve değişen ışıkta hata yapabilir.
- Kameralar uygulama açılırken ve **Kameraları Yenile** ile taranır; kamera adları değil sıra numaraları (Kamera 1, 2...) gösterilir.
- Yüz bulma Haar cascade ile yapıldığı için sadece karşıdan (veya hafif dönük) yüzler bulunur; profil ve aşırı eğik yüzler algılanmaz.
- Metin OpenCV yazı tipiyle çizildiği için Türkçe karakterler ekranda ASCII karşılığıyla görünür.

## Ekran görüntüleri

Kamerada canlı tanıma (tanınan yüz yeşil karede isim ve güven yüzdesiyle gösterilir):

![Kamerada tanıma](screenshots/tanima.png)

Model eğitim penceresi (kayıtlı kişiler ve örnek sayıları):

![Model eğitim penceresi](screenshots/egitim.png)
