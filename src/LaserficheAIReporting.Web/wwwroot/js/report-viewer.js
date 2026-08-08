// ── Report Viewer ────────────────────────────────────────────────────────
(function () {
    'use strict';

    const btnToggleAI  = document.getElementById('btnToggleAI');
    const aiPanelCol   = document.getElementById('aiPanelCol');
    const btnCloseAI   = document.getElementById('btnCloseAI');
    const mainTableCol = document.getElementById('mainTableCol');
    let panelOpen = false;

    function showPanel() {
        if (!aiPanelCol) return;
        aiPanelCol.style.display = '';
        panelOpen = true;
        if (btnToggleAI) btnToggleAI.classList.add('active');
    }

    function hidePanel() {
        if (!aiPanelCol) return;
        aiPanelCol.style.display = 'none';
        panelOpen = false;
        if (btnToggleAI) btnToggleAI.classList.remove('active');
    }

    if (btnToggleAI) {
        btnToggleAI.addEventListener('click', () => panelOpen ? hidePanel() : showPanel());
    }
    if (btnCloseAI) {
        btnCloseAI.addEventListener('click', hidePanel);
    }

    // Open by default if report has AI analysis
    if (document.querySelector('.card-header .bi-robot')) showPanel();
})();
