# ⚽ Serie A Football Center

### ASP.NET Core Web API | ASP.NET Core MVC | Football League Management System

Serie A Football Center, İtalya futbol liginin puan durumunu, haftalık fikstürünü, karşılaşma sonuçlarını ve maç olaylarını yönetmek amacıyla geliştirilmiş API tabanlı bir futbol ligi yönetim sistemidir.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-Backend-239120?style=for-the-badge)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL_Server-Database-CC2927?style=for-the-badge)

![EF Core](https://img.shields.io/badge/Entity_Framework_Core-ORM-512BD4?style=for-the-badge)
![AutoMapper](https://img.shields.io/badge/AutoMapper-DTO_Mapping-DD0031?style=for-the-badge)
![Swagger](https://img.shields.io/badge/Swagger-API_Testing-85EA2D?style=for-the-badge&logo=swagger)
![Bootstrap](https://img.shields.io/badge/Bootstrap-Frontend-7952B3?style=for-the-badge&logo=bootstrap)

**RESTful API • Dynamic Standings • Match Management • API Integration • Business Rules**

---

## ✨ Proje Hakkında

Serie A Football Center, .NET 10, ASP.NET Core Web API, ASP.NET Core MVC, Entity Framework Core ve SQL Server kullanılarak geliştirilmiş bir futbol ligi yönetim uygulamasıdır.

Proje, aynı Solution içerisinde birbirinden bağımsız iki uygulamadan oluşmaktadır:

- **SerieA.API:** Veritabanı işlemlerini, iş kurallarını, veri doğrulama süreçlerini ve REST API endpointlerini yönetir.
- **SerieA.WebUI:** API üzerinden alınan verileri kullanıcı ve yönetim panellerinde görüntüler.

MVC uygulaması veritabanına doğrudan erişmemektedir. Tüm veri okuma, oluşturma, güncelleme ve silme işlemleri HTTP istekleri aracılığıyla API üzerinden gerçekleştirilmektedir.

Projenin temel amacı, REST API geliştirme, ilişkisel veritabanı yönetimi, API tüketimi, DTO kullanımı ve backend iş kurallarının gerçek bir uygulama senaryosu üzerinde uygulanmasıdır.

---

## 🏆 Dinamik Puan Durumu ve Lig İstatistikleri

Serie A Football Center, tamamlanan karşılaşmaların sonuçlarını kullanarak lig puan durumunu dinamik olarak hesaplamaktadır.

Puan durumu için veritabanında ayrı bir tablo kullanılmamaktadır. Takımların istatistikleri, kayıtlı maç sonuçları üzerinden LINQ sorguları ve puan hesaplama algoritması ile oluşturulmaktadır.

### 📊 Genel Lig İstatistikleri

- Lider takım ve toplam puanı
- Tamamlanan karşılaşma sayısı
- Lig genelinde atılan toplam gol
- En fazla gol atan takım
- 20 takımın güncel lig sıralaması

### 📋 Puan Hesaplama Sistemi

| Maç Sonucu | Puan |
|---|---:|
| Galibiyet | 3 |
| Beraberlik | 1 |
| Mağlubiyet | 0 |

Takımların lig sıralaması aşağıdaki kriterlere göre belirlenmektedir:

1. Toplam puan
2. Gol averajı
3. Atılan toplam gol

Yalnızca tamamlanmış ve skor bilgileri bulunan karşılaşmalar puan hesaplamasına dahil edilmektedir.

Maç sonuçları güncellendiğinde puan durumu, API üzerinden yeniden hesaplanarak kullanıcı arayüzüne yansıtılmaktadır.

### 📸 Lig Puan Durumu

<img width="1919" height="1079" alt="Ekran görüntüsü 2026-12-13 043131" src="https://github.com/user-attachments/assets/0884ad75-eda6-4c00-a717-de1bf48825c4" />

### 📈 Puan Dağılımı ve Takım Performansları

Lig sıralamasındaki ilk 10 takımın puan dağılımı grafiksel olarak gösterilmektedir.

<img width="1919" height="1079" alt="Ekran görüntüsü 2026-12-13 043158" src="https://github.com/user-attachments/assets/6380c1c9-56fc-4c37-98af-ed28db9194ea" />

---

## 📅 Haftalık Fikstür ve Karşılaşmalar

Haftalık Fikstür ekranı, lig karşılaşmalarının haftalara göre görüntülenmesini sağlamaktadır.

Bu ekran üzerinden;

- 1–38. haftalar arasında geçiş yapma
- Ev sahibi ve deplasman takımlarını görüntüleme
- Takım logolarını inceleme
- Maç sonuçlarını görüntüleme
- Karşılaşma tarihi ve saatini takip etme
- Stadyum bilgilerini görüntüleme
- Maç durumlarını inceleme
- Karşılaşma detaylarına erişme

işlemleri gerçekleştirilebilmektedir.

### 🔄 Maç Durumları

Karşılaşmalar Enum yapısı kullanılarak beş farklı durum üzerinden yönetilmektedir.

| Durum | Açıklama |
|---|---|
| Scheduled | Planlanan karşılaşma |
| InProgress | Devam eden karşılaşma |
| Completed | Tamamlanan karşılaşma |
| Postponed | Ertelenen karşılaşma |
| Cancelled | İptal edilen karşılaşma |

### 📸 Haftalık Fikstür Ekranı

<img width="1919" height="1079" alt="Ekran görüntüsü 2026-12-13 043415" src="https://github.com/user-attachments/assets/b9aa35e5-bf56-4cd3-a72d-1d817302513b" />

---

## ⚽ Maç Detayları ve Karşılaşma Olayları

Maç Detayları ekranı, karşılaşmaya ait tüm temel bilgilerin ve maç içerisinde gerçekleşen olayların tek bir arayüz üzerinden görüntülenmesini sağlamaktadır.

### 🏟️ Karşılaşma Bilgileri

- Ev sahibi ve deplasman takımları
- Maç sonucu
- Karşılaşma haftası
- Maç tarihi ve saati
- Stadyum bilgisi
- Güncel maç durumu

### ⚽ Gol Bilgileri

Karşılaşmada kaydedilen goller, ilgili takım ve oyuncu bilgileriyle birlikte gösterilmektedir.

Her gol kaydında golü atan oyuncunun adı, takımı ve gol dakikası bulunmaktadır.

### 🟨 Sarı ve Kırmızı Kartlar

Karşılaşma içerisinde kaydedilen kartlar; oyuncu adı, takım, dakika ve kart türü bilgileriyle listelenmektedir.

Kart türleri Enum yapısı kullanılarak yönetilmektedir.

### 🔄 Oyuncu Değişiklikleri

Oyuncu değişikliklerinde oyuna giren ve oyundan çıkan oyuncular, ilgili takım ve değişiklik dakikasıyla birlikte görüntülenmektedir.

Maç detayları, ilişkili verilerin Entity Framework Core üzerinden yüklenmesi ve iç içe DTO yapılarıyla API üzerinden sunulmasıyla oluşturulmaktadır.

### 📸 Maç Detay Ekranı

<img width="1919" height="1079" alt="Ekran görüntüsü 2026-12-13 043331" src="https://github.com/user-attachments/assets/5f3dc64d-740f-4432-b8f8-6d25bec6eded" />

---

## 🏟️ Serie A Takımları

Takımlar ekranında ligde kayıtlı 20 takım, modern kart tasarımları üzerinden görüntülenmektedir.

Her takım için;

- Takım adı
- Takım logosu
- Bulunduğu şehir
- Stadyum bilgisi

sunulmaktadır.

Takım veya şehir adına göre dinamik arama yapılabilmektedir.

### 📸 Takımlar Ekranı

<img width="1919" height="1079" alt="Ekran görüntüsü 2026-12-13 044322" src="https://github.com/user-attachments/assets/2f3b2b10-dc44-4e97-9622-6f72de21aee6" />

---

## ⚙️ Yönetim Paneli

Serie A Football Center, lig verilerinin merkezi olarak yönetilebilmesi amacıyla ayrı bir yönetim arayüzüne sahiptir.

Yönetim paneli üzerinden takım kayıtları, karşılaşmalar, maç sonuçları, goller, kartlar ve oyuncu değişiklikleri yönetilebilmektedir.

Yönetim işlemleri doğrudan veritabanı üzerinden değil, REST API endpointleri aracılığıyla gerçekleştirilmektedir.

---

## 🏟️ Takım Yönetimi

Takım Yönetimi ekranı üzerinden ligde kayıtlı takımlar merkezi olarak yönetilmektedir.

Bu ekran üzerinden;

- Yeni takım oluşturma
- Takım bilgilerini güncelleme
- Takım logosu tanımlama
- Şehir ve stadyum bilgilerini yönetme
- Takım veya şehir adına göre arama
- Takım kayıtlarını silme
- Toplam takım, şehir ve stadyum sayılarını görüntüleme

işlemleri gerçekleştirilebilmektedir.

Backend tarafında aynı isimle birden fazla takım oluşturulması ve kayıtlı karşılaşması bulunan takımların silinmesi engellenmektedir.

### 📸 Admin Takım Yönetimi

<img width="1919" height="1079" alt="Ekran görüntüsü 2026-12-13 043549" src="https://github.com/user-attachments/assets/c4b95187-0dd9-415a-b121-703cf2bba4ff" />

---

## 📋 Maç Yönetimi

Maç Yönetimi ekranı, lig karşılaşmalarının oluşturulması ve mevcut maç bilgilerinin yönetilmesini sağlamaktadır.

Yönetim ekranında;

- Toplam karşılaşma sayısı
- Tamamlanan maçlar
- Planlanan maçlar
- Devam eden karşılaşmalar
- Takım adına göre arama
- Haftaya göre filtreleme
- Maç durumuna göre filtreleme
- Maç detaylarını görüntüleme
- Maç bilgilerini güncelleme ve silme

özellikleri bulunmaktadır.

### 📸 Admin Maç Yönetimi

<img width="1919" height="1079" alt="Ekran görüntüsü 2026-12-13 043622" src="https://github.com/user-attachments/assets/eec685b6-36c8-4fe0-8343-6ac8117df0ca" />

---

## 🎯 Maç Olaylarının Yönetimi

Yönetim panelindeki Maç Detay Yönetimi ekranı üzerinden karşılaşmaya ait gol, kart ve oyuncu değişikliği kayıtları yönetilmektedir.

### ⚽ Gol Yönetimi

- Yeni gol kaydı oluşturma
- Golü atan oyuncuyu belirleme
- Gol dakikasını güncelleme
- Gol kayıtlarını silme

### 🟨 Kart Yönetimi

- Sarı veya kırmızı kart kaydı oluşturma
- Kart gören oyuncuyu belirleme
- Kart bilgilerini güncelleme
- Kart kayıtlarını silme

### 🔄 Oyuncu Değişikliği Yönetimi

- Yeni oyuncu değişikliği oluşturma
- Oyuna giren ve çıkan oyuncuları belirleme
- Değişiklik dakikasını güncelleme
- Oyuncu değişikliği kayıtlarını silme

Maç olayları oluşturulurken yalnızca ilgili karşılaşmada yer alan iki takım arasından seçim yapılabilmektedir.

Bu kontrol, kullanıcı arayüzünün yanı sıra API tarafında da uygulanmaktadır.

### 📸 Admin Maç Detay Yönetimi

<img width="1919" height="1079" alt="Ekran görüntüsü 2026-12-13 043722" src="https://github.com/user-attachments/assets/417571ed-bce1-456c-82f0-2ff63372abd9" />

---

## ➕ Yeni Karşılaşma Oluşturma

Yeni Maç Ekle ekranında karşılaşmaya ait temel bilgiler tanımlanmaktadır.

- Ev sahibi takım
- Deplasman takımı
- Karşılaşma haftası
- Maç tarihi ve saati
- Ev sahibi ve deplasman skorları
- Maç durumu
- Stadyum

Takım seçenekleri API üzerinden dinamik olarak alınmaktadır.

Henüz oynanmamış karşılaşmalar için skor alanları boş bırakılabilmektedir. Tamamlanmış karşılaşmalarda ise her iki skor alanının doldurulması zorunludur.

### 📸 Yeni Maç Oluşturma Ekranı

<img width="1919" height="1079" alt="Ekran görüntüsü 2026-12-13 043802" src="https://github.com/user-attachments/assets/5a385ee5-a27d-4255-a66c-fd457330bc23" />

---

## 🔌 REST API ve MVC Entegrasyonu

Projenin backend altyapısı ASP.NET Core Web API kullanılarak geliştirilmiştir.

MVC uygulaması, API ile HTTP protokolü üzerinden iletişim kurmaktadır.

Bu yapı içerisinde;

- GET ile veri listeleme ve detay görüntüleme
- POST ile yeni kayıt oluşturma
- PUT ile mevcut kayıtları güncelleme
- DELETE ile kayıt silme
- JSON serialization ve deserialization
- Asenkron HTTP istekleri
- HTTP durum kodlarının kontrol edilmesi
- API hata mesajlarının kullanıcı arayüzüne aktarılması

işlemleri gerçekleştirilmektedir.

MVC tarafında HTTP istemcilerinin yönetimi için IHttpClientFactory ve Named HttpClient yapısı kullanılmaktadır.

API ile kullanıcı arayüzünün birbirinden bağımsız geliştirilmesi, aynı API'nin farklı istemci uygulamaları tarafından da kullanılabilmesine olanak sağlamaktadır.

---

## 📡 API Endpointleri

### Takım İşlemleri

| HTTP | Endpoint | Açıklama |
|---|---|---|
| GET | /api/Teams | Tüm takımları listeler |
| GET | /api/Teams/{id} | Takım detayını getirir |
| POST | /api/Teams | Yeni takım oluşturur |
| PUT | /api/Teams/{id} | Takımı günceller |
| DELETE | /api/Teams/{id} | Takımı siler |

### Karşılaşma İşlemleri

| HTTP | Endpoint | Açıklama |
|---|---|---|
| GET | /api/Matches | Tüm maçları listeler |
| GET | /api/Matches/{id} | Maç detaylarını ve olaylarını getirir |
| GET | /api/Matches/week/{week} | Haftalık fikstürü getirir |
| POST | /api/Matches | Yeni maç oluşturur |
| PUT | /api/Matches/{id} | Maç bilgilerini günceller |
| DELETE | /api/Matches/{id} | Maçı siler |

### Maç Olayları

| Kaynak | Endpoint | Desteklenen İşlemler |
|---|---|---|
| Goller | /api/MatchGoals | GET, POST, PUT, DELETE |
| Kartlar | /api/MatchCards | GET, POST, PUT, DELETE |
| Oyuncu Değişiklikleri | /api/Substitutions | GET, POST, PUT, DELETE |

Tekil kayıt görüntüleme, güncelleme ve silme işlemlerinde ilgili kayıt ID'si kullanılmaktadır.

### Puan Durumu

| HTTP | Endpoint | Açıklama |
|---|---|---|
| GET | /api/Standings | Dinamik lig puan durumunu hesaplar |

Proje kapsamında toplam **27 API endpointi** bulunmaktadır.

### 📸 Swagger API Dokümantasyonu

<img width="1919" height="1079" alt="Ekran görüntüsü 2026-12-13 043952" src="https://github.com/user-attachments/assets/4058af9d-be52-487c-8799-de458b197136" />

---

## 🛡️ Veri Doğrulama ve Backend İş Kuralları

Uygulamada veri bütünlüğünü korumak amacıyla Data Annotations ve backend iş kuralları birlikte kullanılmaktadır.

### Takım Kuralları

- Zorunlu takım bilgilerinin boş bırakılması engellenir.
- Aynı isimle birden fazla takım oluşturulamaz.
- Karşılaşmalarda kullanılan takımlar doğrudan silinemez.

### Maç Kuralları

- Bir takım kendisiyle karşılaşamaz.
- Geçersiz takım ID'leri ile maç oluşturulamaz.
- Bir takım aynı hafta içerisinde birden fazla karşılaşmada yer alamaz.
- Karşılaşma haftası 1–38 aralığında olmalıdır.
- Negatif skor değerleri girilemez.
- Tamamlanan karşılaşmalarda her iki skor bilgisi zorunludur.
- Maç olayları bulunan karşılaşmaların takımları değiştirilemez.

### Maç Olayı Kuralları

- Geçersiz karşılaşmalara maç olayı eklenemez.
- Karşılaşmada yer almayan takımlara gol, kart veya oyuncu değişikliği kaydı oluşturulamaz.
- Maç olayı dakikaları 1–120 aralığında olmalıdır.
- Geçersiz kart türleri kabul edilmez.
- Oyuna giren ve oyundan çıkan oyuncu aynı olamaz.

Bu kurallar API tarafında kontrol edildiği için kullanıcı arayüzü kullanılmadan doğrudan gönderilen geçersiz HTTP istekleri de reddedilmektedir.

---

## 🧪 Swagger ve Fonksiyonel Testler

API endpointleri Swagger UI üzerinden manuel olarak test edilmiştir.

Ayrıca yönetim paneli üzerinden CRUD işlemleri, veri doğrulama kuralları ve maç sonuçlarının lig sıralamasına etkisi kontrol edilmiştir.

### Test Edilen Senaryolar

- Takım oluşturma, güncelleme ve silme
- Maç oluşturma, güncelleme ve silme
- Gol, kart ve oyuncu değişikliği işlemleri
- Dinamik puan durumu hesaplama
- Geçersiz veri girişlerinin engellenmesi
- API hata mesajlarının MVC arayüzüne aktarılması
- Karşılaşmada bulunmayan takıma maç olayı eklenmesinin engellenmesi

### HTTP Durum Kodları

| Kod | Açıklama |
|---|---|
| 200 OK | Başarılı işlem |
| 400 Bad Request | Geçersiz istek veya iş kuralı ihlali |
| 404 Not Found | İlgili kaydın bulunamaması |

### 📸 Backend Validation Testi

Juventus – Inter karşılaşmasına, maçta yer almayan Milan takımı adına gol kaydı eklenmeye çalışıldığında API, HTTP 400 Bad Request yanıtı döndürmektedir.

<img width="1919" height="1079" alt="Ekran görüntüsü 2026-12-13 044037" src="https://github.com/user-attachments/assets/56e9680b-a4fe-4d1a-bc90-5de8041b22ff" />

---

## 🏗️ Proje Mimarisi

Proje, aynı Solution içerisinde yer alan iki bağımsız ASP.NET Core uygulamasından oluşmaktadır.

### SerieA.API

- Controllers
- Context
- Entities
- DTOs
- Enums
- Mappings
- Migrations
- Program.cs

### SerieA.WebUI

- Controllers
- ViewModels
- Helpers
- Views
- wwwroot
- Program.cs

### Veri Akışı

**Kullanıcı → MVC Controller → HttpClient → REST API → Entity Framework Core → SQL Server**

API tarafından oluşturulan yanıtlar JSON formatında MVC uygulamasına iletilmekte ve ilgili ViewModel yapıları üzerinden kullanıcı arayüzünde görüntülenmektedir.

---

## 🗄️ Veritabanı ve Entity İlişkileri

Veritabanı, Entity Framework Core Code First yaklaşımı kullanılarak oluşturulmuştur.

Projenin temel Entity yapıları:

| Entity | Açıklama |
|---|---|
| Team | Takım bilgileri |
| Match | Karşılaşma bilgileri ve skorlar |
| MatchGoal | Gol kayıtları |
| MatchCard | Sarı ve kırmızı kart kayıtları |
| Substitution | Oyuncu değişiklikleri |

Entity ilişkileri Fluent API üzerinden yapılandırılmıştır.

- Bir takım birden fazla karşılaşmada yer alabilir.
- Her karşılaşmanın bir ev sahibi ve bir deplasman takımı bulunmaktadır.
- Bir karşılaşma birden fazla gol, kart ve oyuncu değişikliği içerebilir.
- Karşılaşma silindiğinde ilişkili maç olayları Cascade Delete ile silinir.
- İlişkili karşılaşması bulunan takımların silinmesi sınırlandırılır.

Lig puan durumu ayrı bir Entity olarak saklanmak yerine maç sonuçlarından dinamik olarak hesaplanmaktadır.

---

## 🔧 DTO ve AutoMapper Kullanımı

Entity nesnelerinin doğrudan API üzerinden paylaşılması yerine Data Transfer Object (DTO) yapıları kullanılmaktadır.

Her temel veri modeli için oluşturma, güncelleme ve sonuç DTO'ları tanımlanmıştır.

AutoMapper kullanılarak Entity ve DTO nesneleri arasındaki dönüşümler merkezi olarak yönetilmektedir.

Maç detaylarında ilişkili gol, kart ve oyuncu değişikliği kayıtları iç içe DTO yapıları üzerinden sunulmaktadır.

MVC uygulamasında ise API yanıtlarının karşılanması ve form verilerinin yönetilmesi için ayrı ViewModel sınıfları kullanılmaktadır.

---

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| .NET 10 | Uygulama geliştirme platformu |
| C# | Backend geliştirme ve iş kuralları |
| ASP.NET Core Web API | REST API geliştirme |
| ASP.NET Core MVC | Kullanıcı ve yönetim arayüzleri |
| SQL Server | İlişkisel veritabanı yönetimi |
| Entity Framework Core | ORM ve veritabanı işlemleri |
| Code First | Kod tabanlı veritabanı oluşturma |
| Fluent API | Entity ilişkilerinin yapılandırılması |
| AutoMapper | Entity ve DTO dönüşümleri |
| DTO | API veri aktarım modelleri |
| ViewModel | MVC veri ve form modelleri |
| LINQ | Veri sorgulama ve dinamik hesaplamalar |
| Dependency Injection | Bağımlılıkların yönetimi |
| IHttpClientFactory | API istemcilerinin yönetimi |
| Data Annotations | Model doğrulama |
| Async/Await | Asenkron işlemler |
| JSON | API veri alışverişi |
| Swagger / OpenAPI | API dokümantasyonu ve testleri |
| Razor | Dinamik kullanıcı arayüzleri |
| Bootstrap | Responsive arayüz tasarımı |
| HTML5 & CSS3 | Sayfa yapısı ve tasarım |
| JavaScript | Dinamik arama ve filtreleme |

---

## 📌 Proje Kapsamı

Bu proje, REST API geliştirme ve API tüketimi konularında deneyim kazanmak amacıyla eğitim ve portföy projesi olarak geliştirilmiştir.

Karşılaşma sonuçları ve maç olayları demonstrasyon amaçlı örnek verilerden oluşmaktadır. Uygulama canlı bir futbol veri sağlayıcısına bağlı değildir.

Yönetim paneli mevcut sürümde kimlik doğrulama ve rol bazlı yetkilendirme içermemektedir.

---

## 👨‍💻 Geliştirici

**Berkant Gülel**

Yazılım Mühendisi | .NET Developer

[![GitHub](https://img.shields.io/badge/GitHub-181717?style=for-the-badge&logo=github)](https://github.com/berkantgll)

---

### ⚽ Serie A Football Center

**Football League Management & REST API System**

*Dynamic Standings • Smart Match Management • API-Driven Architecture*

Developed by Berkant Gülel © 2026
