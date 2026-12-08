<div align="center">

<img src="MYAcademy_IdentityEmail/wwwroot/images/intramessage.svg" alt="IntraMessage" width="72" />

# IntraMessage

**Şirket içi güvenli mesajlaşma sistemi**

ASP.NET Core Identity ile kimlik doğrulama, MailKit ile e-posta doğrulama/şifre sıfırlama ve yalnızca kayıtlı çalışanlar arasında dolaşan "kapalı devre" mesajlaşma.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)
![EF Core](https://img.shields.io/badge/EF%20Core-9.0-6DB33F)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?logo=bootstrap&logoColor=white)
![MailKit](https://img.shields.io/badge/MailKit-5.0-0078D4)

</div>

---

## 📌 Proje Hakkında

IntraMessage, **M&Y Yazılım Eğitim Akademisi 12. dönem bootcamp'i — Proje 02 (Identity Email Case)** kapsamında geliştirilmiş, e-posta arayüzüne benzeyen bir şirket içi mesajlaşma uygulamasıdır.

Uygulama dışarıdan mesaj almaz ve dışarıya mesaj göndermez. Mesajlar yalnızca IntraMessage'a kayıtlı **ve e-posta adresini doğrulamış** kullanıcılar arasında dolaşır. Dış bir adrese mesaj gönderilmeye çalışıldığında form doğrulaması bunu engeller.

## ✨ Özellikler

### 🔐 Kimlik Doğrulama (ASP.NET Core Identity)
- Kullanıcı kaydı ve giriş / çıkış
- **E-posta doğrulama:** Kayıt sonrası 6 haneli aktivasyon kodu, logolu HTML şablonla e-postaya gönderilir; kod 2 dakika geçerlidir ve süresi dolunca yeniden istenebilir
- **Şifremi unuttum:** Token tabanlı şifre sıfırlama bağlantısı e-postayla gönderilir (token ömrü 2 dakika)
- Güçlü şifre kuralları (büyük/küçük harf, rakam, özel karakter, min. 6 karakter)
- Hesap kilitleme: 5 hatalı denemede 120 saniye kilit
- Benzersiz e-posta zorunluluğu, doğrulanmamış hesapla giriş engeli
- Özel hata sayfaları: 401, 403, 404, 500

### ✉️ Mesajlaşma
- **Gelen Kutusu**, **Gönderilenler**, **Yıldızlı Mesajlar**, **Çöp Kutusu** klasörleri
- Yeni mesaj, **Yanıtla** ve **İlet**
- Okundu / okunmadı işaretleme
- Yıldızlama, çöp kutusuna taşıma, geri yükleme ve kalıcı silme
- **Toplu işlemler:** Seçili mesajlarda okundu/okunmadı, çöpe taşı, geri yükle, kalıcı sil
- Gönderen, konu veya içerikte arama
- Gönderen ve alıcı için **bağımsız durumlar:** Bir tarafın mesajı yıldızlaması, silmesi ya da çöpe atması diğer tarafı etkilemez
- Yalnızca kayıtlı ve doğrulanmış kullanıcılara gönderim (kapalı devre)

### 🏷️ Kişisel Etiketler
- Her kullanıcının kendine ait etiketleri vardır
- Hesap doğrulandığında varsayılan etiketler oluşturulur: *İş, Kişisel, Önemli, Eğitim, Finans, Diğer*
- Etiket ekleme, yeniden adlandırma ve silme
- Mesajlara etiket atama ve etikete göre filtreleme

### 📊 Dashboard
- Gelen, gönderilen, okunmamış, yıldızlı ve çöp kutusu sayıları
- Son 7 günün gelen/giden mesaj trafiği grafiği (Chart.js)

## 🖼️ Ekran Görüntüleri

### Kayıt
![Kayıt ekranı](docs/screenshots/01-kayit.png)

### E-posta Doğrulama
Kayıttan sonra kullanıcı, e-postasına gelen 6 haneli kodu bu ekranda girer. Kod 2 dakika geçerlidir; süre dolarsa yeni kod istenebilir.

![E-posta doğrulama](docs/screenshots/02-eposta-dogrulama.png)

### Aktivasyon Maili
MailKit ile gönderilen, logolu HTML şablonlu doğrulama e-postası.

<p align="center"><img src="docs/screenshots/03-aktivasyon-maili.png" alt="Aktivasyon maili" width="700" /></p>

### Giriş
![Giriş ekranı](docs/screenshots/04-giris.png)

### Şifremi Unuttum
![Şifremi unuttum](docs/screenshots/05-sifremi-unuttum.png)

### Yeni Mesaj
![Yeni mesaj](docs/screenshots/06-yeni-mesaj.png)

### Gönderilenler
![Gönderilenler](docs/screenshots/07-gonderilenler.png)

### Mesaj Detayı
![Mesaj detayı](docs/screenshots/08-mesaj-detay.png)

### Gelen Kutusu
![Gelen kutusu](docs/screenshots/09-gelen-kutusu.png)

### Çöp Kutusu
![Çöp kutusu](docs/screenshots/10-cop-kutusu.png)

## 🛠️ Kullanılan Teknolojiler

| Katman | Teknoloji |
|---|---|
| Backend | ASP.NET Core MVC (.NET 9) |
| Kimlik | ASP.NET Core Identity |
| ORM / Veritabanı | Entity Framework Core 9 (Code First), SQL Server LocalDB |
| E-posta | MailKit / MimeKit (SMTP, HTML şablon, gömülü logo) |
| Arayüz | Razor Views, ViewComponents, Bootstrap 5.3, Bootstrap Icons, Inter font |
| Grafik | Chart.js |

## 🗂️ Proje Yapısı

```
MYAcademy_IdentityEmail/
├── Context/            # EmailContext (IdentityDbContext<AppUser>)
├── Controllers/        # Register, Login, ConfirmMail, ResetMail, Message, Category, Dashboard, ErrorPages
├── Entities/           # AppUser, Message, Category
├── Migrations/         # EF Core migration'ları
├── Models/             # ViewModel'ler (Login, Register, ResetPassword, Dashboard)
├── Services/           # IEmailService / EmailService (MailKit)
├── ViewComponents/     # Mesaj layout'unun Navbar, Sidebar, Style, Scripts bileşenleri
├── Views/              # Razor görünümleri
└── wwwroot/
    ├── EMailTemplates/ # Activation.html, PasswordReset.html
    ├── css/            # site.css, auth.css
    └── images/         # Logo dosyaları
```

## 🧩 Veri Modeli

- **AppUser** (`IdentityUser`'dan türetilir): `Name`, `SurName`, `ImageURL`, `Description`, `ValidCode`, `ValidCodeExpireAt`
- **Message**: Gönderen/alıcı e-postası, konu, içerik, tarih, okundu bilgisi; gönderen ve alıcı için ayrı etiket, yıldız, çöp ve silinme alanları
- **Category**: Etiket adı ve sahibi (`OwnerId`); her kullanıcının etiketleri kendisine aittir

## 🚀 Kurulum

### Gereksinimler
- .NET 9 SDK
- SQL Server LocalDB (Visual Studio ile birlikte gelir)
- SMTP hesabı (örn. Gmail + [uygulama şifresi](https://myaccount.google.com/apppasswords))

### Adımlar

1. **Repoyu klonlayın**
   ```bash
   git clone https://github.com/sw0rdv/MYAcademy_IdentityEmail.git
   cd MYAcademy_IdentityEmail/MYAcademy_IdentityEmail
   ```

2. **Mail ayarlarını yapın.** `appsettings.json` içindeki `MailSettings` bölümünü kendi SMTP bilgilerinize göre düzenleyin:
   ```json
   "MailSettings": {
     "Host": "smtp.gmail.com",
     "Port": 587,
     "From": "ornek@gmail.com",
     "DisplayName": "IntraMessage"
   }
   ```
   SMTP şifresini repoya yazmayın; **User Secrets** ile ekleyin:
   ```bash
   dotnet user-secrets set "MailSettings:Password" "uygulama-sifreniz"
   ```

3. **Veritabanını oluşturun.** Bağlantı cümlesi `Context/EmailContext.cs` içindedir (varsayılan: `(localdb)\MSSQLLocalDB`, veritabanı: `IdentityEmailDbNight`).
   ```bash
   dotnet ef database update
   ```
   Visual Studio kullanıyorsanız Package Manager Console'da `Update-Database` komutunu çalıştırabilirsiniz.

4. **Uygulamayı çalıştırın**
   ```bash
   dotnet run
   ```

5. Kayıt olun, e-postanıza gelen doğrulama kodunu girin ve giriş yapın. Mesajlaşmayı denemek için en az iki doğrulanmış kullanıcı gerekir.

## 👤 Geliştirici

**Özgür Nuri Vural**

- GitHub: [@sw0rdv](https://github.com/sw0rdv)
- LinkedIn: [ozgurnurivural](https://www.linkedin.com/in/ozgurnurivural)

---

<sub>Bu proje M&Y Yazılım Eğitim Akademisi bootcamp'i kapsamında eğitim amaçlı geliştirilmiştir.</sub>
