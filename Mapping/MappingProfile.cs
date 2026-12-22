using AracKiralama.Models.Entities;
using AracKiralama.ViewModels;
using AutoMapper;

namespace AracKiralama.Mapping;

/// <summary>
/// FİNAL: AutoMapper eşlemeleri.
/// Entity  → ViewModel : düzenleme formunu doldurmak için (GET)
/// ViewModel → Entity  : formdan gelen veriyi veritabanı nesnesine aktarmak için (POST)
/// Program.cs'te AddAutoMapper ile kaydedilir, controller'lara IMapper olarak gelir.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ---------------- Kategori ----------------
        CreateMap<Kategori, KategoriViewModel>();
        CreateMap<KategoriViewModel, Kategori>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Ad, o => o.MapFrom(s => s.Ad.Trim()))
            .ForMember(d => d.Araclar, o => o.Ignore())
            .ForMember(d => d.OlusturmaTarihi, o => o.Ignore());

        // ---------------- Şube ----------------
        CreateMap<Sube, SubeViewModel>();
        CreateMap<SubeViewModel, Sube>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Ad, o => o.MapFrom(s => s.Ad.Trim()))
            .ForMember(d => d.Sehir, o => o.MapFrom(s => s.Sehir.Trim()))
            .ForMember(d => d.Araclar, o => o.Ignore())
            .ForMember(d => d.OlusturmaTarihi, o => o.Ignore());

        // ---------------- Araç ----------------
        CreateMap<Arac, AracFormViewModel>()
            .ForMember(d => d.ModelAdi, o => o.MapFrom(s => s.Model))
            .ForMember(d => d.MevcutResimYolu, o => o.MapFrom(s => s.ResimYolu))
            .ForMember(d => d.Resim, o => o.Ignore())
            .ForMember(d => d.Kategoriler, o => o.Ignore())
            .ForMember(d => d.Subeler, o => o.Ignore());

        CreateMap<AracFormViewModel, Arac>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Plaka, o => o.MapFrom(s => s.Plaka.Trim().ToUpper()))
            .ForMember(d => d.Marka, o => o.MapFrom(s => s.Marka.Trim()))
            .ForMember(d => d.Model, o => o.MapFrom(s => s.ModelAdi.Trim()))
            .ForMember(d => d.ResimYolu, o => o.Ignore())      // resim controller'da kaydediliyor
            .ForMember(d => d.Kategori, o => o.Ignore())
            .ForMember(d => d.Sube, o => o.Ignore())
            .ForMember(d => d.Kiralamalar, o => o.Ignore())
            .ForMember(d => d.OlusturmaTarihi, o => o.Ignore());

        // ---------------- Kiralama ----------------
        CreateMap<Kiralama, KiralamaFormViewModel>()
            .ForMember(d => d.Araclar, o => o.Ignore())
            .ForMember(d => d.Kullanicilar, o => o.Ignore());

        CreateMap<KiralamaFormViewModel, Kiralama>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.BaslangicTarihi, o => o.MapFrom(s => s.BaslangicTarihi.Date))
            .ForMember(d => d.BitisTarihi, o => o.MapFrom(s => s.BitisTarihi.Date))
            .ForMember(d => d.ToplamTutar, o => o.Ignore())   // tutarı sunucu hesaplıyor
            .ForMember(d => d.Arac, o => o.Ignore())
            .ForMember(d => d.Kullanici, o => o.Ignore())
            .ForMember(d => d.OlusturmaTarihi, o => o.Ignore());

        // ---------------- Kullanıcı (Identity) ----------------
        CreateMap<Kullanici, KullaniciFormViewModel>()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email ?? string.Empty))
            .ForMember(d => d.Telefon, o => o.MapFrom(s => s.PhoneNumber))
            .ForMember(d => d.Sifre, o => o.Ignore())
            .ForMember(d => d.SeciliRoller, o => o.Ignore())
            .ForMember(d => d.TumRoller, o => o.Ignore());

        CreateMap<KullaniciFormViewModel, Kullanici>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.AdSoyad, o => o.MapFrom(s => s.AdSoyad.Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim().ToLower()))
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.Email.Trim().ToLower()))
            .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.Telefon))
            .ForMember(d => d.AktifMi, o => o.MapFrom(s => s.AktifMi));

        CreateMap<Kullanici, KullaniciListeViewModel>()
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email ?? string.Empty))
            .ForMember(d => d.Telefon, o => o.MapFrom(s => s.PhoneNumber))
            .ForMember(d => d.KiralamaSayisi, o => o.MapFrom(s => s.Kiralamalar.Count))
            .ForMember(d => d.Roller, o => o.Ignore());        // roller UserManager'dan geliyor

        // Üye kayıt formu → Kullanıcı
        CreateMap<KayitViewModel, Kullanici>(MemberList.None)
            .ForMember(d => d.AdSoyad, o => o.MapFrom(s => s.AdSoyad.Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim().ToLower()))
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.Email.Trim().ToLower()))
            .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.Telefon));

        // Profil sayfası
        CreateMap<Kullanici, ProfilViewModel>()
            .ForMember(d => d.Telefon, o => o.MapFrom(s => s.PhoneNumber))
            .ForMember(d => d.KiralamaSayisi, o => o.Ignore());

        // Profilde sadece ad soyad ve telefon değişebilir; e-posta ve kayıt tarihi korunur
        CreateMap<ProfilViewModel, Kullanici>(MemberList.None)
            .ForMember(d => d.AdSoyad, o => o.MapFrom(s => s.AdSoyad.Trim()))
            .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.Telefon))
            .ForMember(d => d.Email, o => o.Ignore())
            .ForMember(d => d.OlusturmaTarihi, o => o.Ignore());

        // ---------------- Rol (Identity) ----------------
        CreateMap<Rol, RolViewModel>();
        CreateMap<Rol, RolListeViewModel>()
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name ?? string.Empty))
            .ForMember(d => d.KullaniciSayisi, o => o.Ignore())
            .ForMember(d => d.SistemRoluMu, o => o.MapFrom(s => Roller.SistemRolleri.Contains(s.Name ?? "")));

        CreateMap<RolViewModel, Rol>(MemberList.None)
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name.Trim()))
            .ForMember(d => d.Aciklama, o => o.MapFrom(s => s.Aciklama));
    }
}
