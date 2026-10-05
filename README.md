# 🍽️ KIMIZ - Kafe ve Restoran Yemek Adisyon Sistemi

<p align="center">
  <strong>Nesneye Yönelik Programlama (NTP) prensipleriyle C# ve Windows Forms kullanılarak geliştirilmiş, JSON tabanlı masa ve sipariş yönetim otomasyonu.</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET_Framework-4.7.2+-512BD4?style=for-the-badge&logo=dotnet" alt=".NET Framework" />
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp" alt="C#" />
  <img src="https://img.shields.io/badge/Windows_Forms-Desktop_App-0078D7?style=for-the-badge" alt="WinForms" />
  <img src="https://img.shields.io/badge/Newtonsoft.Json-v13.0-000000?style=for-the-badge" alt="Newtonsoft.Json" />
</p>

---

## 📌 Proje Hakkında

**KIMIZ Adisyon Sistemi**, kafe ve restoran işletmelerinin günlük operasyonlarını (masa durumları, sipariş alımı, masa transferi, ödeme/hesap kapatma ve menü yönetimi) kolay ve hatasız bir şekilde yönetebilmesi için tasarlanmış bir masaüstü otomasyonudur.

Veriler harici bir SQL sunucusuna ihtiyaç duymadan, **`Newtonsoft.Json`** kütüphanesi ile yerel `veri.json` dosyasında güvenli bir şekilde saklanır ve uygulama her açıldığında kaldığı yerden devam eder.

---

## ✨ Temel Özellikler

- 🪑 **Görsel Masa Takibi:** 
  - Masaların anlık doluluk durumları (Boş / Dolu) görsel simgelerle listelenir.
  - Masaya tıklandığında anında sipariş yönetim ekranı açılır.
- 📝 **Hızlı ve Kolay Sipariş Girişi:**
  - Menüdeki ürünlerden adet seçilerek masaya ekleme, çıkarma ve anlık toplam hesaplama.
- 🔄 **Masa Taşıma / Aktarma:**
  - Müşteri yer değiştirdiğinde aktif siparişi tek tıkla başka bir boş masaya aktarabilme.
- 💳 **Ödeme Alma ve Sipariş İptali:**
  - "Ödeme Alındı" seçeneğiyle hesabı kapatıp ciroyu kaydetme veya "Sipariş İptal" ile masayı sıfırlama.
- 📚 **Geçmiş Siparişler & Raporlama:**
  - Kapanan ve iptal edilen tüm siparişlerin tarih, masa numarası ve ödenen tutar geçmişini inceleme.
- 🍔 **Ürün ve Menü Yönetimi:**
  - Menüye yeni ürün ekleme, fiyat güncelleme ve ürün silme işlemleri.
- 💾 **Kalıcı JSON Veritabanı:**
  - Program kapatılsa dahi tüm masalar, menü ve geçmiş siparişler `veri.json` dosyasında korunur.

---

## 🏗️ Mimari ve Proje Yapısı

Katmanlı mimariye uygun olarak UI ve Veri modelleri iki ayrı projede modüler olarak ayrılmıştır:

```bash
NTP Yemek Adisyon Sistemi/
│
├── NTP Yemek Adisyon Sistemi/         # Kullanıcı Arayüzü (UI) Katmanı
│   ├── Form1.cs                      # Ana Masa Görünümü ve Masa Yönetimi
│   ├── SiparisForm.cs                # Masaya Özel Sipariş Alma & Hesap Kapatma
│   ├── UrunlerForm.cs                 # Menü ve Ürün Tanımlama Ekranı
│   ├── GecmisSiparislerForm.cs        # Kapanan Siparişler Rapor Ekranı
│   ├── Resources/                    # Masa ikonları (masabos.png, masadolu.png)
│   └── App.config
│
├── NTP Yemek Adisyon Sistemi.Data/    # Veri Modelleri (Business / Data Katmanı)
│   ├── KafeVeri.cs                   # Ana Veritabanı Modeli (Aktif/Geçmiş Siparişler & Ürünler)
│   ├── Siparis.cs                    # Masa Sipariş Modeli ve Hesaplama Metotları
│   ├── SiparisDetay.cs               # Sipariş Kalemleri (Ürün, Adet, Fiyat)
│   ├── SiparisDurum.cs               # Sipariş Durum Enum'ı (Aktif, Odendi, Iptal)
│   └── Urun.cs                       # Ürün Varlık Modeli
│
├── NTP Yemek Adisyon Sistemi.sln      # Visual Studio Solution Dosyası
├── .gitignore                         # Build, temp ve veri dosyalarını filtreleme
└── README.md
```

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler:
- **İşletim Sistemi:** Windows 10 / 11
- **IDE:** Visual Studio 2019, 2022 veya üzeri
- **Framework:** .NET Framework 4.7.2 veya üzeri

### Adımlar:

1. **Projeyi Klonlayın:**
   ```bash
   git clone https://github.com/AhmetEmirCetin/Yemek_Adisyon_Sistemi_NTP.git
   cd Yemek_Adisyon_Sistemi_NTP
   ```

2. **Visual Studio ile Açın:**
   - `NTP Yemek Adisyon Sistemi.sln` dosyasına çift tıklayarak projeyi Visual Studio'da açın.

3. **NuGet Paketlerini Geri Yükleyin:**
   - Visual Studio menüsünden: `Tools -> NuGet Package Manager -> Restore NuGet Packages`
   - *(Newtonsoft.Json otomatik olarak indirilecektir)*

4. **Projeyi Derleyin ve Başlatın:**
   - `F5` tuşuna basarak veya `Start / Başlat` butonuna tıklayarak uygulamayı çalıştırın.

---

## 📸 Ekran Görüntüleri ve Akış

1. **Ana Ekran:** Tüm masaların durumlarını gösteren ızgara görünümü.
2. **Sipariş Ekranı:** Masaya özel sipariş listesi, toplam tutar, masa taşıma ve ödeme butonları.
3. **Ürün Yönetimi:** Yeni ürün ekleme ve birim fiyat güncelleme formu.
4. **Geçmiş Siparişler:** Tamamlanan işlemlerin dökümü.

---

## 📄 Lisans
Bu proje eğitim ve kişisel gelişim amacıyla geliştirilmiştir. [MIT Lisansı](LICENSE) kapsamında kullanılabilir.
