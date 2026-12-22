# EduPortal

ASP.NET Core MVC (.NET 10) ile geliştirilmiş okul yönetim sistemi. Yöneticiler öğretmen, öğrenci ve sınıfları yönetir; öğretmenler ödev verip geri bildirim yazar; öğrenciler ödevlerini teslim edip puanlarını görür.

Projede Clean Architecture ve CQRS (MediatR) kullanılmıştır.

![Yönetici paneli](docs/images/admin-panel.png)

## Özellikler

**Yönetici**
- Öğretmen, öğrenci ve sınıf ekleme, düzenleme, silme
- Tüm ödevleri görüntüleme
- Toplam öğrenci, öğretmen, sınıf ve bekleyen ödev sayılarını gösteren panel

**Öğretmen**
- Konu, soru sayısı, son tarih ve öncelik belirleyerek seçilen öğrencilere ödev verme
- Ödev bazında öğrenci sonuçlarını görme ve geri bildirim yazma
- Öğrenciler hakkında not tutma
- Sorumlu olduğu sınıfları görüntüleme

**Öğrenci**
- Kayıt olma ve kendisine verilen ödevleri görme
- Doğru, yanlış ve boş sayısını girerek ödev teslim etme; puan otomatik hesaplanır
- Öğretmen geri bildirimini görme

## Ekran görüntüleri

| Öğretmen: ödev detayı | Öğrenci: ödevlerim |
|---|---|
| ![Ödev detayı](docs/images/odev-detay.png) | ![Öğrenci ödevleri](docs/images/ogrenci-odevler.png) |

| Öğretmen: yeni ödev |
|---|
| ![Yeni ödev](docs/images/odev-olustur.png) |

## Teknolojiler

| Alan | Kullanılan |
|---|---|
| Web | ASP.NET Core MVC, .NET 10, Razor |
| Veri | Entity Framework Core 10 (Code First), SQL Server |
| Kimlik doğrulama | ASP.NET Core Identity, rol bazlı yetkilendirme |
| CQRS | MediatR |
| Doğrulama | FluentValidation |
| Nesne eşleme | AutoMapper |
| Loglama | Serilog (konsol ve günlük dosya) |

## Mimari

```
EduPortal.Domain          Varlıklar ve enum'lar
EduPortal.Application     Command, Query, Handler, Validator, DTO ve eşlemeler
EduPortal.Infrastructure  DbContext, varlık ayarları, migration'lar, örnek veri
EduPortal.Web             Controller, View, ViewModel, middleware
```

Öne çıkan kararlar:

- **CQRS:** Her işlem ayrı bir command veya query'dir. Controller'lar iş mantığı için MediatR'a istek gönderir.
- **Merkezi doğrulama:** `ValidationBehavior`, FluentValidation kurallarını handler çalışmadan önce uygular.
- **Soyutlama:** Application katmanı veritabanına `IEduPortalDbContext` arayüzü üzerinden erişir.
- **Soft delete:** Öğretmen, öğrenci, sınıf ve ödev kayıtları silinmez, `IsDeleted` ile işaretlenir ve global query filter ile gizlenir.
- **Hata yönetimi:** Beklenmeyen hatalar `ExceptionHandlingMiddleware` içinde loglanır ve kullanıcı hata sayfasına yönlendirilir.

## Kurulum

Gerekenler: [.NET 10 SDK](https://dotnet.microsoft.com/download) ve SQL Server (Express veya LocalDB yeterli).

1. Depoyu indirin:

   ```bash
   git clone https://github.com/emnakdg/EduPortal.git
   cd EduPortal
   ```

2. `EduPortal.Web/appsettings.json` içindeki bağlantı adresini kendi sunucunuza göre değiştirin. LocalDB için:

   ```json
   "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=EduPortalDb;Integrated Security=true;TrustServerCertificate=true"
   ```

3. Veritabanını oluşturun:

   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef database update --project EduPortal.Infrastructure --startup-project EduPortal.Web
   ```

4. Uygulamayı çalıştırın:

   ```bash
   dotnet run --project EduPortal.Web
   ```

   Uygulama `http://localhost:5206` adresinde açılır. İlk çalıştırmada örnek veriler eklenir: 10 öğretmen, 12 sınıf, 150 öğrenci, 6 ders ve 72 ödev.

### Demo hesapları

Bu hesaplar yalnızca yerel deneme içindir.

| Rol | E-posta | Şifre |
|---|---|---|
| Yönetici | `admin@eduportal.com` | `Admin123!` |
| Öğretmen | `ahmet.yilmaz@eduportal.com` | `Teacher123!` |
| Öğrenci | `ece.erdem@ogrenci.eduportal.com` | `Student123!` |

## Geliştirilecekler

- Veli paneli (veri modeli ve rol hazır)
- Müfredat yönetimi ekranı
- Bildirimler, öğretmen başarı oranı ve öğrenci gün serisinin gerçek veriden hesaplanması
- Şifre sıfırlama, Google ve Microsoft ile giriş
- Birim testleri

## Geliştirici

**Emin Akdağ** · [GitHub](https://github.com/emnakdg) · [LinkedIn](https://www.linkedin.com/in/emin-akdag-688757202)
