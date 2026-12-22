// FİNAL - SignalR (yönetim paneli tarafı)
// Sunucudaki BildirimHub'a bağlanır. Admin ve Personel "Yoneticiler" grubuna eklenir ve
// yeni kiralama talebi, iptal, yeni üye gibi olayları sayfa yenilemeden anlık olarak alır.
(function () {
    if (typeof signalR === 'undefined') return;

    let okunmamis = 0;
    let yeniBekleyen = 0;

    // ---------- yardımcılar ----------

    function zilGuncelle() {
        $('#zilSayac').text(okunmamis).toggleClass('d-none', okunmamis === 0);
    }

    function zileEkle(ikon, renk, baslik, detay, saat, link) {
        $('#bildirimBos').remove();
        const icerik = `
            <a href="${link || '#'}" class="d-flex gap-2 px-3 py-2 border-bottom text-decoration-none text-body bildirim-satir">
                <i class="bi ${ikon} ${renk} fs-5"></i>
                <div class="flex-grow-1">
                    <div class="small fw-semibold">${baslik}</div>
                    <div class="small text-muted">${detay}</div>
                </div>
                <small class="text-muted">${saat}</small>
            </a>`;
        $('#bildirimListe').prepend(icerik);
        okunmamis++;
        zilGuncelle();
    }

    function bekleyenArtir(miktar) {
        yeniBekleyen = Math.max(0, yeniBekleyen + miktar);
        $('#menuBekleyen').text('+' + yeniBekleyen).toggleClass('d-none', yeniBekleyen === 0);

        // Dashboard'daki "Onay bekleyen talep" kartı
        const $kart = $('#dashBekleyen');
        if ($kart.length) $kart.text(Math.max(0, parseInt($kart.text() || '0', 10) + miktar));
    }

    function canliDurum(metin, renk) {
        $('#canliIkon').attr('class', 'bi bi-circle-fill ' + renk);
        $('#canliYazi').text(metin);
    }

    // ---------- bağlantı ----------

    const baglanti = new signalR.HubConnectionBuilder()
        .withUrl('/hubs/bildirim')
        .withAutomaticReconnect()
        .build();

    // 1) Üye siteden kiralama talebi gönderdi
    baglanti.on('YeniKiralama', function (v) {
        bildirim(`Yeni kiralama talebi: <strong>${v.musteri}</strong> – ${v.arac}`, true);
        zileEkle('bi-calendar-plus', 'text-success', 'Yeni kiralama talebi',
            `${v.musteri} · ${v.arac}<br>${v.tarih} · ${v.tutar}`, v.saat, `/Admin/Kiralama/Duzenle/${v.id}`);
        bekleyenArtir(1);

        // Dashboard'daysa "Son Kiralamalar" tablosunun en üstüne ekle
        const $tablo = $('#sonKiralamalar');
        if ($tablo.length) {
            $tablo.prepend(`
                <tr class="table-warning">
                    <td class="text-muted">${v.id}</td>
                    <td>${v.musteri}</td>
                    <td>${v.arac}</td>
                    <td class="small">${v.tarih}</td>
                    <td class="fw-semibold">${v.tutar}</td>
                    <td><span id="dash-durum-${v.id}" class="badge bg-warning text-dark">Beklemede</span> <span class="badge bg-danger">YENİ</span></td>
                </tr>`);
        }

        // Kiralamalar sayfasındaysa üstte uyarı göster
        $('#canliUyari').removeClass('d-none');
    });

    // 2) Üye bekleyen talebini iptal etti
    baglanti.on('KiralamaIptal', function (v) {
        bildirim(`<strong>${v.musteri}</strong> #${v.id} numaralı talebini iptal etti.`, false);
        zileEkle('bi-x-circle', 'text-danger', 'Kiralama iptal edildi', `${v.musteri} · ${v.arac}`, v.saat, `/Admin/Kiralama/Duzenle/${v.id}`);
        bekleyenArtir(-1);
        kiralamaSatiriniGuncelle(v.id, 5, 'İptal Edildi', 'bg-secondary');
    });

    // 3) Yeni üye kaydoldu
    baglanti.on('YeniUye', function (v) {
        bildirim(`Yeni üye: <strong>${v.adSoyad}</strong>`, true);
        zileEkle('bi-person-plus', 'text-primary', 'Yeni üye kaydı', `${v.adSoyad} · ${v.email}`, v.saat, '/Admin/Kullanici');

        const $uye = $('#dashUye');
        if ($uye.length) $uye.text(parseInt($uye.text() || '0', 10) + 1);
    });

    // 4) Başka bir yönetici bir kiralamanın durumunu değiştirdi → açık ekranlar güncellensin
    baglanti.on('KiralamaGuncellendi', function (v) {
        kiralamaSatiriniGuncelle(v.id, v.durumDeger, v.durum, v.rozet);
    });

    // 5) Panelde çevrimiçi yönetici sayısı
    baglanti.on('CevrimiciYonetici', function (sayi) {
        canliDurum(`Canlı · ${sayi} yönetici çevrimiçi`, 'text-success');
    });

    function kiralamaSatiriniGuncelle(id, deger, metin, rozet) {
        // Kiralamalar sayfasındaki açılır liste
        const $secim = $(`.durum-secim[data-id="${id}"]`);
        if ($secim.length) {
            $secim.val(deger).data('eski', deger);
            $secim.closest('tr').addClass('table-info');
            setTimeout(() => $secim.closest('tr').removeClass('table-info'), 2500);
        }
        // Dashboard'daki rozet
        $('#dash-durum-' + id).attr('class', 'badge ' + rozet).text(metin);
    }

    baglanti.onreconnecting(() => canliDurum('Yeniden bağlanıyor…', 'text-warning'));
    baglanti.onreconnected(() => canliDurum('Canlı', 'text-success'));
    baglanti.onclose(() => canliDurum('Bağlantı yok', 'text-danger'));

    baglanti.start()
        .then(() => canliDurum('Canlı', 'text-success'))
        .catch(err => { console.error('SignalR bağlantı hatası:', err); canliDurum('Bağlantı yok', 'text-danger'); });

    // Zil açılınca okunmamış sayacını sıfırla
    $('#zilButon').on('click', function () { okunmamis = 0; zilGuncelle(); });
    $('#bildirimTemizle').on('click', function (e) {
        e.stopPropagation();
        $('#bildirimListe').html('<div class="text-muted small text-center py-4" id="bildirimBos">Henüz bildirim yok.</div>');
        okunmamis = 0;
        zilGuncelle();
    });
})();
