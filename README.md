# YolArkadaşı – Araç Kiralama Portalı (FİNAL)

İnternet Programcılığı I dersi proje ödevi.
Öğrenci No: **20251129042**. Numaranın son rakamı 2 olduğu için konu **Araç Kiralama Portalı**.

## Teknolojiler

- ASP.NET Core MVC (.NET 10)
- Entity Framework Core 10 – **Code-First**, SQL Server (LocalDB)
- **ASP.NET Core Identity** – üyelik, şifre hash'leme, roller, cookie ile oturum
- **Repository deseni** – generic temel sınıf + her tablonun kendi repository'si
- **AutoMapper** – ViewModel ↔ Entity dönüşümleri (`Mapping/MappingProfile.cs`)
- **SignalR** – yönetim panelinde anlık bildirimler
- Bootstrap 5, Bootstrap Icons, jQuery (AJAX), Chart.js

## Ara sınav iş paketleri

| İş paketi | Nerede |
|---|---|
| Veritabanı tasarımı | `Models/Entities` (Kategori, Sube, Arac, Kiralama, Kullanici, Rol) |
| Model ve ViewModel'ler | `Models/Entities`, `ViewModels/` |
| Veritabanı bağlantısı ve migration | `appsettings.json`, `Data/AppDbContext.cs`, `Migrations/` |
| Repository yapısı | `Repositories/` |
| Yönetici paneli tasarımı | `Areas/Admin/Views/Shared/_AdminLayout.cshtml`, `wwwroot/css/admin.css` |
| Cookie ile oturum ve yetkilendirme | `Program.cs` (ConfigureApplicationCookie), `Controllers/HesapController.cs`, `AdminBaseController` |
| Yönetici sayfaları | `Areas/Admin/Controllers` ve `Areas/Admin/Views` |
| AJAX | `Areas/Admin/Views/Kategori/Index.cshtml` (tamamen AJAX), Araç, Kiralama, Kullanıcı listeleri, `wwwroot/js/admin.js` |
| GitHub | Bu depo |

## Final iş paketleri

| İş paketi | Nerede |
|---|---|
| Kullanıcı arayüzünün tasarımı | `Views/Shared/_Layout.cshtml`, `wwwroot/css/site.css` |
| Kullanıcı sayfaları | `Controllers/HomeController.cs` (Ana sayfa, Araç detay, Kirala, Şubeler, İletişim), `Controllers/HesapController.cs` (Giriş, Kayıt, Profil, Şifre değiştir, Kiralamalarım, Kiralama iptal) |
| Yönetici panelinde SignalR | `Hubs/BildirimHub.cs`, `Services/BildirimServisi.cs`, `wwwroot/js/admin-signalr.js` (panel), `wwwroot/js/uye-bildirim.js` (üye), `Program.cs` (AddSignalR, MapHub) |
| ASP.NET Identity | `Models/Entities/Kullanici.cs` (IdentityUser), `Models/Entities/Rol.cs` (IdentityRole), `Data/AppDbContext.cs` (IdentityDbContext), `Program.cs` (AddIdentity), `Guvenlik/` |
| Rol (yetki) yönetimi | `Areas/Admin/Controllers/RolController.cs`, `KullaniciController.cs` (rol atama), `AdminBaseController.cs` ve `[Authorize(Roles = ...)]` |
| AutoMapper | `Mapping/MappingProfile.cs`, controller'larda `IMapper` |
| Repository'ler | `Repositories/IRepository.cs`, `Repository.cs` (generic temel), `KategoriRepository`, `SubeRepository`, `AracRepository`, `KiralamaRepository`, `KullaniciRepository`, `RolRepository` |

### Roller ve yetkiler

| Rol | Yetki |
|---|---|
| Admin | Her şey: kullanıcı, rol, kategori, şube, araç, kiralama yönetimi |
| Personel | Yönetim paneli: özet, araçlar, kiralamalar |
| Uye | Siteden araç kiralar, kendi kiralamalarını görür / iptal eder |

### SignalR ile anlık bildirimler

- Üye siteden kiralama talebi gönderir → paneldeki herkese bildirim, zil sayacı artar, özet sayfasındaki tabloya satır eklenir
- Üye bekleyen talebini iptal eder → panele bildirim
- Yeni üye kaydolur → panele bildirim
- Yönetici bir kiralamanın durumunu değiştirir → **sadece o üyeye** bildirim gider, "Kiralamalarım" sayfası anında güncellenir; diğer yöneticilerin ekranı da güncellenir
- Üst barda canlı bağlantı durumu ve çevrimiçi yönetici sayısı

## Çalıştırma

1. `AracKiralama_Final.sln` dosyasını Visual Studio ile aç.
2. **Araçlar → NuGet Paket Yöneticisi → Paket Yöneticisi Konsolu**'nda sırayla çalıştır:
   ```
   Add-Migration FinalKurulum
   Update-Database
   ```
3. **F5** ile çalıştır. Roller, hesaplar ve örnek veriler ilk açılışta otomatik eklenir.

### Demo hesaplar

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | admin@arackiralama.com | Admin123! |
| Personel | personel@arackiralama.com | Personel123! |
| Üye | uye@arackiralama.com | Uye123! |

Yönetim paneli adresi: `/Admin`
