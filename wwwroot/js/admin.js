// Yönetim paneli ortak AJAX yardımcıları

// Her AJAX POST isteğine anti-forgery token'ı otomatik ekle
$.ajaxSetup({
    headers: {
        RequestVerificationToken: $('#antiForgeryForm input[name="__RequestVerificationToken"]').val()
    }
});

// Sağ altta bildirim göster
function bildirim(mesaj, basarili = true) {
    const id = 'b' + Date.now();
    const renk = basarili ? 'text-bg-success' : 'text-bg-danger';
    const ikon = basarili ? 'bi-check-circle' : 'bi-exclamation-triangle';
    $('#bildirimAlani').append(`
        <div id="${id}" class="toast align-items-center ${renk} border-0" role="alert">
            <div class="d-flex">
                <div class="toast-body"><i class="bi ${ikon}"></i> ${mesaj}</div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        </div>`);
    const el = document.getElementById(id);
    new bootstrap.Toast(el, { delay: 3000 }).show();
    el.addEventListener('hidden.bs.toast', () => el.remove());
}

// Sunucu hatası olursa
$(document).ajaxError(function (e, xhr) {
    if (xhr.status === 401 || xhr.status === 403) {
        bildirim('Oturumunuz sona erdi, lütfen tekrar giriş yapın.', false);
    } else if (xhr.status >= 500 || xhr.status === 400) {
        bildirim('İşlem sırasında bir hata oluştu.', false);
    }
});

function tlFormat(sayi) {
    return Number(sayi).toLocaleString('tr-TR', { minimumFractionDigits: 2, maximumFractionDigits: 2 }) + ' ₺';
}
