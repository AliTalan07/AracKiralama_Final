// FİNAL - SignalR (üye tarafı)
// Yönetici kiralamanın durumunu değiştirdiğinde, kiralamanın sahibi olan üyeye anlık bildirim gelir.
(function () {
    if (typeof signalR === 'undefined') return;

    function bildirimGoster(baslik, mesaj) {
        const id = 'b' + Date.now();
        $('#bildirimAlani').append(`
            <div id="${id}" class="toast" role="alert">
                <div class="toast-header">
                    <i class="bi bi-bell-fill text-accent me-2"></i>
                    <strong class="me-auto">${baslik}</strong>
                    <small>şimdi</small>
                    <button type="button" class="btn-close" data-bs-dismiss="toast"></button>
                </div>
                <div class="toast-body">${mesaj}</div>
            </div>`);
        const el = document.getElementById(id);
        new bootstrap.Toast(el, { delay: 6000 }).show();
        el.addEventListener('hidden.bs.toast', () => el.remove());
    }

    const baglanti = new signalR.HubConnectionBuilder()
        .withUrl('/hubs/bildirim')
        .withAutomaticReconnect()
        .build();

    // Sunucu: Clients.User(kullaniciId).SendAsync("KiralamaDurumu", veri)
    baglanti.on('KiralamaDurumu', function (v) {
        bildirimGoster('Kiralama durumu güncellendi', `<strong>${v.arac}</strong> kiralamanız: <span class="badge ${v.rozet}">${v.durum}</span>`);

        // "Kiralamalarım" sayfasındaysa tablodaki rozeti de anında güncelle
        const $rozet = $('#durum-' + v.id);
        if ($rozet.length) {
            $rozet.attr('class', 'badge ' + v.rozet).text(v.durum);
            $('#iptal-' + v.id).remove(); // artık beklemede değilse iptal butonu kalksın
        }
    });

    baglanti.start().catch(err => console.error('SignalR bağlantı hatası:', err));
})();
