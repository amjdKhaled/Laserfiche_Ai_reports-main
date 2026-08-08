// ── Report Builder ───────────────────────────────────────────────────────
(function () {
    'use strict';

    // ── State ────────────────────────────────────────────────────────────
    let availableFields   = [];
    let selectedFields    = new Set();
    let filters           = [];
    let filterIdCounter   = 0;

    // ── Element refs ─────────────────────────────────────────────────────
    const templateSelect   = document.getElementById('templateId');
    const fieldListEl      = document.getElementById('fieldList');
    const filterListEl     = document.getElementById('filterList');
    const groupByEl        = document.getElementById('groupBy');
    const sortByEl         = document.getElementById('sortBy');
    const sortDirRow       = document.getElementById('sortDirRow');
    const sortDirEl        = document.getElementById('sortDir');
    const maxRecordsEl     = document.getElementById('maxRecords');
    const btnAddFilter     = document.getElementById('btnAddFilter');
    const btnSelectAll     = document.getElementById('btnSelectAllFields');
    const btnGenerate      = document.getElementById('btnGenerate');
    const btnSave          = document.getElementById('btnSave');
    const generateError    = document.getElementById('generateError');
    const generateLoading  = document.getElementById('generateLoading');
    const buildSummaryEl   = document.getElementById('buildSummary');
    const reportNameEl     = document.getElementById('reportName');
    const reportDescEl     = document.getElementById('reportDescription');

    // ── AI Builder ───────────────────────────────────────────────────────
    const btnAIBuild = document.getElementById('btnAIBuild');
    const aiPrompt   = document.getElementById('aiPrompt');
    const aiResult   = document.getElementById('aiResult');
    const aiError    = document.getElementById('aiError');
    const aiErrorTxt = document.getElementById('aiErrorText');
    const aiSumTxt   = document.getElementById('aiSummaryText');

    if (btnAIBuild) {
        btnAIBuild.addEventListener('click', buildFromAI);
    }

    async function buildFromAI() {
        const prompt = aiPrompt?.value?.trim();
        if (!prompt) { aiPrompt.focus(); return; }

        btnAIBuild.disabled = true;
        btnAIBuild.innerHTML = '<span class="spinner-border spinner-border-sm me-1"></span>Thinking…';
        aiResult.classList.add('d-none');
        aiError.classList.add('d-none');

        try {
            const r = await apiPost('/ReportBuilder/GenerateFromAI', { prompt });
            if (!r.ok) {
                showAIError(r.data?.error || 'AI build failed.');
                return;
            }
            // Populate form from returned definition
            const def = r.data.definition;
            applyDefinitionToForm(def);
            if (aiSumTxt) aiSumTxt.textContent = r.data.summary || '';
            aiResult.classList.remove('d-none');
            updateSummary();
        } catch (e) {
            showAIError('Unexpected error: ' + e.message);
        } finally {
            btnAIBuild.disabled = false;
            btnAIBuild.innerHTML = '<i class="bi bi-magic me-1"></i> Build with AI';
        }
    }

    function showAIError(msg) {
        aiErrorTxt.textContent = msg;
        aiError.classList.remove('d-none');
    }

    // ── Template load ────────────────────────────────────────────────────
    if (templateSelect) {
        templateSelect.addEventListener('change', () => loadTemplate(templateSelect.value));
    }

    async function loadTemplate(templateId) {
        if (!templateId) {
            fieldListEl.innerHTML = '<p class="text-muted fst-italic mb-0">Select a template to see fields.</p>';
            availableFields = [];
            selectedFields.clear();
            filters = [];
            renderFilterList();
            updateGroupSortDropdowns();
            btnAddFilter.disabled = true;
            btnSelectAll.disabled = true;
            updateSummary();
            return;
        }

        fieldListEl.innerHTML = '<span class="spinner-border spinner-border-sm text-primary me-2"></span>Loading…';

        const r = await apiGet(`/api/templates/${encodeURIComponent(templateId)}/fields`);
        if (!r.ok) { fieldListEl.innerHTML = '<p class="text-danger">Failed to load fields.</p>'; return; }

        availableFields = r.data;
        selectedFields  = new Set(availableFields.map(f => f.name));
        renderFieldList();
        updateGroupSortDropdowns();
        btnAddFilter.disabled = false;
        btnSelectAll.disabled = false;
        updateSummary();
    }

    function renderFieldList() {
        if (!availableFields.length) {
            fieldListEl.innerHTML = '<p class="text-muted fst-italic mb-0">No fields available.</p>';
            return;
        }
        const chips = availableFields.map(f => {
            const checked = selectedFields.has(f.name);
            return `
            <label class="field-chip ${checked ? 'selected' : ''}">
              <input type="checkbox" ${checked ? 'checked' : ''} data-field="${esc(f.name)}"
                     onchange="window._fieldToggle(this)">
              ${esc(f.name)}
              <span class="badge bg-secondary ms-1 fw-normal" style="font-size:.68rem">${esc(f.dataType)}</span>
            </label>`;
        }).join('');
        fieldListEl.innerHTML = `<div class="field-list">${chips}</div>`;
    }

    window._fieldToggle = function(cb) {
        const name = cb.getAttribute('data-field');
        if (cb.checked) selectedFields.add(name);
        else            selectedFields.delete(name);
        cb.closest('.field-chip').classList.toggle('selected', cb.checked);
        updateSummary();
    };

    if (btnSelectAll) {
        btnSelectAll.addEventListener('click', () => {
            availableFields.forEach(f => selectedFields.add(f.name));
            renderFieldList();
            updateSummary();
        });
    }

    // ── Filters ──────────────────────────────────────────────────────────
    if (btnAddFilter) {
        btnAddFilter.addEventListener('click', addFilter);
    }

    function addFilter() {
        if (!availableFields.length) return;
        const id = ++filterIdCounter;
        filters.push({ id, fieldName: '', operator: '', value: '' });
        renderFilterList();
    }

    function renderFilterList() {
        if (!filters.length) {
            filterListEl.innerHTML = '<p class="text-muted fst-italic mb-0">No filters — all records will be returned.</p>';
            return;
        }

        filterListEl.innerHTML = filters.map(f => buildFilterRow(f)).join('');

        // Wire up events
        filters.forEach(f => {
            const row = document.getElementById(`filter-row-${f.id}`);
            if (!row) return;

            const fieldSel = row.querySelector('.filter-field');
            const opSel    = row.querySelector('.filter-op');
            const valEl    = row.querySelector('.filter-val');
            const btnDel   = row.querySelector('.filter-del');

            if (fieldSel) fieldSel.addEventListener('change', async () => {
                f.fieldName = fieldSel.value;
                const field = availableFields.find(x => x.name === f.fieldName);
                if (field) {
                    const r = await apiGet(`/api/filters/operators?dataType=${field.dataType}`);
                    if (r.ok) {
                        opSel.innerHTML = '<option value="">— Operator —</option>' +
                            r.data.map(o => `<option value="${o.value}">${esc(o.name.replace(/([A-Z])/g, ' $1').trim())}</option>`).join('');
                        f.operator = '';
                        updateSummary();
                    }
                }
            });

            if (opSel) opSel.addEventListener('change', () => {
                f.operator = opSel.value;
                updateSummary();
            });

            if (valEl) valEl.addEventListener('input', () => {
                f.value = valEl.value;
                updateSummary();
            });

            if (btnDel) btnDel.addEventListener('click', () => {
                filters = filters.filter(x => x.id !== f.id);
                renderFilterList();
                updateSummary();
            });
        });
    }

    function buildFilterRow(f) {
        const fieldOpts = availableFields.map(field =>
            `<option value="${esc(field.name)}" ${field.name === f.fieldName ? 'selected' : ''}>${esc(field.name)}</option>`
        ).join('');

        return `
        <div class="filter-row" id="filter-row-${f.id}">
          <div class="filter-fields">
            <select class="form-select form-select-sm filter-field">
              <option value="">— Field —</option>${fieldOpts}
            </select>
            <select class="form-select form-select-sm filter-op">
              <option value="">— Operator —</option>
            </select>
            <input type="text" class="form-control form-control-sm filter-val"
                   placeholder="Value" value="${esc(f.value || '')}">
            <button type="button" class="btn btn-sm btn-outline-danger filter-del" title="Remove">
              <i class="bi bi-x-lg"></i>
            </button>
          </div>
        </div>`;
    }

    // ── Group / Sort ─────────────────────────────────────────────────────
    function updateGroupSortDropdowns() {
        const opts = '<option value="">— None —</option>' +
            availableFields.map(f => `<option value="${esc(f.name)}">${esc(f.name)}</option>`).join('');

        if (groupByEl) { groupByEl.innerHTML = opts; groupByEl.disabled = !availableFields.length; }
        if (sortByEl)  { sortByEl.innerHTML  = opts; sortByEl.disabled  = !availableFields.length; }
    }

    if (sortByEl) {
        sortByEl.addEventListener('change', () => {
            if (sortDirRow) sortDirRow.style.display = sortByEl.value ? '' : 'none';
            updateSummary();
        });
    }

    // ── Build summary ─────────────────────────────────────────────────────
    function updateSummary() {
        if (!buildSummaryEl) return;
        const tplName = templateSelect?.options[templateSelect.selectedIndex]?.text || '-';
        const fCount  = selectedFields.size;
        const filt    = filters.filter(f => f.fieldName && f.operator).length;
        const group   = groupByEl?.value || '';

        buildSummaryEl.innerHTML = `
          <strong>Template:</strong> ${tplName === '— Select template —' ? '-' : esc(tplName)}<br>
          <strong>Fields:</strong> ${fCount} selected<br>
          <strong>Filters:</strong> ${filt}<br>
          <strong>Group by:</strong> ${group ? esc(group) : 'None'}
        `;

        if (btnSave) btnSave.disabled = !templateSelect?.value;
    }

    // ── Generate ─────────────────────────────────────────────────────────
    if (btnGenerate) {
        btnGenerate.addEventListener('click', generateReport);
    }

    async function generateReport() {
        generateError.classList.add('d-none');
        generateLoading.classList.remove('d-none');
        btnGenerate.disabled = true;

        try {
            const def = buildDefinition();
            const r = await apiPost('/ReportBuilder/Generate', def);
            if (!r.ok) {
                const msgs = r.data?.errors ? Object.values(r.data.errors).flat() : [r.data?.error || 'Generation failed.'];
                generateError.innerHTML = msgs.map(m => `<div>${esc(m)}</div>`).join('');
                generateError.classList.remove('d-none');
                return;
            }
            // Navigate to viewer
            window.location.href = '/ReportViewer';
        } catch (e) {
            generateError.textContent = 'Unexpected error: ' + e.message;
            generateError.classList.remove('d-none');
        } finally {
            generateLoading.classList.add('d-none');
            btnGenerate.disabled = false;
        }
    }

    // ── Save ─────────────────────────────────────────────────────────────
    if (btnSave) {
        btnSave.addEventListener('click', saveReport);
    }

    async function saveReport() {
        const name = reportNameEl?.value?.trim();
        if (!name) { reportNameEl?.focus(); return; }
        const def = buildDefinition();
        const r = await apiPost('/ReportBuilder/Save', { name, definition: def });
        if (r.ok) {
            alert('Report saved successfully!');
        } else {
            alert('Save failed: ' + (r.data?.error || 'Unknown error'));
        }
    }

    // ── Build definition object ───────────────────────────────────────────
    function buildDefinition() {
        const templateId   = templateSelect?.value || '';
        const templateName = templateSelect?.options[templateSelect.selectedIndex]?.text || '';

        const fields = availableFields
            .filter(f => selectedFields.has(f.name))
            .map((f, i) => ({ fieldName: f.name, displayLabel: f.name, order: i, isVisible: true }));

        const filtersOut = filters
            .filter(f => f.fieldName && f.operator)
            .map(f => {
                const field = availableFields.find(x => x.name === f.fieldName);
                return {
                    fieldName:     f.fieldName,
                    operator:      parseInt(f.operator),
                    value:         f.value || '',
                    fieldDataType: field?.dataType ?? 0
                };
            });

        const groupings = groupByEl?.value
            ? [{ fieldName: groupByEl.value, order: 0, showSubtotals: false, sortDirection: 0 }]
            : [];

        const sorting = sortByEl?.value
            ? [{ fieldName: sortByEl.value, direction: parseInt(sortDirEl?.value || '0'), order: 0 }]
            : [];

        return {
            name:         reportNameEl?.value?.trim() || 'Untitled Report',
            description:  reportDescEl?.value?.trim() || '',
            templateId,
            templateName: templateName === '— Select template —' ? '' : templateName,
            repositoryId: '',
            fields,
            filters:      filtersOut,
            groupings,
            sorting,
            calculations: [],
            maxRecords:   parseInt(maxRecordsEl?.value || '5000')
        };
    }

    // ── Apply definition from AI ──────────────────────────────────────────
    async function applyDefinitionToForm(def) {
        if (!def) return;

        // Set report name
        if (reportNameEl && def.name) reportNameEl.value = def.name;

        // Set template and load fields
        if (templateSelect && def.templateId) {
            templateSelect.value = def.templateId;
            await loadTemplate(def.templateId);
        }

        // Set selected fields
        if (def.fields?.length) {
            selectedFields = new Set(def.fields.map(f => f.fieldName));
            renderFieldList();
        }

        // Set filters
        if (def.filters?.length) {
            filterIdCounter = 0;
            filters = def.filters.map(f => ({
                id: ++filterIdCounter,
                fieldName: f.fieldName,
                operator: String(f.operator),
                value: f.value || ''
            }));
            renderFilterList();
        }

        // Set grouping
        if (groupByEl && def.groupings?.[0]?.fieldName) {
            groupByEl.value = def.groupings[0].fieldName;
        }

        // Set sorting
        if (sortByEl && def.sorting?.[0]?.fieldName) {
            sortByEl.value = def.sorting[0].fieldName;
            if (sortDirEl) sortDirEl.value = String(def.sorting[0].direction ?? 0);
            if (sortDirRow) sortDirRow.style.display = '';
        }

        updateSummary();
    }

    // ── Utilities ─────────────────────────────────────────────────────────
    function esc(s) {
        return String(s ?? '').replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;').replace(/"/g,'&quot;');
    }

    // ── Load existing definition (edit mode) ──────────────────────────────
    if (window.EXISTING_DEFINITION) {
        applyDefinitionToForm(window.EXISTING_DEFINITION);
    }

    // ── Init summary ─────────────────────────────────────────────────────
    updateSummary();
    if (sortByEl) sortByEl.dispatchEvent(new Event('change'));
})();
