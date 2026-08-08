// ── Sidebar toggle ───────────────────────────────────────────────────────
(function () {
    'use strict';

    const sidebar    = document.getElementById('sidebar');
    const overlay    = document.getElementById('sidebarOverlay');
    const btnOpen    = document.getElementById('sidebarOpen');
    const btnClose   = document.getElementById('sidebarClose');

    function openSidebar() {
        sidebar.classList.add('show');
        overlay.classList.add('show');
    }
    function closeSidebar() {
        sidebar.classList.remove('show');
        overlay.classList.remove('show');
    }

    if (btnOpen)  btnOpen.addEventListener('click',  openSidebar);
    if (btnClose) btnClose.addEventListener('click',  closeSidebar);
    if (overlay)  overlay.addEventListener('click',   closeSidebar);

    // ── Shared fetch helper ──────────────────────────────────────────────
    window.apiPost = async function (url, body) {
        const res = await fetch(url, {
            method:  'POST',
            headers: { 'Content-Type': 'application/json' },
            body:    JSON.stringify(body)
        });
        const data = await res.json().catch(() => ({}));
        return { ok: res.ok, status: res.status, data };
    };

    window.apiGet = async function (url) {
        const res  = await fetch(url);
        const data = await res.json().catch(() => ({}));
        return { ok: res.ok, status: res.status, data };
    };

    // ── Favorite button forms (AJAX) ─────────────────────────────────────
    document.querySelectorAll('.fav-btn')?.forEach(btn => {
        const form = btn.closest('form');
        if (!form) return;
        form.addEventListener('submit', async e => {
            e.preventDefault();
            const r = await apiPost(form.action, {});
            if (r.ok) {
                const icon = btn.querySelector('i');
                if (icon) {
                    icon.classList.toggle('bi-star-fill', r.data.isFavorite);
                    icon.classList.toggle('bi-star',      !r.data.isFavorite);
                }
            }
        });
    });
})();
