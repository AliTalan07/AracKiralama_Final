using System.Security.Claims;
using AracKiralama.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace AracKiralama.Guvenlik;

/// <summary>
/// Identity giriş yapınca cookie'ye Id, e-posta ve rolleri zaten yazar.
/// Bu sınıf ekranda göstermek için "AdSoyad" bilgisini de cookie'ye (claim olarak) ekler.
/// </summary>
public class KullaniciClaimsFactory : UserClaimsPrincipalFactory<Kullanici, Rol>
{
    public const string AdSoyadClaim = "AdSoyad";

    public KullaniciClaimsFactory(UserManager<Kullanici> userManager, RoleManager<Rol> roleManager,
        IOptions<IdentityOptions> options) : base(userManager, roleManager, options) { }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(Kullanici user)
    {
        var kimlik = await base.GenerateClaimsAsync(user);
        kimlik.AddClaim(new Claim(AdSoyadClaim, user.AdSoyad));
        return kimlik;
    }
}
