window.BeneficiaryConsole = (function () {
    const LOADING_PHRASES = [
        'Reading the directory\u2026',
        'Matching records\u2026',
        'Almost there\u2026'
    ];

    function esc(str) {
        if (str === null || str === undefined) return '';
        return String(str)
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;')
            .replace(/'/g, '&#39;');
    }

    async function fetchJson(url, options) {
        const opts = Object.assign({
            headers: {
                'Content-Type': 'application/json',
                'Accept': 'application/json',
                'X-Requested-With': 'XMLHttpRequest'
            }
        }, options || {});

        const resp = await fetch(url, opts);
        if (resp.status === 401) {
            window.location.href = '/Home/Index';
            throw new Error('Session expired.');
        }
        if (resp.status === 403) {
            window.location.href = '/error/AccessDenied';
            throw new Error('Access denied.');
        }
        const text = await resp.text();
        let data = {};
        try { data = text ? JSON.parse(text) : {}; } catch (_) { data = { error: text }; }
        if (!resp.ok) {
            throw new Error(data.error || 'The request failed. Please try again.');
        }
        return data;
    }

    function startLoadingMessage(el) {
        if (!el) return () => {};
        let idx = 0;
        el.textContent = LOADING_PHRASES[0];
        const timer = setInterval(() => {
            idx = (idx + 1) % LOADING_PHRASES.length;
            el.textContent = LOADING_PHRASES[idx];
        }, 1800);
        return () => clearInterval(timer);
    }

    function wireDateInput(input) {
        if (!input) return;
        input.addEventListener('input', function () {
            let digits = input.value.replace(/\D/g, '').slice(0, 8);
            if (digits.length > 4) {
                input.value = digits.slice(0, 2) + '-' + digits.slice(2, 4) + '-' + digits.slice(4);
            } else if (digits.length > 2) {
                input.value = digits.slice(0, 2) + '-' + digits.slice(2);
            } else {
                input.value = digits;
            }
        });
    }

    function validateDateRange(fromStr, toStr) {
        const maxYear = new Date().getFullYear() + 25;
        function parseOne(v) {
            if (!v || !v.trim()) return { ok: true, date: null };
            const t = v.trim();
            if (!/^\d{2}-\d{2}-\d{4}$/.test(t)) {
                return { ok: false, error: 'Enter the whole date: day, month and a four-digit year.' };
            }
            const [dd, mm, yyyy] = t.split('-').map(Number);
            if (yyyy < 1900 || yyyy > maxYear) {
                return { ok: false, error: `Enter a year from 1900 to ${maxYear}.` };
            }
            const d = new Date(yyyy, mm - 1, dd);
            if (d.getFullYear() !== yyyy || d.getMonth() !== mm - 1 || d.getDate() !== dd) {
                return { ok: false, error: 'Enter a valid date.' };
            }
            return { ok: true, date: d };
        }
        const f = parseOne(fromStr);
        if (!f.ok) return f;
        const t = parseOne(toStr);
        if (!t.ok) return t;
        if (f.date && t.date && f.date > t.date) {
            return { ok: false, error: 'The From date is after the To date.' };
        }
        return { ok: true, fromDate: f.date, toDate: t.date };
    }

    function createMultiSelect(container, config) {
        const defaultLabel = config.defaultLabel || 'All';
        let options = config.options || [];
        let selected = new Set(config.initial || []);
        const onChange = config.onChange || function () {};

        container.classList.add('bc-ms-wrap');
        container.innerHTML = `
            <button type="button" class="bc-ms-trigger" aria-expanded="false">
                <span class="bc-ms-text">${esc(defaultLabel)}</span>
                <i class="fa fa-caret-down"></i>
            </button>
            <div class="bc-ms-menu">
                <div class="d-flex justify-content-between align-items-center mb-2" style="gap:8px;">
                    <small class="text-muted bc-ms-count"></small>
                    <div class="d-flex align-items-center" style="gap:6px;">
                        <button type="button" class="btn btn-link btn-sm p-0 text-decoration-none bc-ms-all" style="height:auto;">Select all</button>
                        <button type="button" class="btn btn-link btn-sm p-0 text-decoration-none bc-ms-clear" style="height:auto;">Clear</button>
                        <button type="button" class="btn btn-primary btn-xs bc-ms-done">Done</button>
                    </div>
                </div>
                <input type="text" class="form-control form-control-sm mb-1 bc-ms-search d-none" placeholder="Type to narrow\u2026" />
                <div class="bc-ms-list"></div>
            </div>`;

        const trigger = container.querySelector('.bc-ms-trigger');
        const textEl = container.querySelector('.bc-ms-text');
        const menu = container.querySelector('.bc-ms-menu');
        const countEl = container.querySelector('.bc-ms-count');
        const searchEl = container.querySelector('.bc-ms-search');
        const listEl = container.querySelector('.bc-ms-list');

        function updateLabel() {
            if (selected.size === 0) {
                textEl.textContent = defaultLabel;
                countEl.textContent = 'None selected';
            } else if (selected.size === options.length && options.length > 0) {
                textEl.textContent = 'All selected';
                countEl.textContent = 'All selected';
            } else {
                const firstOpt = options.find(o => selected.has(String(o.value)));
                const firstLabel = firstOpt ? firstOpt.label : Array.from(selected)[0];
                textEl.textContent = selected.size === 1 ? firstLabel : `${firstLabel} +${selected.size - 1}`;
                countEl.textContent = `${selected.size} selected`;
            }
        }

        function renderList() {
            const q = (searchEl.value || '').trim().toLowerCase();
            searchEl.classList.toggle('d-none', options.length <= 12);
            const filtered = q ? options.filter(o => (o.label || '').toLowerCase().includes(q)) : options;
            listEl.innerHTML = filtered.map(o => {
                const v = String(o.value);
                const checked = selected.has(v) ? 'checked' : '';
                return `<label class="bc-ms-item"><input type="checkbox" value="${esc(v)}" ${checked}> <span>${esc(o.label)}</span></label>`;
            }).join('') || '<div class="text-muted small px-1">No options</div>';

            listEl.querySelectorAll('input[type=checkbox]').forEach(cb => {
                cb.addEventListener('change', function () {
                    if (this.checked) selected.add(this.value);
                    else selected.delete(this.value);
                    updateLabel();
                    onChange(getValues());
                });
            });
            updateLabel();
        }

        trigger.addEventListener('click', function (e) {
            e.stopPropagation();
            const isOpen = menu.classList.toggle('open');
            trigger.setAttribute('aria-expanded', String(isOpen));
        });
        menu.addEventListener('click', e => e.stopPropagation());
        document.addEventListener('click', () => {
            menu.classList.remove('open');
            trigger.setAttribute('aria-expanded', 'false');
        });
        searchEl.addEventListener('input', renderList);
        searchEl.addEventListener('keydown', e => e.stopPropagation());

        container.querySelector('.bc-ms-all').addEventListener('click', () => {
            selected = new Set(options.map(o => String(o.value)));
            renderList();
            onChange(getValues());
        });
        container.querySelector('.bc-ms-clear').addEventListener('click', () => {
            selected.clear();
            renderList();
            onChange(getValues());
        });
        container.querySelector('.bc-ms-done').addEventListener('click', () => {
            menu.classList.remove('open');
            trigger.setAttribute('aria-expanded', 'false');
        });

        function getValues() { return Array.from(selected); }
        function setOptions(newOpts, keepSelection) {
            options = newOpts || [];
            if (!keepSelection) selected.clear();
            renderList();
        }
        function clear() {
            selected.clear();
            renderList();
        }

        renderList();
        return { getValues, setOptions, clear, setValues: (vals) => { selected = new Set((vals || []).map(String)); renderList(); } };
    }

    function renderPager(container, state, onPageChange) {
        const storageKey = 'bc_pagesize_' + state.tableKey;
        const total = state.totalCount || 0;
        const pageSize = state.pageSize || 50;
        const page = state.page || 1;
        const totalPages = Math.max(1, Math.ceil(total / pageSize));
        const first = total === 0 ? 0 : ((page - 1) * pageSize) + 1;
        const last = Math.min(total, page * pageSize);

        container.innerHTML = `
            <div>${first}\u2013${last} of ${total.toLocaleString()}</div>
            <div class="bc-pager-controls">
                <label class="mb-0 d-inline-flex align-items-center" style="gap:6px;">
                    <span>Rows:</span>
                    <select class="form-select form-select-sm bc-ps-select">
                        ${[10, 25, 50, 100, 500].map(sz => `<option value="${sz}" ${sz === pageSize ? 'selected' : ''}>${sz}</option>`).join('')}
                    </select>
                </label>
                <span>Page ${page} of ${totalPages}</span>
                <div class="btn-group btn-group-sm">
                    <button type="button" class="btn btn-outline-secondary btn-sm" data-pg="1" ${page <= 1 ? 'disabled' : ''}>First</button>
                    <button type="button" class="btn btn-outline-secondary btn-sm" data-pg="${page - 1}" ${page <= 1 ? 'disabled' : ''}>Previous</button>
                    <button type="button" class="btn btn-outline-secondary btn-sm" data-pg="${page + 1}" ${page >= totalPages ? 'disabled' : ''}>Next</button>
                    <button type="button" class="btn btn-outline-secondary btn-sm" data-pg="${totalPages}" ${page >= totalPages ? 'disabled' : ''}>Last</button>
                </div>
            </div>`;

        container.querySelector('.bc-ps-select').addEventListener('change', function () {
            const newSize = parseInt(this.value, 10);
            try { localStorage.setItem(storageKey, String(newSize)); } catch (_) {}
            onPageChange(1, newSize);
        });
        container.querySelectorAll('button[data-pg]').forEach(btn => {
            btn.addEventListener('click', function () {
                const targetPg = parseInt(this.getAttribute('data-pg'), 10);
                onPageChange(targetPg, pageSize);
            });
        });
    }

    function getSavedPageSize(tableKey, fallback) {
        try {
            const v = parseInt(localStorage.getItem('bc_pagesize_' + tableKey) || '', 10);
            if ([10, 25, 50, 100, 500].includes(v)) return v;
        } catch (_) {}
        return fallback;
    }

    async function downloadExcel(url, payload, defaultName, btn) {
        const origText = btn ? btn.innerHTML : '';
        if (btn) {
            btn.disabled = true;
            btn.innerHTML = '<i class="fa fa-spinner fa-spin"></i> Preparing\u2026';
        }
        try {
            const resp = await fetch(url, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'X-Requested-With': 'XMLHttpRequest' },
                body: JSON.stringify(payload)
            });
            if (resp.status === 401) { window.location.href = '/Home/Index'; return; }
            if (!resp.ok) throw new Error('Export failed');
            const blob = await resp.blob();
            const link = document.createElement('a');
            link.href = URL.createObjectURL(blob);
            link.download = defaultName;
            document.body.appendChild(link);
            link.click();
            link.remove();
            URL.revokeObjectURL(link.href);
        } catch (_) {
            alert('The file could not be prepared. Please try again.');
        } finally {
            if (btn) {
                btn.disabled = false;
                btn.innerHTML = origText;
            }
        }
    }

    async function openDuplicatePanel(masterId) {
        let backdrop = document.getElementById('bcDupBackdrop');
        if (!backdrop) {
            backdrop = document.createElement('div');
            backdrop.id = 'bcDupBackdrop';
            backdrop.className = 'bc-drawer-backdrop';
            backdrop.innerHTML = `<div class="bc-drawer" role="dialog" aria-modal="true" aria-label="Possible duplicate">
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <h5 class="mb-0 fw-bold">Possible duplicate</h5>
                    <button type="button" class="btn-close" id="bcDupClose" aria-label="Close"></button>
                </div>
                <div id="bcDupBody"></div>
            </div>`;
            document.body.appendChild(backdrop);
            backdrop.addEventListener('click', e => { if (e.target === backdrop) backdrop.classList.remove('open'); });
            backdrop.querySelector('#bcDupClose').addEventListener('click', () => backdrop.classList.remove('open'));
            document.addEventListener('keydown', e => { if (e.key === 'Escape') backdrop.classList.remove('open'); });
        }
        const body = backdrop.querySelector('#bcDupBody');
        body.innerHTML = '<div class="bc-skeleton"></div><div class="bc-skeleton"></div>';
        backdrop.classList.add('open');

        try {
            const d = await fetchJson(`/BeneficiaryConsole/Api/Duplicates/${masterId}`);
            const rows = (d.matches || []).map(m => `
                <div class="border rounded p-2 mb-2">
                    <div class="d-flex justify-content-between align-items-start" style="gap:10px;">
                        <div>
                            <strong>${esc(m.memberName)}</strong>
                            <div class="small text-muted">${esc(m.applicationNumber)} &middot; ${esc(m.district)}</div>
                            <div class="small text-muted">Applied ${esc(m.registeredDateDisplay)} &middot; ${esc(m.status)}</div>
                            <div class="d-flex flex-wrap mt-1" style="gap:6px;">
                                ${m.sameMobile ? '<span class="bc-badge bc-badge-amber">Same mobile</span>' : ''}
                                ${m.sameAadhaar ? '<span class="bc-badge bc-badge-red">Same Aadhaar</span>' : ''}
                            </div>
                        </div>
                        ${m.inOfficerScope ? `<a class="btn btn-sm btn-outline-primary" target="_blank" href="/BeneficiaryConsole/Profile/${m.masterId}">Open</a>` : '<span class="small text-muted">Other district</span>'}
                    </div>
                </div>`).join('') || '<p class="text-muted">No other live record carries these numbers now.</p>';

            body.innerHTML = `
                <div class="mb-3">
                    <div class="fw-bold">${esc(d.memberName)}</div>
                    <div class="small text-muted bc-mono">${esc(d.applicationNumber)}</div>
                </div>
                <div class="alert alert-light border small">
                    <div><strong>Mobile:</strong> ${esc(d.mobileDisplay)} (${d.mobileSharedCount > 0 ? `Shared with ${d.mobileSharedCount} other(s)` : 'Not shared'})</div>
                    <div><strong>Aadhaar:</strong> ${esc(d.aadhaarDisplay)} (${d.aadhaarSharedCount > 0 ? `Shared with ${d.aadhaarSharedCount} other(s)` : 'Not shared'})</div>
                </div>
                ${rows}
                <div class="small text-muted mt-2">Flagged when another live record shares either normalised mobile or Aadhaar.</div>`;
        } catch (err) {
            body.innerHTML = `<div class="alert alert-danger">${esc(err.message)}</div>`;
        }
    }

    function statusChipHtml(text, bucket) {
        const b = (bucket || text || '').toLowerCase();
        let cls = 'bc-badge-gray';
        if (b.includes('approved') || b.includes('completed') || b.includes('disbursed') || b.includes('released') || b === 'active') cls = 'bc-badge-green';
        else if (b.includes('reject') || b === 'inactive') cls = 'bc-badge-red';
        else if (b.includes('wait') || b.includes('pending') || b.includes('progress') || b.includes('return')) cls = 'bc-badge-amber';
        else if (b.includes('submit')) cls = 'bc-badge-blue';
        return `<span class="bc-badge ${cls}">${esc(text)}</span>`;
    }

    function showModal(id) {
        const el = document.getElementById(id);
        if (!el) return;
        if (window.bootstrap && window.bootstrap.Modal && typeof window.bootstrap.Modal.getOrCreateInstance === 'function') {
            window.bootstrap.Modal.getOrCreateInstance(el).show();
        } else if (window.jQuery && typeof window.jQuery(el).modal === 'function') {
            window.jQuery(el).modal('show');
        }
    }

    function hideModal(id) {
        const el = document.getElementById(id);
        if (!el) return;
        if (window.bootstrap && window.bootstrap.Modal && typeof window.bootstrap.Modal.getOrCreateInstance === 'function') {
            window.bootstrap.Modal.getOrCreateInstance(el).hide();
        } else if (window.jQuery && typeof window.jQuery(el).modal === 'function') {
            window.jQuery(el).modal('hide');
        }
    }

    return {
        esc,
        fetchJson,
        startLoadingMessage,
        wireDateInput,
        validateDateRange,
        createMultiSelect,
        renderPager,
        getSavedPageSize,
        downloadExcel,
        openDuplicatePanel,
        statusChipHtml,
        showModal,
        hideModal
    };
})();
