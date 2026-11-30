# YMH219 Yüz Algılama ve Tanıma

Windows Forms (.NET Framework 4.7.2, C#) ile yazılmış, OpenCV tabanlı basit bir yüz algılama ve tanıma uygulaması. YMH219 Nesne Tabanlı Programlama dersi ödevidir.

**Ad Soyad:** Muhammed Eren Yaprakcı
**Numara:** 250542006

## Teknolojiler

- C# / Windows Forms (.NET Framework 4.7.2), Visual Studio
- OpenCvSharp4 (NuGet): `OpenCvSharp4`, `OpenCvSharp4.runtime.win`, `OpenCvSharp4.Extensions`
- Yüz bulma: Haar cascade (`haarcascade_frontalface_default.xml`)
- Yüz tanıma: LBPH (`LBPHFaceRecognizer`)

## Kurulum ve çalıştırma

1. Projeyi Visual Studio ile açın, platformu **x64** seçin. NuGet paketleri derleme sırasında otomatik yüklenir.
2. Derleyip çalıştırın. `haarcascade_frontalface_default.xml` çıktı klasörüne otomatik kopyalanır.
3. **Kamera Başlat** ile kamerayı açın.
4. Etiket kutusuna bir ad yazın (örn. `kisi1`) ve **Örnek Kaydet** ile birkaç örnek alın (farklı açı/ışıkta 15-20 örnek iyi olur).
5. En az bir etiket daha için aynısını yapın. Tanıma için **en az 2 etiket** gerekir.
6. **Modeli Eğit** düğmesine basın. Model uygulamanın yanına `model.yml` olarak kaydedilir ve sonraki açılışta otomatik yüklenir.
7. Artık kamerada veya **Görüntü Seç** ile açılan resimde yüzlerin üstünde etiket ve güven yüzdesi görünür.

Örnekler uygulamanın çalıştığı klasörde (`bin/.../Ornekler/<etiket>/`) gri tonlamalı 100x100 PNG dosyaları olarak tutulur.

## Özellikler

- Resim seçip yüz algılama; bulunan tüm yüzler dikdörtgenle işaretlenir, yüz sayısı durum çubuğunda yazar
- Kameradan canlı yüz algılama (Kamera Başlat / Kamera Durdur)
- Kamerada görülen yüzü etiketli örnek olarak kaydetme
- Örneklerden LBPH modeli eğitme
- Yüzün üstünde tahmin edilen etiket ve güven yüzdesi; eşik üstündeki yüzler "Bilinmiyor" yazar
- Kamera, cascade veya model dosyası sorunlarında anlaşılır hata mesajı

Güven yüzdesi, LBPH'in döndürdüğü mesafeden `max(0, 100 - mesafe)` ile hesaplanır. Mesafe düştükçe güven artar. Mesafe 80'in üstündeyse yüz "Bilinmiyor" sayılır.

## Gizlilik ve kapsam

- Uygulama yalnızca yerel çalışır ve sadece gönüllü olarak verilen örnekleri kullanır.
- Gizli görüntü toplama, izinsiz tanıma veya uzaktan izleme yoktur. Hiçbir veri ağa gönderilmez.
- Yüz örnekleri (`Ornekler/`) ve eğitilmiş model (`model.yml`) `.gitignore` ile repoya dışarıda tutulur.

## Bilinen sınırlamalar

- Haar cascade yalnızca karşıdan bakan yüzleri iyi bulur; yan profil, gözlük veya zayıf ışıkta başarısı düşer.
- LBPH az örnekle ve değişen ışıkta hata yapabilir. Eşik değeri (80) sabittir, gerekirse koddan değiştirilmelidir.
- Birden fazla kamera varsa yalnızca ilk kamera (0) kullanılır.
- Metin OpenCV yazı tipiyle çizildiği için Türkçe karakterler ekranda ASCII karşılığıyla görünür.

## Ekran görüntüleri

<!-- Ekran görüntülerini ekleyin -->
![Resimde yüz algılama](screenshots/algilama.png)
![Kamerada tanıma](screenshots/tanima.png)
