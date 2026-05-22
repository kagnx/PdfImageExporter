# Flipbook Extractor & High-DPI PDF Converter 🚀

Modern **HTML5, React ve Vue** tabanlı flipbook (online dergi/kitap) sitelerinde bulunan gömülü e-kitapları, ağ trafiği üzerinden sızarak yakalayan ve yüksek kalitede (**300 - 1200 DPI**) sıkıştırılmış PDF belgelerine dönüştüren, kurulum gerektirmeyen (**standalone**) gelişmiş bir Windows masaüstü uygulamasıdır.

---

## 🌟 Öne Çıkan Özellikler

- 🛰️ **Gelişmiş Ağ Trafiği Dinleyicisi (Sniffer):** Sitenin ön yüzündeki sağ tık, kaynak kodu gizleme veya ekran görüntüsü yasaklarına takılmadan, doğrudan Chromium ağ boru hattından ham veri akışını dinleyerek resim ve PDF'leri orijinal pikselleriyle yakalar.
- 🤖 **Akıllı Otomatik Çevirme Botu (Auto-Flip):** Gömülü JavaScript otomasyon altyapısı sayesinde üyelikli veya korumalı sitelerdeki sayfaları kendi kendine sonuna kadar ilerletir ve kitap bittiğinde otomatik olarak durur.
- ⚡ **Asenkron ve Donmayan Mimari (Thread-Safe):** Ağdan gelen verilerin diske yazılması ve devasa çözünürlüklerdeki PDF dönüştürme işlemleri tamamen arka plan görevlerine (`Task.Run`) devredilmiştir. İşlem sırasında arayüz asla kilitlenmez veya *"Yanıt Vermiyor"* konumuna düşmez.
- 📐 **Vektörel Yüksek DPI Ölçeklendirme:** Ekran çözünürlüğünde yakalanan sayfaları SkiaSharp grafik motoruyla pürüzsüz biçimde büyüterek baskı kalitesinde (**300 DPI, 600 DPI, 1200 DPI**) çıktılar üretir.
- 🗜️ **Kullanıcı Tercihli WebP Sıkıştırması:** Arayüzdeki onay kutusu üzerinden aktif edilebilen entegre WebP kodlayıcı sayesinde, PDF kalitesinden ödün vermeden dosya boyutunu %70'e varan oranda küçültür.
- 📂 **Çift Sayfa Bölme Altyapısı (Geliştirilebilir):** Yatay/geniş yüklenen dergi sayfalarını tam ortadan dikey olarak keserek PDF içinde sıralı tekli sayfalar haline getirebilecek hazır kod katmanına sahiptir.

---

## 🛠️ Kullanılan Teknolojiler

- **Dil / Platform:** C# .NET 10 (Windows Forms)
- **Tarayıcı Motoru:** Microsoft WebView2 (Chromium tabanlı gömülü Edge)
- **Grafik & PDF Çizim Motoru:** SkiaSharp v3 (Cross-platform 2D grafik API)
- **PDF Çekirdek Okuyucu:** Docnet.Core (Yerel PDF dönüştürme işlemleri için)

---

## 🚀 Kurulum ve Dağıtım (Deployment)

Uygulama tamamen **Self-Contained (Bağımsız)** olarak paketlenmiştir. Kullanıcının bilgisayarında .NET Runtime veya ek bir kütüphane yüklü olmasa dahi tek başına çalışır.

### Geliştiriciler İçin Çalıştırma:
1. Projeyi bilgisayarınıza kopyalayın (`git clone`).
2. Visual Studio ile `.sln` dosyasını açın.
3. Bağımlılıkların yüklenmesi için NuGet paketlerini geri yükleyin (Restore).
4. `Release` modunda projeyi başlatın.

---

## 📖 Kullanım Rehberi

1. Üst kısımdaki adres çubuğuna e-kitabın veya flipbook'un bulunduğu internet adresini yazın ve **"web"** butonuna basın.
2. *(Eğer gerekiyorsa)* Açılan tarayıcı ekranından üyeliğinize giriş yapın ve kitabın **1. sayfasını** ekrana getirin.
3. NumericUpDown kutusundan istediğiniz hedef çözünürlüğü (Örn: `300` veya `600` DPI) seçin ve **"pdf Sıkıştır"** tercihini ayarlayın.
4. Sağ üstteki yeşil **"RUN"** butonuna basın. Bot otomatik olarak sayfaları sonuna kadar çevirecek ve kitap bittiğinde asenkron olarak yüksek kaliteli PDF dosyasını masaüstünüze kaydedecektir.

---

## 👨‍💻 Geliştirici

- **Oğuz Kaan** - *Yüksek Kaldırım Ustası*
- GitHub: [@OguzKaan](https://github.com)

---

## ⚠️ Yasal Uyarı (Disclaimer)

Bu araç tamamen eğitim, kişisel arşivleme ve erişilebilirlik amacıyla geliştirilmiştir. Telif hakkıyla korunan içeriklerin izinsiz olarak çoğaltılması veya ticari amaçlarla dağıtılması yasal sorumluluk doğurabilir. Kullanıcılar, bu aracı kullanırken hedef sitelerin kullanım koşullarına ve yerel telif hakkı yasalarına uymakla yükümlüdür.
