using AracKiralama.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AracKiralama.Data;

/// <summary>
/// Veritabanı boşsa örnek verileri ekler.
/// FİNAL: Roller RoleManager, kullanıcılar UserManager ile (Identity üzerinden) oluşturuluyor.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var userManager = services.GetRequiredService<UserManager<Kullanici>>();
        var roleManager = services.GetRequiredService<RoleManager<Rol>>();

        // ---------- 1) Roller ----------
        var roller = new (string Ad, string Aciklama)[]
        {
            (Roller.Admin, "Tüm yönetim yetkileri"),
            (Roller.Personel, "Araç ve kiralama işlemlerini yönetir"),
            (Roller.Uye, "Siteden araç kiralayan müşteri")
        };
        foreach (var (ad, aciklama) in roller)
        {
            if (!await roleManager.RoleExistsAsync(ad))
                await roleManager.CreateAsync(new Rol(ad, aciklama));
        }

        // ---------- 2) Kullanıcılar ----------
        await KullaniciOlusturAsync(userManager, "Sistem Yöneticisi", "admin@arackiralama.com", "Admin123!", "0555 000 00 00", Roller.Admin);
        await KullaniciOlusturAsync(userManager, "Şube Personeli", "personel@arackiralama.com", "Personel123!", "0555 333 33 33", Roller.Personel);
        await KullaniciOlusturAsync(userManager, "Deneme Üye", "uye@arackiralama.com", "Uye123!", "0555 111 11 11", Roller.Uye);

        // ---------- 3) Kategoriler ----------
        if (!await db.Kategoriler.AnyAsync())
        {
            db.Kategoriler.AddRange(
                new Kategori { Ad = "Ekonomik", Aciklama = "Uygun fiyatlı, az yakan şehir içi araçlar" },
                new Kategori { Ad = "Sedan", Aciklama = "Geniş bagajlı, konforlu aile araçları" },
                new Kategori { Ad = "SUV", Aciklama = "Yüksek sürüş pozisyonlu arazi tipi araçlar" },
                new Kategori { Ad = "Lüks", Aciklama = "Premium marka ve donanımlı araçlar" },
                new Kategori { Ad = "Ticari", Aciklama = "Yük ve kalabalık grup taşımaya uygun araçlar" });
            await db.SaveChangesAsync();
        }

        // ---------- 4) Şubeler ----------
        if (!await db.Subeler.AnyAsync())
        {
            db.Subeler.AddRange(
                new Sube { Ad = "İstanbul Havalimanı", Sehir = "İstanbul", Adres = "İstanbul Havalimanı Dış Hatlar Geliş Katı", Telefon = "0212 000 00 01" },
                new Sube { Ad = "Ankara Esenboğa", Sehir = "Ankara", Adres = "Esenboğa Havalimanı İç Hatlar", Telefon = "0312 000 00 02" },
                new Sube { Ad = "İzmir Alsancak", Sehir = "İzmir", Adres = "Kıbrıs Şehitleri Cad. No:10 Alsancak", Telefon = "0232 000 00 03" });
            await db.SaveChangesAsync();
        }

        // ---------- 5) Araçlar ----------
        if (!await db.Araclar.AnyAsync())
        {
            var k = await db.Kategoriler.ToDictionaryAsync(x => x.Ad, x => x.Id);
            var s = await db.Subeler.OrderBy(x => x.Id).Select(x => x.Id).ToListAsync();

            db.Araclar.AddRange(
                new Arac { Plaka = "34 ABC 101", Marka = "Renault", Model = "Clio", Yil = 2023, YakitTipi = YakitTipi.Benzin, VitesTipi = VitesTipi.Manuel, KoltukSayisi = 5, GunlukFiyat = 1200, KategoriId = k["Ekonomik"], SubeId = s[0], Aciklama = "Şehir içi kullanım için ideal, düşük yakıt tüketimi." },
                new Arac { Plaka = "34 ABC 102", Marka = "Fiat", Model = "Egea", Yil = 2024, YakitTipi = YakitTipi.Dizel, VitesTipi = VitesTipi.Manuel, KoltukSayisi = 5, GunlukFiyat = 1350, KategoriId = k["Ekonomik"], SubeId = s[0] },
                new Arac { Plaka = "06 DEF 201", Marka = "Toyota", Model = "Corolla", Yil = 2024, YakitTipi = YakitTipi.Hibrit, VitesTipi = VitesTipi.Otomatik, KoltukSayisi = 5, GunlukFiyat = 1900, KategoriId = k["Sedan"], SubeId = s[1], Aciklama = "Hibrit motor, otomatik vites, geniş bagaj." },
                new Arac { Plaka = "06 DEF 202", Marka = "Honda", Model = "Civic", Yil = 2023, YakitTipi = YakitTipi.Benzin, VitesTipi = VitesTipi.Otomatik, KoltukSayisi = 5, GunlukFiyat = 2100, KategoriId = k["Sedan"], SubeId = s[1] },
                new Arac { Plaka = "35 GHI 301", Marka = "Hyundai", Model = "Tucson", Yil = 2024, YakitTipi = YakitTipi.Dizel, VitesTipi = VitesTipi.Otomatik, KoltukSayisi = 5, GunlukFiyat = 2800, KategoriId = k["SUV"], SubeId = s[2] },
                new Arac { Plaka = "35 GHI 302", Marka = "Peugeot", Model = "3008", Yil = 2023, YakitTipi = YakitTipi.Benzin, VitesTipi = VitesTipi.Otomatik, KoltukSayisi = 5, GunlukFiyat = 2600, KategoriId = k["SUV"], SubeId = s[2] },
                new Arac { Plaka = "34 LUX 001", Marka = "BMW", Model = "520i", Yil = 2024, YakitTipi = YakitTipi.Benzin, VitesTipi = VitesTipi.Otomatik, KoltukSayisi = 5, GunlukFiyat = 5500, KategoriId = k["Lüks"], SubeId = s[0], Aciklama = "Premium donanım, deri koltuk, sürüş asistanları." },
                new Arac { Plaka = "34 TCR 501", Marka = "Ford", Model = "Transit Custom", Yil = 2022, YakitTipi = YakitTipi.Dizel, VitesTipi = VitesTipi.Manuel, KoltukSayisi = 9, GunlukFiyat = 3000, KategoriId = k["Ticari"], SubeId = s[0] });
            await db.SaveChangesAsync();
        }

        // ---------- 5b) Örnek araçların resimleri (wwwroot/images/araclar) ----------
        var resimler = new Dictionary<string, string>
        {
            ["Clio"] = "/images/araclar/clio.png",
            ["Egea"] = "/images/araclar/egea.png",
            ["Civic"] = "/images/araclar/civic.png",
            ["3008"] = "/images/araclar/3008.png",
            ["520i"] = "/images/araclar/520i.png",
            ["Corolla"] = "/images/araclar/corolla.png",
            ["Tucson"] = "/images/araclar/tucson.png",
            ["Transit Custom"] = "/images/araclar/transit.png"
        };
        var resimsizAraclar = await db.Araclar.Where(x => x.ResimYolu == null).ToListAsync();
        foreach (var arac in resimsizAraclar)
        {
            if (resimler.TryGetValue(arac.Model, out var yol))
                arac.ResimYolu = yol;
        }
        await db.SaveChangesAsync();

        // ---------- 6) Örnek kiralamalar ----------
        if (!await db.Kiralamalar.AnyAsync())
        {
            var uye = await userManager.FindByEmailAsync("uye@arackiralama.com");
            var araclar = await db.Araclar.OrderBy(x => x.Id).Take(3).ToListAsync();
            if (uye == null || araclar.Count < 3) return;

            var bugun = DateTime.Today;

            Kiralama Yeni(Arac a, int basGun, int gun, KiralamaDurumu d) => new()
            {
                AracId = a.Id,
                KullaniciId = uye.Id,
                BaslangicTarihi = bugun.AddDays(basGun),
                BitisTarihi = bugun.AddDays(basGun + gun),
                ToplamTutar = a.GunlukFiyat * gun,
                Durum = d
            };

            db.Kiralamalar.AddRange(
                Yeni(araclar[0], -10, 3, KiralamaDurumu.Tamamlandi),
                Yeni(araclar[1], -1, 4, KiralamaDurumu.Teslimde),
                Yeni(araclar[2], 3, 2, KiralamaDurumu.Beklemede));

            araclar[1].MusaitMi = false; // şu an kirada
            await db.SaveChangesAsync();
        }
    }

    private static async Task KullaniciOlusturAsync(UserManager<Kullanici> userManager,
        string adSoyad, string email, string sifre, string telefon, string rol)
    {
        if (await userManager.FindByEmailAsync(email) != null) return;

        var kullanici = new Kullanici
        {
            AdSoyad = adSoyad,
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            PhoneNumber = telefon
        };

        var sonuc = await userManager.CreateAsync(kullanici, sifre);
        if (sonuc.Succeeded)
            await userManager.AddToRoleAsync(kullanici, rol);
    }
}
