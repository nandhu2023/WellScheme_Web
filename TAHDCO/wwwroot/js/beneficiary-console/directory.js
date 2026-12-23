(function () {
    const BC = window.BeneficiaryConsole;
    const state = {
        statusFilter: 'all',
        viewMode: 'member',
        query: '',
        sortColumn: 'created',
        sortDirection: 'desc',
        page: 1,
        pageSize: BC.getSavedPageSize('dir_member', 50),
        lastData: null,
        isMulti: false,
        filters: { fy: [], districts: [], statuses: [], schemes: [] }
    };

    const searchInput = document.getElementById('bcDirSearchInput');
    const tokenWrap = document.getElementById('bcTokenContainer');
    const summaryEl = document.getElementById('bcSummaryLine');
    const loadingEl = document.getElementById('bcLoadingState');
    const loadingText = document.getElementById('bcLoadingText');
    const singleArea = document.getElementById('bcSingleResultArea');
    const multiArea = document.getElementById('bcMultiResultArea');
    const headEl = document.getElementById('bcDirHead');
    const bodyEl = document.getElementById('bcDirBody');
    const pagerEl = document.getElementById('bcDirPager');
    const exportBtn = document.getElementById('bcDirExportBtn');

    let msFy, msDistrict, msStatus, msScheme;

    function detectMultiQuery(q) {
        if (!q || !q.trim()) return false;
        const t = q.trim();
        if (/^not provided$/i.test(t)) return false;
        if (/[,;\r\n\t|]/.test(t)) return true;
        const words = t.split(/\s+/);
        if (words.length > 1 && words.every(w => /^\d{6,}$/.test(w) || (w.includes('/') && w.length >= 6))) return true;
        if (/^\d{20}$|^\d{24}$/.test(t)) return true;
        return false;
    }

    function renderTokensPreview(q) {
        if (!detectMultiQuery(q)) {
            tokenWrap.innerHTML = '';
            return;
        }
        const parts = q.split(/[,;\r\n\t|]+/).map(s => s.trim()).filter(Boolean);
        const show = parts.slice(0, 6);
        tokenWrap.innerHTML = show.map((p, idx) =>
            `<span class="bc-token-chip">${BC.esc(p)} <button type="button" data-idx="${idx}" aria-label="Remove">&times;</button></span>`
        ).join('') + (parts.length > 6 ? `<span class="small text-muted align-self-center">+${parts.length - 6} more</span>` : '');

        tokenWrap.querySelectorAll('button[data-idx]').forEach(btn => {
            btn.addEventListener('click', function () {
                parts.splice(parseInt(this.getAttribute('data-idx'), 10), 1);
                searchInput.value = parts.join(', ');
                state.query = searchInput.value;
                runSearch(1);
            });
        });
    }

    async function loadFilterOptions() {
        msFy = BC.createMultiSelect(document.getElementById('bcFilterFy'), { defaultLabel: 'Any year' });
        msDistrict = BC.createMultiSelect(document.getElementById('bcFilterDistrict'), { defaultLabel: 'All districts' });
        msStatus = BC.createMultiSelect(document.getElementById('bcFilterStatus'), { defaultLabel: 'Any status' });
        msScheme = BC.createMultiSelect(document.getElementById('bcFilterScheme'), { defaultLabel: 'All schemes' });

        try {
            const opts = await BC.fetchJson('/BeneficiaryConsole/Api/FilterOptions');
            msFy.setOptions(opts.financialYears || []);
            msDistrict.setOptions(opts.districts || []);
            msStatus.setOptions(opts.applicationStatuses || []);
            msScheme.setOptions(opts.schemes || []);
        } catch (err) {
            document.getElementById('bcFilterNote').textContent = err.message;
        }
    }

    function updateFilterBadge() {
        const count = [state.filters.fy, state.filters.districts, state.filters.statuses, state.filters.schemes]
            .filter(a => a && a.length > 0).length;
        const badge = document.getElementById('bcAdvBadge');
        badge.textContent = String(count);
        badge.classList.toggle('d-none', count === 0);
    }

    async function runSearch(pageOverride) {
        if (pageOverride) state.page = pageOverride;
        state.query = searchInput.value.trim();
        renderTokensPreview(state.query);

        const stopLoading = BC.startLoadingMessage(loadingText);
        loadingEl.classList.remove('d-none');

        try {
            if (detectMultiQuery(state.query)) {
                state.isMulti = true;
                singleArea.classList.add('d-none');
                multiArea.classList.remove('d-none');
                const data = await BC.fetchJson('/BeneficiaryConsole/Api/Directory/MultiSearch', {
                    method: 'POST',
                    body: JSON.stringify({ query: state.query, statusFilter: state.statusFilter })
                });
                state.lastData = data;
                renderMultiResults(data);
            } else if (state.viewMode === 'scheme') {
                state.isMulti = false;
                multiArea.classList.add('d-none');
                singleArea.classList.remove('d-none');
                const data = await BC.fetchJson('/BeneficiaryConsole/Api/Reports/Detail', {
                    method: 'POST',
                    body: JSON.stringify({
                        reportKind: 'schemes',
                        query: state.query,
                        districts: state.filters.districts,
                        applicationStatuses: state.filters.statuses,
                        schemeIds: state.filters.schemes.map(Number),
                        financialYears: state.filters.fy.map(Number),
                        sortColumn: state.sortColumn,
                        sortDirection: state.sortDirection,
                        page: state.page,
                        pageSize: state.pageSize
                    })
                });
                state.lastData = data;
                renderSchemeTable(data);
            } else {
                state.isMulti = false;
                multiArea.classList.add('d-none');
                singleArea.classList.remove('d-none');
                const data = await BC.fetchJson('/BeneficiaryConsole/Api/Directory/Search', {
                    method: 'POST',
                    body: JSON.stringify({
                        query: state.query,
                        scope: state.viewMode,
                        statusFilter: state.statusFilter,
                        financialYears: state.filters.fy.map(Number),
                        districts: state.filters.districts,
                        applicationStatuses: state.filters.statuses,
                        schemeIds: state.filters.schemes.map(Number),
                        sortColumn: state.sortColumn,
                        sortDirection: state.sortDirection,
                        page: state.page,
                        pageSize: state.pageSize
                    })
                });
                state.lastData = data;
                renderMemberTable(data);
            }
        } catch (err) {
            summaryEl.textContent = err.message;
            bodyEl.innerHTML = '';
        } finally {
            stopLoading();
            loadingEl.classList.add('d-none');
        }
    }

    function sortHeader(key, label) {
        const active = state.sortColumn === key;
        const arrow = active ? (state.sortDirection === 'asc' ? '&uarr;' : '&darr;') : '&#8597;';
        const aria = active ? (state.sortDirection === 'asc' ? 'ascending' : 'descending') : 'none';
        return `<th aria-sort="${aria}"><button type="button" class="bc-sort-btn" data-sort="${key}">${BC.esc(label)} <span>${arrow}</span></button></th>`;
    }

    function wireSortHeaders() {
        headEl.querySelectorAll('button[data-sort]').forEach(btn => {
            btn.addEventListener('click', function () {
                const col = this.getAttribute('data-sort');
                if (state.sortColumn === col) {
                    state.sortDirection = state.sortDirection === 'asc' ? 'desc' : 'asc';
                } else {
                    state.sortColumn = col;
                    state.sortDirection = 'asc';
                }
                runSearch(1);
            });
        });
    }

    function renderMemberTable(data) {
        summaryEl.textContent = data.summaryText || `${data.totalCount} records`;
        headEl.innerHTML = `<tr>
            <th>View</th>
            ${sortHeader('name', 'Name')}
            ${sortHeader('appno', 'Application No.')}
            ${sortHeader('tncwwb', 'TNCWWB ID')}
            ${sortHeader('mobile', 'Mobile')}
            ${sortHeader('aadhaar', 'Aadhaar')}
            ${sortHeader('age', 'Age')}
            ${sortHeader('gender', 'Sex')}
            ${sortHeader('caste', 'Caste')}
            ${sortHeader('district', 'District')}
            ${sortHeader('scheme', 'Latest Scheme')}
            ${sortHeader('status', 'Stage')}
            ${sortHeader('created', 'Created')}
        </tr>`;
        wireSortHeaders();

        const items = data.items || [];
        if (items.length === 0) {
            bodyEl.innerHTML = `<tr><td colspan="13" class="text-center py-4 text-muted">${state.query ? `No beneficiaries match \u201c${BC.esc(state.query)}\u201d.` : 'No beneficiaries match these filters.'}</td></tr>`;
        } else {
            const ret = encodeURIComponent(window.location.pathname + window.location.search);
            bodyEl.innerHTML = items.map(r => `<tr>
                <td><a class="btn btn-sm btn-outline-primary bc-view-btn" href="/BeneficiaryConsole/Profile/${r.latestMasterId}?from=${ret}&fromLabel=Beneficiary+Directory" title="View profile"><i class="fa fa-eye"></i></a></td>
                <td>
                    <strong>${BC.esc(r.memberName)}</strong>
                    ${!r.isActive ? '<span class="bc-badge bc-badge-gray ms-1">Inactive</span>' : ''}
                    ${r.isDuplicate ? `<button type="button" class="bc-badge bc-badge-dup ms-1 bc-dup-trigger" data-id="${r.latestMasterId}" title="Why is this a duplicate?">Duplicate</button>` : ''}
                </td>
                <td class="bc-mono">${BC.esc(r.applicationNumber)}</td>
                <td class="bc-mono">${BC.esc(r.tncwwbId)}</td>
                <td class="bc-mono">${BC.esc(r.mobile)}</td>
                <td class="bc-mono">${BC.esc(r.aadhaar)}</td>
                <td>${r.age ?? '\u2014'}</td>
                <td>${BC.esc(r.gender)}</td>
                <td>${BC.esc(r.caste)}</td>
                <td>${BC.esc(r.district)}</td>
                <td class="bc-wrap-cell">${BC.esc(r.latestSchemeName)}</td>
                <td>${BC.statusChipHtml(r.applicationStatus, r.statusBucket)}</td>
                <td>${BC.esc(r.recordCreatedDisplay)}</td>
            </tr>`).join('');
            bodyEl.querySelectorAll('.bc-dup-trigger').forEach(btn => {
                btn.addEventListener('click', () => BC.openDuplicatePanel(btn.getAttribute('data-id')));
            });
        }

        BC.renderPager(pagerEl, {
            tableKey: 'dir_member',
            totalCount: data.totalCount,
            page: data.page,
            pageSize: data.pageSize
        }, (pg, sz) => { state.page = pg; state.pageSize = sz; runSearch(); });
    }

    function renderSchemeTable(data) {
        summaryEl.textContent = `${data.totalCount.toLocaleString()} matching scheme application(s)`;
        headEl.innerHTML = `<tr>
            <th>View</th>
            ${sortHeader('appno', 'Application No.')}
            ${sortHeader('scheme', 'Scheme Name')}
            ${sortHeader('status', 'Status')}
            ${sortHeader('name', 'Beneficiary Name')}
            ${sortHeader('mobile', 'Mobile')}
            ${sortHeader('aadhaar', 'Aadhaar')}
            ${sortHeader('district', 'District')}
            ${sortHeader('cost', 'Scheme Cost')}
            ${sortHeader('created', 'Created')}
        </tr>`;
        wireSortHeaders();

        const items = data.items || [];
        if (items.length === 0) {
            bodyEl.innerHTML = '<tr><td colspan="10" class="text-center py-4 text-muted">No applications found.</td></tr>';
        } else {
            const ret = encodeURIComponent(window.location.pathname + window.location.search);
            bodyEl.innerHTML = items.map(r => `<tr>
                <td><a class="btn btn-sm btn-outline-primary bc-view-btn" href="/BeneficiaryConsole/Profile/${r.masterId}?from=${ret}&fromLabel=Beneficiary+Directory"><i class="fa fa-eye"></i></a></td>
                <td class="bc-mono">${BC.esc(r.applicationNumber)}</td>
                <td class="bc-wrap-cell">${BC.esc(r.schemeName)}</td>
                <td>${BC.statusChipHtml(r.schemeStatus)}</td>
                <td><strong>${BC.esc(r.memberName)}</strong></td>
                <td class="bc-mono">${BC.esc(r.mobile)}</td>
                <td class="bc-mono">${BC.esc(r.aadhaar)}</td>
                <td>${BC.esc(r.district)}</td>
                <td>${BC.esc(r.schemeCostDisplay)}</td>
                <td>${BC.esc(r.createdDateDisplay)}</td>
            </tr>`).join('');
        }

        BC.renderPager(pagerEl, {
            tableKey: 'dir_scheme',
            totalCount: data.totalCount,
            page: data.page,
            pageSize: data.pageSize
        }, (pg, sz) => { state.page = pg; state.pageSize = sz; runSearch(); });
    }

    function renderMultiResults(data) {
        summaryEl.textContent = `${data.matchedTermCount} of ${data.searchedCount} value(s) matched (${data.attentionCount} need attention).`;
        let html = '';
        if (data.truncationMessage) {
            html += `<div class="alert alert-warning small">${BC.esc(data.truncationMessage)}</div>`;
        }
        if (data.notFoundCount > 0) {
            html += `<div class="alert alert-warning small">${data.notFoundCount} of ${data.searchedCount} values found nothing. See <strong>Search terms</strong> below.</div>`;
        }

        const members = data.memberMatches || [];
        html += `<h6 class="fw-bold mt-2">Beneficiary matches (${members.length})</h6>`;
        if (members.length === 0) {
            html += '<p class="text-muted small">No beneficiaries found for these values.</p>';
        } else {
            html += `<div class="bc-table-wrap mb-3"><table class="bc-table">
                <thead><tr><th>View</th><th>Matched by</th><th>Name</th><th>App No.</th><th>Mobile</th><th>Aadhaar</th><th>District</th><th>Stage</th></tr></thead>
                <tbody>${members.map(m => `<tr>
                    <td><a class="btn btn-sm btn-outline-primary bc-view-btn" href="/BeneficiaryConsole/Profile/${m.latestMasterId}"><i class="fa fa-eye"></i></a></td>
                    <td><span class="bc-badge bc-badge-blue">${BC.esc(m.matchedBy)}</span></td>
                    <td><strong>${BC.esc(m.memberName)}</strong></td>
                    <td class="bc-mono">${BC.esc(m.applicationNumber)}</td>
                    <td class="bc-mono">${BC.esc(m.mobile)}</td>
                    <td class="bc-mono">${BC.esc(m.aadhaar)}</td>
                    <td>${BC.esc(m.district)}</td>
                    <td>${BC.statusChipHtml(m.applicationStatus, m.statusBucket)}</td>
                </tr>`).join('')}</tbody>
            </table></div>`;
        }

        html += `<h6 class="fw-bold mt-3">Search terms (${(data.terms || []).length})</h6>
            <div class="bc-table-wrap"><table class="bc-table">
            <thead><tr><th>Value searched</th><th>Read as</th><th>Result</th><th>Details / Reason</th></tr></thead>
            <tbody>${(data.terms || []).map(t => `<tr>
                <td class="bc-mono">${BC.esc(t.valueSearched)}</td>
                <td>${BC.esc(t.readAs)}</td>
                <td>${BC.statusChipHtml(t.resultLabel, t.matchCount > 0 ? 'approved' : 'rejected')}</td>
                <td class="small">
                    ${BC.esc(t.reason || t.sharedIdentifierNote || '')}
                    ${t.suggestedRewrite ? `<button type="button" class="btn btn-link btn-sm p-0 ms-2 bc-rewrite-btn" style="height:auto;" data-q="${BC.esc(t.suggestedRewrite)}">Search \u201c${BC.esc(t.suggestedRewrite)}\u201d</button>` : ''}
                </td>
            </tr>`).join('')}</tbody></table></div>`;

        multiArea.innerHTML = html;
        multiArea.querySelectorAll('.bc-rewrite-btn').forEach(btn => {
            btn.addEventListener('click', function () {
                searchInput.value = this.getAttribute('data-q');
                runSearch(1);
            });
        });
    }

    // Event bindings
    document.querySelectorAll('#bcDirStatusChips button').forEach(btn => {
        btn.addEventListener('click', function () {
            document.querySelectorAll('#bcDirStatusChips button').forEach(b => b.classList.remove('active'));
            this.classList.add('active');
            state.statusFilter = this.getAttribute('data-status');
            runSearch(1);
        });
    });

    function setViewMode(mode) {
        state.viewMode = mode;
        document.getElementById('bcDirScopeSelect').value = mode;
        document.querySelectorAll('#bcDirViewChips button').forEach(b => {
            b.classList.toggle('active', b.getAttribute('data-view') === mode);
        });
        document.getElementById('bcAdvFiltersCard').classList.toggle('d-none', mode === 'scheme');
        runSearch(1);
    }

    document.querySelectorAll('#bcDirViewChips button').forEach(btn => {
        btn.addEventListener('click', () => setViewMode(btn.getAttribute('data-view')));
    });
    document.getElementById('bcDirScopeSelect').addEventListener('change', function () { setViewMode(this.value); });

    searchInput.addEventListener('keydown', function (e) {
        if (e.key === 'Enter') {
            e.preventDefault();
            e.stopPropagation();
            runSearch(1);
        }
    });
    document.getElementById('bcDirSearchBtn').addEventListener('click', () => runSearch(1));
    document.getElementById('bcDirClearBtn').addEventListener('click', () => {
        searchInput.value = '';
        runSearch(1);
    });
    document.getElementById('bcHowSearchToggle').addEventListener('click', e => {
        e.preventDefault();
        document.getElementById('bcHowSearchExamples').classList.toggle('d-none');
    });

    document.getElementById('bcAdvToggle').addEventListener('click', () => {
        const body = document.getElementById('bcAdvBody');
        const hidden = body.classList.toggle('d-none');
        document.getElementById('bcAdvArrow').textContent = hidden ? 'Show' : 'Hide';
    });

    document.getElementById('bcApplyFiltersBtn').addEventListener('click', () => {
        state.filters = {
            fy: msFy.getValues(),
            districts: msDistrict.getValues(),
            statuses: msStatus.getValues(),
            schemes: msScheme.getValues()
        };
        updateFilterBadge();
        runSearch(1);
    });
    document.getElementById('bcClearFiltersBtn').addEventListener('click', () => {
        msFy.clear(); msDistrict.clear(); msStatus.clear(); msScheme.clear();
        state.filters = { fy: [], districts: [], statuses: [], schemes: [] };
        updateFilterBadge();
        runSearch(1);
    });

    exportBtn.addEventListener('click', () => {
        if (!state.lastData) return;
        if (state.isMulti) {
            const cols = ['Matched by', 'Name', 'Application No.', 'Mobile', 'Aadhaar', 'District', 'Latest Scheme', 'Stage', 'Created'];
            const rows = (state.lastData.memberMatches || []).map(r => [r.matchedBy || '', r.memberName, r.applicationNumber, r.mobile, r.aadhaar, r.district, r.latestSchemeName, r.applicationStatus, r.recordCreatedDisplay]);
            BC.downloadExcel('/BeneficiaryConsole/Api/Export', { title: 'Beneficiary Multi-Search Results', fileName: 'multi-search-members.xlsx', columns: cols, rows, notes: [summaryEl.textContent] }, 'multi-search-members.xlsx', exportBtn);
        } else if (state.viewMode === 'scheme') {
            const cols = ['Application No.', 'Scheme Name', 'Status', 'Beneficiary Name', 'Mobile', 'Aadhaar', 'District', 'Scheme Cost', 'Created'];
            const rows = (state.lastData.items || []).map(r => [r.applicationNumber, r.schemeName, r.schemeStatus, r.memberName, r.mobile, r.aadhaar, r.district, r.schemeCostDisplay, r.createdDateDisplay]);
            BC.downloadExcel('/BeneficiaryConsole/Api/Export', { title: 'Scheme Applications Page', fileName: `scheme-applications-page-${state.page}.xlsx`, columns: cols, rows, notes: [summaryEl.textContent] }, `scheme-applications-page-${state.page}.xlsx`, exportBtn);
        } else {
            const cols = ['Name', 'Application No.', 'TNCWWB ID', 'Mobile', 'Aadhaar', 'Age', 'Sex', 'Caste', 'District', 'Latest Scheme', 'Stage', 'Created'];
            const rows = (state.lastData.items || []).map(r => [r.memberName, r.applicationNumber, r.tncwwbId, r.mobile, r.aadhaar, String(r.age ?? ''), r.gender, r.caste, r.district, r.latestSchemeName, r.applicationStatus, r.recordCreatedDisplay]);
            BC.downloadExcel('/BeneficiaryConsole/Api/Export', { title: 'Beneficiary Directory Page', fileName: `beneficiary-directory-page-${state.page}.xlsx`, columns: cols, rows, notes: [summaryEl.textContent] }, `beneficiary-directory-page-${state.page}.xlsx`, exportBtn);
        }
    });

    loadFilterOptions();
    runSearch(1);
})();
