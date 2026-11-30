# YMH219 - OpenCV ile Yüz Algılama ve Tanıma

OpenCvSharp kütüphanesi ile geliştirilmiş bir Windows Forms uygulaması. Kameradan ya da dosyadan alınan görüntüde yüzleri bulur ve dikdörtgenle işaretler. Kullanıcının kendi oluşturduğu küçük, yerel bir örnek kümesiyle eğitilen modelle yüzün kime ait olduğunu tahmin eder.

> **Kapsam ve gizlilik:** Uygulama yalnızca ders kapsamında, yerel ve gönüllü örneklerle kullanılmak üzere hazırlanmıştır. Yüz örnekleri proje klasörüne değil kullanıcının `%AppData%\YMH219-FaceRecognition\yuzler` klasörüne kaydedilir; bu sayede depoya (GitHub'a) yüz fotoğrafı yüklenmez. Görüntüler hiçbir yere gönderilmez.

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET 10, Windows Forms
- **OpenCvSharp4.Windows** (OpenCV 4 ve Windows yerel kütüphaneleri)
- **OpenCvSharp4.Extensions** (OpenCV `Mat` → `Bitmap` dönüşümü)
- `haarcascade_frontalface_default.xml`: OpenCV'nin hazır yüz algılama modeli (depoda mevcut, derlemede exe'nin yanına kopyalanır)
- **LBPH (Local Binary Patterns Histograms)** yüz tanıyıcı (`OpenCvSharp.Face`)

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```
   git clone https://github.com/Akif099/YMH219-FaceRecognition.git
   ```
2. `FaceRecognition.csproj` dosyasını **Visual Studio 2022 veya üzeri** ile açın (.NET 10 SDK gereklidir). NuGet paketleri ilk derlemede otomatik indirilir.
3. **F5** ile çalıştırın.

## Kullanım

1. **Kamera Başlat**'a basın (veya **Görüntü Seç...** ile bir resim açın).
2. **Etiket** alanına bir isim yazın, kameraya bakın ve **15 Örnek Kaydet**'e basın. Yaklaşık 3 saniye boyunca başınızı hafifçe oynatın.
3. En az bir etiket daha için aynı işlemi tekrarlayın.
4. **Modeli Eğit**'e basın. Artık algılanan yüzlerin üzerinde tahmin edilen isim ve güven yüzdesi görünür.

## Özellikler

- **Görüntü kaynağı:** Kamera Başlat / Durdur (HD 1280×720 istenir) ve dosyadan görüntü seçme (jpg, png, bmp).
- **Yüz algılama:** Haar cascade ile görüntüdeki tüm yüzler bulunur ve dikdörtgenle işaretlenir (aynı karede birden fazla yüz desteklenir).
- **Örnek toplama:** Tek tıkla 15 yüz örneği kaydedilir. Yüzler 100×100 gri tona çevrilir ve ışık dengelemesi (histogram eşitleme) uygulanır.
- **Etiket yönetimi:** Her etiketin örnek sayısı listelenir (10'dan azsa uyarı verilir). Seçili etiket silinebilir; model kalan örneklerle yeniden eğitilir.
- **Tanıma:** LBPH modeli en az 2 etiketle eğitilir. Her yüzün üzerinde tahmin edilen etiket ve güven yüzdesi gösterilir. Mesafe eşiği (95) aşılırsa yüz **"Bilinmiyor"** olarak kırmızı işaretlenir.
- **Kararlı sonuç:** Sonuç paneli, kameraya en yakın (en büyük) yüz için son 10 karedeki tahminlerin çoğunluğunu gösterir.
- **Hata yönetimi:** Kamera açılamazsa, model dosyası bulunamazsa, görüntü okunamazsa, etiket boşsa, yüz algılanmamışsa veya eğitim için yeterli etiket yoksa uygulama çökmez; kullanıcıya açıklayıcı mesaj gösterilir.
- Açılışta daha önce kaydedilmiş örnekler varsa model otomatik eğitilir.

## Nesne Tabanlı Tasarım

| Sınıf | Görevi |
|---|---|
| `YuzAlgilayici` | **Algılama** ("yüz nerede?"): Haar cascade modelini yükler, gri görüntüdeki yüz dikdörtgenlerini döndürür. |
| `YuzTaniyici` | **Tanıma** ("bu yüz kimin?"): Örnekleri etiket klasörlerinde saklar, LBPH modelini eğitir, tahmin yapar; etiket silme. |
| `Form1` | Kamera/görüntü kaynağı, çizim ve kullanıcı etkileşimi. İki sınıfı birlikte kullanır. |

## Ekran Görüntüleri

**Kayıtlı kişi tanınıyor ("ben"):**

![Tanınan yüz](screenshots/1-taninan-yuz.png)

**Aynı kişi farklı görünümle ikinci etiket olarak tanınıyor ("benşapkalı"):**

![İkinci etiket](screenshots/2-ikinci-etiket.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Haar cascade yalnızca **karşıdan bakan** yüzleri algılar; yan profil algılanmaz.
- Az ışıkta veya gölgeli ortamda yanlış algılamalar (yüz olmayan bölgelerde kutu) olabilir. Bu durumda tanıma aşaması genellikle "Bilinmiyor" sonucu verir.
- LBPH ışık değişimine duyarlıdır: örnekler ile test **aynı ışık koşullarında** yapılmalıdır. Arkadan gelen güçlü ışık yüzü karartıp tanımayı zorlaştırır.
- Tanıma yalnızca yüz dikdörtgeninin içine bakar; şapka/kapüşon gibi yüzün dışında kalan farklar ayırt edilmeye az katkı sağlar. Farklı kişilerle yapılan tanıma daha isabetlidir.
- Güven yüzdesi, LBPH mesafesinden türetilen yaklaşık bir göstergedir (`100 - mesafe`).
- Geliştirme fikirleri: derin öğrenme tabanlı algılama/tanıma modelleri (ör. YuNet + SFace), profil yüz desteği.

## Geliştirici

- **Ad Soyad:** Ahmet Akif Yılmaz
- **Öğrenci No:** 250542011
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
