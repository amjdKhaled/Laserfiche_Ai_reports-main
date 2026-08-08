// ── AI Analyst Chat Panel ────────────────────────────────────────────────
(function () {
    'use strict';

    const messagesEl  = document.getElementById('aiMessages');
    const inputEl     = document.getElementById('aiChatInput');
    const btnSend     = document.getElementById('btnAIChat');
    const quickBtns   = document.querySelectorAll('.quick-prompt');
    const evidenceModal = document.getElementById('evidenceModal')
        ? new bootstrap.Modal(document.getElementById('evidenceModal'))
        : null;

    let conversationHistory = [];
    let isSending = false;

    // ── Send message ──────────────────────────────────────────────────────
    async function sendMessage(text) {
        const msg = (text || inputEl?.value || '').trim();
        if (!msg || isSending) return;

        isSending = true;
        if (inputEl) inputEl.value = '';

        appendMessage('user', msg);

        const typingId = appendTyping();

        conversationHistory.push({ role: 'user', content: msg });

        try {
            const r = await apiPost('/api/ai/chat', {
                message: msg,
                history: conversationHistory.slice(-10)
            });

            removeTyping(typingId);

            if (!r.ok) {
                const errMsg = r.data?.error || 'AI service is temporarily unavailable.';
                appendMessage('assistant', errMsg);
                return;
            }

            const content  = r.data?.content || '';
            const evidence = r.data?.evidence || [];

            appendMessage('assistant', content, evidence);
            conversationHistory.push({ role: 'assistant', content });

        } catch (e) {
            removeTyping(typingId);
            appendMessage('assistant', 'Network error: ' + e.message);
        } finally {
            isSending = false;
        }
    }

    // ── Message rendering ─────────────────────────────────────────────────
    function appendMessage(role, content, evidence = []) {
        if (!messagesEl) return;
        const isUser = role === 'user';

        const div = document.createElement('div');
        div.className = `ai-message ai-message-${role}`;

        const bubble = document.createElement('div');
        bubble.className = 'ai-msg-bubble';

        if (!isUser) {
            bubble.innerHTML = `<strong class="d-block small text-success mb-1"><i class="bi bi-robot me-1"></i>AI Analyst</strong>`;
        }

        // Render markdown-lite (bold, line breaks)
        const bodyEl = document.createElement('div');
        bodyEl.innerHTML = markdownLite(escHtml(content));
        bubble.appendChild(bodyEl);

        // Evidence badge
        if (evidence?.length > 0) {
            const badge = document.createElement('div');
            badge.className = 'ai-evidence-badge';
            badge.innerHTML = `<i class="bi bi-file-earmark-text"></i> ${evidence.length} source document${evidence.length > 1 ? 's' : ''}`;
            badge.addEventListener('click', () => evidenceModal?.show());
            bubble.appendChild(badge);
        }

        div.appendChild(bubble);
        messagesEl.appendChild(div);
        messagesEl.scrollTop = messagesEl.scrollHeight;
    }

    function appendTyping() {
        if (!messagesEl) return null;
        const id  = 'typing-' + Date.now();
        const div = document.createElement('div');
        div.className = 'ai-message ai-message-assistant';
        div.id = id;
        div.innerHTML = `<div class="ai-msg-bubble ai-typing"><span class="spinner-grow spinner-grow-sm me-1" role="status"></span>Thinking…</div>`;
        messagesEl.appendChild(div);
        messagesEl.scrollTop = messagesEl.scrollHeight;
        return id;
    }

    function removeTyping(id) {
        if (id) document.getElementById(id)?.remove();
    }

    // ── Utilities ─────────────────────────────────────────────────────────
    function escHtml(s) {
        return String(s ?? '').replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;').replace(/"/g,'&quot;');
    }

    function markdownLite(s) {
        return s
            .replace(/\*\*(.+?)\*\*/g, '<strong>$1</strong>')
            .replace(/\*(.+?)\*/g,     '<em>$1</em>')
            .replace(/\n/g,             '<br>');
    }

    // ── Wire up events ─────────────────────────────────────────────────────
    if (btnSend) {
        btnSend.addEventListener('click', () => sendMessage());
    }

    if (inputEl) {
        inputEl.addEventListener('keydown', e => {
            if (e.key === 'Enter' && !e.shiftKey) {
                e.preventDefault();
                sendMessage();
            }
        });
    }

    quickBtns.forEach(btn => {
        btn.addEventListener('click', () => sendMessage(btn.getAttribute('data-prompt')));
    });
})();
