# Sarı Not Defteri Uygulaması (YMH219-NotepadApp)

YMH 219 Nesne Tabanlı Programlama dersi kapsamında geliştirilen, C# ve Windows Forms tabanlı masaüstü not defteri uygulaması.

## Kullanılan Teknolojiler ve Kütüphaneler
* C# (.NET / Windows Forms)
* `System.Text.Json` (JSON serileştirme ve kalıcı veri saklama)
* Git ve GitHub

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarına klonla veya ZIP olarak indir:
   `git clone https://github.com/Melikeee-hub/YMH219-NotepadApp.git`
2. `YMH219-NotepadApp.slnx` dosyasını Visual Studio ile aç.
3. Üst menüden **Derle > Çözümü Derle** seçeneğiyle projeyi derle ve **Başlat** (`F5`) ile çalıştır.

## Temel ve İsteğe Bağlı Özellikler
* Yeni not oluşturma, başlık ve içerik düzenleme, mevcut notu silme
* Notların `notlar.json` dosyasına kaydedilmesi ve uygulama açılışında otomatik yüklenmesi
* Başlık veya içerik metnine göre anlık arama ve filtreleme
* Oluşturulma ve son düzenlenme tarihlerinin görüntülenmesi
* Seçili notu `.txt` dosyası olarak dışa aktarma
* Bozuk/eksik dosya ve G/Ç durumları için `try-catch` hata yönetimi
* Sıcak sarı tonlarda özelleştirilmiş kullanıcı arayüzü

## Ekran Görüntüleri

### 1. Not Kaydetme ve Bilgi Mesajı
![Not Kaydetme Ekranı](resim1.png)

### 2. Not Listeleme ve Düzenleme Ekranı
![Not Listeleme Ekranı](resim2.png)

### 3. Başlık ve İçerikte Anlık Arama / Filtreleme
![Arama ve Filtreleme Ekranı](resim3.png)

## Bilinen Sınırlamalar ve Geliştirme Notları
* Notlar yerel diskte `notlar.json` dosyasında tutulur; bulut senkronizasyonu bulunmamaktadır.
* İlerleyen sürümlerde zengin metin biçimlendirme (kalın, italik, yazı tipi seçimi) ve kategori etiketleme özellikleri eklenebilir.

## Geliştirici Bilgileri
* **Ad Soyad:** Melike Keke
* **Öğrenci Numarası:** 250541003
