# 🌍 Travelio — Tur Rezervasyon Platformu

ASP.NET Core MVC ve MongoDB ile geliştirilmiş, **çok dilli** (TR · EN · DE · RU), dinamik bir tur rezervasyon platformu. Ziyaretçiler turları keşfeder, kullanıcılar rezervasyon yapar, yorum yazar, soru sorar ve favorilerini yönetir; yöneticiler turları, tarihleri, kontenjanları ve rezervasyonları yönetir, raporlar ve istatistikler alır.



---

## 📑 İçindekiler

- [Öne Çıkan Özellikler](#-öne-çıkan-özellikler)
- [Ekran Görüntüleri](#-ekran-görüntüleri)
- [Kullanılan Teknolojiler](#-kullanılan-teknolojiler)
- [Proje Mimarisi](#-proje-mimarisi)
- [Veri Modeli (MongoDB)](#-veri-modeli-mongodb)
- [Çoklu Dil Desteği](#-çoklu-dil-desteği)
- [İş Kuralları](#-iş-kuralları)
- [MongoDB Aggregation](#-mongodb-aggregation)
- [Raporlama](#-raporlama)
- [Kimlik Doğrulama ve Yetkilendirme](#-kimlik-doğrulama-ve-yetkilendirme)
- [Kurulum](#-kurulum)
- [Bilinen Sınırlamalar](#-bilinen-sınırlamalar)
- [Geliştirici](#-geliştirici)

---

## ✨ Öne Çıkan Özellikler

### 👤 Ziyaretçi (herkese açık)
- **Ana sayfa:** Popüler turlar (rezervasyon sayısına göre), popüler destinasyonlar, toplam tur / destinasyon / kullanıcı sayıları ve gezgin yorumları dinamik gelir.
- **Tur listeleme:** Destinasyon, kategori, süre, fiyat aralığı, puan ve başlangıç tarihine göre **çoklu filtre**; arama, sıralama (önerilen, puan, fiyat, yeni) ve sayfalama. Aktif filtreler kaldırılabilir etiketler (chip) olarak gösterilir.
- **Tur detayı:** Galeri, rota, öne çıkan özellikler, **accordion** gün gün program, tarihe özel kalan kontenjan, ortalama puan ve **1–5 yıldız dağılımı (%)**, yorumlar, soru-cevap ve benzer turlar.
- **Destinasyonlar**, **Hakkımızda** ve **İletişim** sayfaları. İletişim mesajları veritabanına kaydedilir ve admin panelinden görüntülenir.
- **4 dil** arasında anında geçiş (menüler, butonlar, formlar, sistem mesajları ve tur içerikleri).

### 🧳 Kayıtlı Kullanıcı
- Kayıt ol / giriş yap (Cookie Authentication). **Rezervasyon için giriş zorunludur.**
- **Rezervasyon:** Tarih seçimi, yetişkin ve çocuk sayısı, otomatik toplam tutar (çocuk indirimli), kontenjan kontrolü.
- **Kullanıcı paneli:**
  - **Genel Bakış:** istatistik kartları, yaklaşan seyahat ve son aktiviteler
  - **Rezervasyonlarım:** Yaklaşan / Tamamlanan / İptal sekmeleri, rezervasyon iptali
  - **Favori Turlarım:** tur kartlarındaki kalp ile ekle/kaldır
  - **Yorumlarım:** puan + yorum, düzenleme ve silme
  - **Sorularım:** sorulan sorular ve admin cevapları

### 🛠️ Yönetici (Admin Paneli)
- **Dashboard:** toplam / aktif / pasif tur, toplam rezervasyon ve kullanıcı, bekleyen soru sayısı, bu ay yapılan rezervasyon, en çok rezervasyon alan tur ve **Chart.js** ile son 6 aylık rezervasyon grafiği.
- **Tur yönetimi:** ekleme, güncelleme, silme, aktif/pasif yapma; tur tarihleri, kontenjan ve gün gün program adımlarının yönetimi; çok dilli içerik girişi.
- **Kategori ve destinasyon yönetimi.**
- **Rezervasyon yönetimi:** tur, kullanıcı, tarih ve duruma göre filtreleme; onaylama ve iptal etme (iptalde kontenjan geri verilir).
- **Soru-cevap:** cevaplanmamış sorular listelenir, verilen cevap tur detay sayfasında kullanıcıya görünür.
- **İletişim mesajları:** gelen mesajların görüntülenmesi.
- **Tur katılımcı raporu:** **Excel (ClosedXML)** ve **PDF (QuestPDF)** olarak, sunucuda dosya saklanmadan indirilir.
- **MongoDB Aggregation** ile istatistik ve raporlar.

---

📸 Ekran Görüntüleri
🌐 Ziyaretçi Sitesi
<table> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/d0803b28-7481-4daa-82e9-75d931ae528c" alt="Ana Sayfa" width="100%"><br> <b>Ana Sayfa</b><br><sub>Popüler turlar, destinasyonlar, sayaçlar, yorumlar</sub> </td> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/d4bb0293-de32-44a8-8a30-18030a6c396e" alt="Tur Listeleme" width="100%"><br> <b>Tur Listeleme</b><br><sub>Çoklu filtre, sıralama, sayfalama</sub> </td> </tr> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/865e653d-6804-4b56-83a7-eee33fb57841" alt="Tur Detayı" width="100%"><br> <b>Tur Detayı</b><br><sub>Galeri, program, kontenjan, rezervasyon kartı</sub> </td> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/70fd1e73-e62c-483b-838f-2d1e9c552ded" alt="Tur Detayı - Yorumlar" width="100%"><br> <b>Tur Detayı: Yorumlar</b><br><sub>Yorumlar, yıldız dağılımı, soru-cevap</sub> </td> </tr> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/730406f8-13f2-4df3-b78d-d56c9feda9e5" alt="Destinasyonlar" width="100%"><br> <b>Destinasyonlar</b> </td> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/ffd09c6e-dc71-4782-bad3-894a829f7d1b" alt="Hakkımızda" width="100%"><br> <b>Hakkımızda</b> </td> </tr> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/8cdf1d0a-c942-465a-8ae6-ace310b9c674" alt="İletişim" width="100%"><br> <b>İletişim</b> </td> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/601a9964-091c-460b-b068-ec338f368539" alt="Giriş Yap" width="100%"><br> <b>Giriş Yap</b> </td> </tr> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/a3e2c6a0-b833-4a6e-9410-8fd824501b8f" alt="Kayıt Ol" width="100%"><br> <b>Kayıt Ol</b> </td> <td width="50%"></td> </tr> </table>
👤 Kullanıcı Paneli
<table> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/284dddac-ba1d-41af-8d78-f99c6bb77f71" alt="Genel Bakış" width="100%"><br> <b>Genel Bakış</b> </td> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/faa2ad00-2d3d-4058-b7a3-d42102243374" alt="Rezervasyonlarım" width="100%"><br> <b>Rezervasyonlarım</b><br><sub>Listeleme ve iptal</sub> </td> </tr> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/f90ae3b9-b0e6-4936-b3f4-63242495c992" alt="Favori Turlarım" width="100%"><br> <b>Favori Turlarım</b> </td> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/f78eb1c2-0d53-4205-b889-e2acc993db30" alt="Yorumlarım" width="100%"><br> <b>Yorumlarım</b><br><sub>Düzenleme ve silme</sub> </td> </tr> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/7274a69c-4694-49a1-ae89-1496c72cf236" alt="Sorularım" width="100%"><br> <b>Sorularım</b> </td> <td width="50%"></td> </tr> </table>
🛠️ Admin Paneli
<table> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/4bfcb8e3-00a5-4342-ba0a-3921d4da9d44" alt="Dashboard" width="100%"><br> <b>Dashboard</b><br><sub>İstatistikler ve Chart.js grafikleri</sub> </td> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/e150ff04-e2e8-4bf0-a293-ae2342109be9" alt="Tur Listesi" width="100%"><br> <b>Tur Listesi</b><br><sub>Arama ve filtreleme</sub> </td> </tr> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/df180bdd-e2b5-4da0-9373-cc7da01239b2" alt="Tur Listesi - Kontenjan" width="100%"><br> <b>Tur Listesi: Detay</b><br><sub>Kontenjan doluluğu ve işlemler</sub> </td> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/0caa1a10-c66a-40c2-bdd6-4cab17f1aedc" alt="Tur Ekle / Düzenle" width="100%"><br> <b>Tur Ekle / Düzenle</b><br><sub>Çok dilli içerik, tarihler, program</sub> </td> </tr> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/2acaddb8-46e4-4421-837b-1b217ee3741f" alt="Rezervasyonlar" width="100%"><br> <b>Rezervasyonlar</b><br><sub>Filtreleme, onay / iptal</sub> </td> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/3c48ea6b-d20c-4ed5-8e98-325dd9fbcfd9" alt="Sorular" width="100%"><br> <b>Sorular</b><br><sub>Cevaplama</sub> </td> </tr> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/fce346bf-f23e-496c-bc07-7781218c9569" alt="Kategoriler" width="100%"><br> <b>Kategoriler</b> </td> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/5274350c-82bb-4578-a998-93a0f61b1769" alt="Destinasyonlar" width="100%"><br> <b>Destinasyonlar</b> </td> </tr> <tr> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/bc72190f-ad29-471d-99d7-aa20303febbe" alt="Kullanıcılar" width="100%"><br> <b>Kullanıcılar</b> </td> <td width="50%" align="center"> <img src="https://github.com/user-attachments/assets/02b12ab1-631a-4c47-b92a-aaf337c6538f" alt="İletişim Mesajları" width="100%"><br> <b>İletişim Mesajları</b> </td> </tr> </table>
📄 Katılımcı Raporu
<table> <tr> <td width="33%" align="center"> <img src="https://github.com/user-attachments/assets/c02e9366-dd09-423e-ad22-d51a64a32bed" alt="Rapor penceresi" width="100%"><br> <b>Rapor Penceresi</b><br><sub>Tur tarihi ve iptal seçimi</sub> </td> <td width="33%" align="center"> <img src="https://github.com/user-attachments/assets/8bc60425-afaf-4b00-b269-9ed2d0a6f793" alt="Excel çıktısı" width="100%"><br> <b>Excel Çıktısı</b> </td> <td width="33%" align="center"> <img src="https://github.com/user-attachments/assets/2edd960f-2144-4d75-b15a-5f9b9c953f76" alt="PDF çıktısı" width="100%"><br> <b>PDF Çıktısı</b> </td> </tr> </table>


---

## 🧰 Kullanılan Teknolojiler

| Katman | Teknoloji |
|---|---|
| Web çatısı | ASP.NET Core MVC (Areas: `Admin`, `User`) |
| Veritabanı | MongoDB + MongoDB.Driver |
| Kimlik doğrulama | Cookie Authentication (rol bazlı: `Admin`, `User`) |
| Doğrulama | FluentValidation |
| Nesne eşleme | AutoMapper |
| Çoklu dil | ASP.NET Core Localization (`IStringLocalizer`, `.resx`) |
| Raporlama | ClosedXML (Excel), QuestPDF (PDF) |
| Grafik | Chart.js |
| Arayüz | Bootstrap 5, Sora ve Inter yazı tipleri, özel CSS |

---

## 🏗️ Proje Mimarisi

Katmanlı bir yapı kullanılır: **Controller → Service → MongoDB**. Kullanıcıya dönük sayfalar için view-model üreten "UI servisleri", yönetim işlemleri için ayrı CRUD servisleri vardır.

```
Travel.Web
├── Areas
│   ├── Admin                      # Yönetim paneli (Controllers, Views)
│   └── User                       # Kullanıcı paneli
│       ├── Controllers            # Dashboard, Reservation, Favorites, Comment, Question
│       └── Views                  # Hesap layout'u + her bölümün sayfası
├── Controllers                    # Home, Tour, Destinations, About, Contact, Account, Language
├── DTOs                           # TourDtos, CategoryDtos, DestinationDtos, QuestionDtos, ...
├── Entities                       # Tour, Category, Destination, Reservation, Comment, Question, Favorite, AppUser, ContactMessages
├── Mappings                       # AutoMapper profilleri
├── Models/ViewModels              # Sayfa view-model'leri (TourCardVm, TourDetailVm, UserDashboardVm, ...)
├── Resources                      # SharedResource.resx (TR) + .en / .de / .ru
├── Services
│   ├── TourServices, CategoryServices, DestinationServices, ReservationServices, ...
│   ├── CommentServices, QuestionServices
│   └── UiServices                 # HomeService, TourBrowseService, TourDetailService, ...
├── Validations                    # FluentValidation kuralları
├── Settings                       # Veritabanı ayarları (IDatabaseSettings)
├── Views                          # Herkese açık sayfalar ve ortak layout / partial'lar
└── wwwroot                        # css, js, görseller
```

**Tasarım kararları**
- Ortak parçalar (`_Layout`, `_TourCard`, `_DestCard`, `_PageHead`, `_LanguageSwitcher`, hesap menüsü) partial olarak yeniden kullanılır.
- Kullanıcı paneli, ortak bir **hesap layout'u** (sol menü + içerik) içinde çalışır; her bölüm kendi controller'ı ve sayfasıyla ayrıdır.
- Tüm POST işlemleri `ValidateAntiForgeryToken` ile korunur; kullanıcı kimliği hiçbir zaman formdan değil, oturumun claim'inden alınır.

---

## 🗄️ Veri Modeli (MongoDB)

**Koleksiyonlar:** `Tours`, `Destinations`, `Categories`, `Reservations`, `Users`, `Comments`, `Questions`, `Favorites` ve iletişim formu için `ContactMessages`.

Tur tarihleri, gün gün program, galeri ve öne çıkan özellikler **Tour dokümanının içinde (embedded / nested)** tutulur; böylece bir tur tek okumayla eksiksiz gelir.

```jsonc
// Tours koleksiyonundan örnek (sadeleştirilmiş)
{
  "_id": "…",
  "Title":       { "tr": "Roma & Toskana Keşfi", "en": "Rome & Tuscany Discovery" },
  "Description": { "tr": "…", "en": "…" },
  "Price": 39900,
  "Country": "İtalya",
  "City": "Roma",
  "DurationDays": 6,
  "CoverImageUrl": "…",
  "GalleryImages": ["…", "…"],
  "Features": ["…", "…"],
  "DayPrograms": [
    { "DayNumber": 1, "Title": {…}, "Description": {…}, "City": "Roma", "Transport": "…", "Meal": "…" }
  ],
  "TourDates": [
    { "Id": "…", "StartDate": "2027-03-12", "RemainingQuota": 20 },
    { "Id": "…", "StartDate": "2027-04-09", "RemainingQuota": 12 }
  ],
  "CategoryId": "…",
  "DestinationId": "…",
  "IsActive": true
}
```

Tur başlığı ve açıklaması gibi içerik alanları `{ "dil": "metin" }` sözlüğü olarak saklanır (bkz. [Çoklu Dil Desteği](#-çoklu-dil-desteği)).

---

## 🌐 Çoklu Dil Desteği

Proje **Türkçe, İngilizce, Almanca ve Rusça** çalışır. İki ayrı mekanizma kullanılır:

1. **Arayüz metinleri (menü, buton, form, hata mesajı):**
   - `SharedResource.resx` (Türkçe, varsayılan) ve `.en` / `.de` / `.ru` dosyaları.
   - Görünümlerde `@L["Anahtar"]` ile çağrılır (`IStringLocalizer<SharedResource>`).
   - Doğrulama mesajları (FluentValidation), `ModelState` ve `TempData` mesajları da resx anahtarlarına bağlıdır.
   - Seçilen dil **cookie** ile saklanır, `_LanguageSwitcher` bileşeni ve `LanguageController` ile değiştirilir.
2. **Veritabanı içeriği (tur, kategori, destinasyon adları ve açıklamaları):**
   - `Dictionary<string, string>` olarak MongoDB'de saklanır.
   - Gösterilirken sıra: **seçili dil → Türkçe → İngilizce → ilk dolu değer**. Eksik çeviri varsa sayfa boş kalmaz.

> Not: Admin paneli yalnızca Türkçedir.

---

## 📐 İş Kuralları

**Rezervasyon ve kontenjan**
- Bir turun birden fazla başlangıç tarihi olabilir, **her tarihin kontenjanı bağımsızdır**.
- Rezervasyon sonrası ilgili tarihin kontenjanı düşer; **kontenjan 0 olduğunda yeni rezervasyon alınmaz** (tarih seçilemez, "Tükendi" görünür).
- Seçilen kişi sayısı kalan kontenjanı aşamaz (arayüzde ve sunucuda kontrol edilir).
- Toplam ücret otomatik hesaplanır: yetişkin tam fiyat, çocuk indirimli fiyat.
- Durumlar: **Beklemede → Onaylandı → İptal Edildi**; yönetici onaylar veya iptal eder.
- Kullanıcı yalnızca **kendi** rezervasyonunu, **tur başlamadan önce** iptal edebilir. İptalde kontenjan geri verilir.
- Geçmiş tarihe rezervasyon yapılamaz.

**Yorum, puan ve soru**
- Puan 1–5 arası; yorum en fazla 500 karakter.
- Bir kullanıcı bir tura **tek yorum** yapabilir (düzenleyebilir veya silebilir); ortalama puanın tek kişi tarafından şişirilmesi engellenir.
- Kullanıcı yalnızca kendi yorumunu ve sorusunu düzenleyip silebilir.
- Sorular admin tarafından cevaplanır; **sadece cevaplanmış sorular** tur detayında herkese gösterilir, kullanıcı kendi sorusunu "Sorularım" sayfasında görür.

**Favoriler**
- Tek tuşla ekle / kaldır (toggle); aynı tur iki kez eklenemez, olmayan ya da pasif bir tur eklenemez.

---

## 📊 MongoDB Aggregation

İstatistiklerin bir bölümü klasik `Find()` yerine **Aggregation Pipeline** ile hazırlanır:

- En çok rezervasyon alan 5 tur
- Kategori bazında tur sayısı
- Destinasyon bazında rezervasyon sayısı
- Aylık rezervasyon sayıları (dashboard grafiği)
- En yüksek gelir sağlayan tur
- Ortalama tur puanı

Ana sayfadaki "popüler turlar" ve tur kartlarındaki puan ortalamaları da iptal edilmemiş rezervasyonlar ve yorumlar üzerinden gruplama ile hesaplanır.

---

## 📄 Raporlama

Admin panelinde tur bazında **"Rapor Al"** ile katılımcı raporu üretilir:

| Format | Kütüphane |
|---|---|
| Excel (`.xlsx`) | ClosedXML |
| PDF | QuestPDF |

- **Alanlar:** Ad Soyad, E-posta, Telefon, Tur, Tur Tarihi, Yetişkin, Çocuk, Toplam Kişi, Rezervasyon Tarihi, Toplam Ücret, Durum.
- Rapor yalnızca tüm tur için değil, **seçilen tur tarihine göre** de filtrelenebilir.
- Dosya sunucuya yazılmaz; **`MemoryStream`** üzerinden doğrudan indirilir.

---

## 🔐 Kimlik Doğrulama ve Yetkilendirme

- **Cookie Authentication**; oturum açıldığında kullanıcı kimliği, ad, e-posta ve rol claim olarak saklanır.
- Roller: `Admin` ve `User`. Admin paneli yalnızca `Admin` rolüne açıktır; kullanıcı paneli giriş zorunludur.
- Giriş sonrası `returnUrl` ile kullanıcı geldiği sayfaya döner (yalnızca yerel adresler kabul edilir).
- Şifre kuralı: en az 8 karakter, en az bir büyük harf ve bir rakam.
- Tüm kullanıcı işlemlerinde (yorum, soru, favori, rezervasyon) sahiplik kontrolü sunucuda yapılır.

---

## 🚀 Kurulum

### Gereksinimler
- [.NET SDK](https://dotnet.microsoft.com/download) (projenin hedeflediği sürüm)
- [MongoDB](https://www.mongodb.com/try/download/community) (yerel veya Atlas)

### Adımlar

```bash
# 1) Depoyu klonla
git clone https://github.com/<kullanici-adi>/<repo-adi>.git
cd <repo-adi>

# 2) Bağlantı ayarlarını düzenle (appsettings.json)

# 3) Çalıştır
dotnet restore
dotnet run
```

`appsettings.json` içindeki veritabanı ayarlarını kendi ortamına göre düzenle (alan adları projedeki `DatabaseSettings` sınıfına göre):

```json
{
  "DatabaseSettings": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "TravelioDb",
    "TourCollectionName": "Tours",
    "CommentCollectionName": "Comments",
    "UserCollectionName": "Users"
  }
}
```

Uygulama varsayılan olarak `https://localhost:7100` adresinde açılır.

### Deneme verisi
Admin panelinden önce **kategori ve destinasyonları**, sonra **turları** (tarihler ve gün gün programla birlikte) ekle. Ardından siteden kayıt olup rezervasyon, yorum, soru ve favori akışlarını deneyebilirsin.

> **Admin hesabı:** `<admin e-posta>` / `<şifre>` *(kendi ortamına göre doldur)*

---

## ⚠️ Bilinen Sınırlamalar

- Admin paneli yalnızca Türkçedir; çok dillilik kullanıcıya dönük sitede uygulanmıştır.
- Tur detaydaki "dahil olanlar / olmayanlar" ve buluşma noktası bilgisi veri modelinde yer almadığı için gösterilmez.
- Yorum yazmak için tura katılmış olma şartı aranmaz; giriş yapmış her kullanıcı yorum yapabilir.
- Tur listesinde filtreleme ve sıralama sunucu tarafında bellek üzerinde yapılır; çok büyük veri setleri için veritabanı sorgusuna taşınabilir.

---

## 🗺️ Gelecek Geliştirmeler

- Rezervasyon için ödeme entegrasyonu
- E-posta bildirimleri (rezervasyon onayı, soru cevabı)
- Profil bilgilerini düzenleme ve şifre değiştirme
- Admin panelinde çoklu dil
- Birim ve entegrasyon testleri

---

