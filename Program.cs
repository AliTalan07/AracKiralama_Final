using System.Globalization;
using AracKiralama.Data;
using AracKiralama.Guvenlik;
using AracKiralama.Hubs;
using AracKiralama.Mapping;
using AracKiralama.Models.Entities;
using AracKiralama.Repositories;
using AracKiralama.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// ---------- 1) Veritabanı (SQL Server - Code First) ----------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------- 2) FİNAL: ASP.NET Identity üyelik sistemi ----------
builder.Services
    .AddIdentity<Kullanici, Rol>(options =>
    {
        // Şifre kuralları
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;

        // Aynı e-posta ile ikinci hesap açılamaz
        options.User.RequireUniqueEmail = true;

        // 5 hatalı denemede hesap 5 dakika kilitlenir
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    })
    .AddEntityFrameworkStores<AppDbContext>()      // kullanıcı ve roller bizim veritabanımızda
    .AddDefaultTokenProviders()
    .AddErrorDescriber<TurkceIdentityHatalari>()   // hata mesajları Türkçe
    .AddClaimsPrincipalFactory<KullaniciClaimsFactory>(); // cookie'ye AdSoyad claim'i ekler

// Identity de cookie ile çalışır; cookie ayarları
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/Giris";
    options.LogoutPath = "/Hesap/Cikis";
    options.AccessDeniedPath = "/Hesap/ErisimEngellendi";
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
    options.SlidingExpiration = true;
    options.Cookie.Name = "AracKiralama.Auth";
    options.Cookie.HttpOnly = true;
});

// ---------- 3) Repository'ler (her tablonun kendi repository'si) ----------
builder.Services.AddScoped<IKategoriRepository, KategoriRepository>();
builder.Services.AddScoped<ISubeRepository, SubeRepository>();
builder.Services.AddScoped<IAracRepository, AracRepository>();
builder.Services.AddScoped<IKiralamaRepository, KiralamaRepository>();
builder.Services.AddScoped<IKullaniciRepository, KullaniciRepository>();
builder.Services.AddScoped<IRolRepository, RolRepository>();

// ---------- 4) FİNAL: AutoMapper ----------
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

// ---------- 5) FİNAL: SignalR (yönetim panelinde anlık bildirim) ----------
builder.Services.AddSignalR();
builder.Services.AddScoped<IBildirimServisi, BildirimServisi>();

var app = builder.Build();

// Türkçe tarih biçimi + sayılarda nokta ondalık (input type=number ile uyumlu olsun diye)
var kultur = (CultureInfo)CultureInfo.GetCultureInfo("tr-TR").Clone();
kultur.NumberFormat = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
var lokalizasyon = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(kultur),
    SupportedCultures = new[] { kultur },
    SupportedUICultures = new[] { kultur }
};
lokalizasyon.RequestCultureProviders.Clear();

// Migration varsa veritabanını güncelle; roller, hesaplar ve örnek verileri ekle
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.GetMigrations().Any())
    {
        db.Database.Migrate();
        await DbSeeder.SeedAsync(scope.ServiceProvider);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Hata");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRequestLocalization(lokalizasyon);

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// SignalR hub adresi
app.MapHub<BildirimHub>("/hubs/bildirim");

app.Run();
