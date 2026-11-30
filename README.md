# YMH219 - Flappy Bird Benzeri Masaüstü Oyunu

## Proje Açıklaması
Bu proje, C# ve .NET Windows Forms teknolojileri kullanılarak geliştirilmiş Flappy Bird benzeri bir masaüstü oyunudur. Uygulama; klavye olay yönetimi (`KeyDown` / `KeyUp`), zamanlayıcı (`Timer`) tabanlı oyun döngüsü, nesne tabanlı sınıf tasarımı, dinamik engel üretimi, çarpışma kontrolü ve kalıcı en yüksek skor kaydı gibi temel ve gelişmiş özellikleri içermektedir.

---

## Kullanılan Teknolojiler
* **Programlama Dili:** C#
* **Arayüz Çatısı:** .NET Windows Forms (WinForms - .NET 8.0)
* **Geliştirme Ortamı:** Visual Studio 2026
* **Grafik ve Çizim:** `System.Drawing` (GDI+ şeffaf metin çizimi ve gömülü kaynak yönetimi)
* **Dosya İşlemleri:** `System.IO` (En yüksek skorun yerel metin dosyasında saklanması)

---

## Kurulum ve Çalıştırma Adımları
1. Bu depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin:
   ```bash
   git clone https://github.com/YusufHexx/YMH219-FlappyBird.git
   ```
2. İndirdiğiniz klasör içerisindeki `.sln` uzantılı çözüm dosyasını **Visual Studio** ile açın.
3. Çözüm derleme yapılandırmasını kontrol edin ve **`F5`** tuşuna basarak (veya üst menüdeki **Start** butonuna tıklayarak) projeyi derleyip çalıştırın.
4. Oyun açıldığında **`SPACE`** tuşuna basarak oyunu başlatabilir, engellere veya zemine çarpmanız durumunda **`R`** tuşu ile oyunu yeniden başlatabilirsiniz.

---

## Uygulamanın Temel Özellikleri
* **Nesne Tabanlı Mimari (OOP):** Oyun mantığı arayüzden ayrıştırılarak `Kus`, `BoruCifti` ve `OyunYoneticisi` sınıfları üzerinden modüler şekilde yönetilmektedir.
* **Dinamik Fizik ve Kanat Animasyonu:** `SPACE` tuşuna basıldığında kuş yukarı yönlü ivme kazanır ve projeye gömülü (`Resources.resx`) kanat açma görseline geçiş yapar; tuş bırakıldığında yer çekimi etkisiyle aşağı yönlü hareket eder.
* **Rastgele Engel Üretimi:** Üst ve alt boru çiftleri her geçişten sonra farklı dikey geçiş boşluklarıyla ekranın sağından yeniden konumlandırılır.
* **Skor, Seviye ve Zorluk Artışı:** Geçilen her engel çifti için skor 1 artar; her 5 puanda bir seviye yükselir ve boruların akış hızı artar.
* **Kalıcı Rekor Kaydı:** Elde edilen en yüksek skor `en_yuksek_skor.txt` dosyasına kaydedilir ve sonraki oturumlarda otomatik olarak yüklenir.
* **Şeffaf Arayüz ve Durum Yönetimi:** Oyun durumu (`Hazir`, `Oynaniyor`, `OyunBitti`) `enum` yapısı ile takip edilir ve skor/uyarı metinleri form ve engeller üzerinde gerçek şeffaflıkla çizilir.

---

## Ekran Görüntüleri

### 1. Oyun Başlangıç Ekranı
![Oyun Başlangıç Ekranı](screenshots/baslangic.png)

### 2. Oyun İçi Oynanış ve Kanat Animasyonu
![Oyun İçi Ekran](screenshots/oynanis.png)

### 3. Oyun Bitti (Game Over) ve Yeniden Başlatma Ekranı
![Oyun Bitti Ekranı](screenshots/oyun_bitti.png)

---

## Bilinen Sınırlamalar / Geliştirme Notları
* Oyun penceresi koordinat tutarlılığını ve engel geçiş oranlarını korumak amacıyla `800x550` piksel boyutunda sabitlenmiştir.
* Çarpışma denetimi `PictureBox.Bounds.IntersectsWith` yöntemiyle dikdörtgen sınır kutuları (AABB) üzerinden gerçekleştirilmektedir.
* İlerleyen sürümlerde arka plan kaydırma (parallax) efekti, farklı zorluk modları ve ses efektleri (`SoundPlayer`) eklenebilir.

---

## Öğrenci Bilgileri
* **Adı Soyadı:** Yusuf Tilli
* **Öğrenci Numarası:** 260541301
* **Ders:** Nesne Tabanlı Programlama (YMH 219)