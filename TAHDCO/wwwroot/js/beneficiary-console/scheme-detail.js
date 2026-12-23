(function () {
    const BC = window.BeneficiaryConsole;
    const schemeId = parseInt(document.getElementById('bcSchemeRoot').getAttribute('data-scheme-id'), 10);
    const params = new URLSearchParams(window.location.search);

    const state = {
        kind: 'applied',
        query: '',
        sortColumn: 'created',
        sortDirection: 'desc',
        page: 1,
        pageSize: BC.getSavedPageSize('scheme_detail', 25),
        stageBuckets: params.get('stage') ? [params.get('stage')] : [],
        filters: { fy: [], districts: [], genders: [], communities: [] },
        lastData: null
    };

    let msFy, msDistrict, msGender, msComm;
    let debounceTimer = null;

    async function initLookups() {
        msFy = BC.createMultiSelect(document.getElementById('bcSchFy'), { defaultLabel: 'Any year' });
        msDistrict = BC.createMultiSelect(document.getElementById('bcSchDistrict'), { defaultLabel: 'All districts' });
        msGender = BC.createMultiSelect(document.getElementById('bcSchGender'), { defaultLabel: 'Any gender' });
        msComm = BC.createMultiSelect(document.getElementById('bcSchComm'), { defaultLabel: 'Any caste/community' });
        try {
            const opts = await BC.fetchJson('/BeneficiaryConsole/Api/FilterOptions');
            msFy.setOptions(opts.financialYears || []);
            msDistrict.setOptions(opts.districts || []);
            msGender.setOptions(opts.genders || []);
            msComm.setOptions(opts.castes || []);
        } catch (_) {}
    }

    async function loadMembers(pageOverride) {
        if (pageOverride) state.page = pageOverride;
        const body = document.getElementById('bcSchBody');
        body.innerHTML = '<tr><td colspan="10"><div class="bc-skeleton"></div></td></tr>';

        try {
            const data = await BC.fetchJson(`/BeneficiaryConsole/Api/Schemes/${schemeId}/Members`, {
                method: 'POST',
                body: JSON.stringify({
                    schemeId,
                    kind: state.kind,
                    query: state.query,
                    financialYears: state.filters.fy.map(Number),
                    districts: state.filters.districts,
                    genderIds: state.filters.genders.map(Number),
                    communityIds: state.filters.communities.map(Number),
                    stageBuckets: state.stageBuckets,
                    sortColumn: state.sortColumn,
                    sortDirection: state.sortDirection,
                    page: state.page,
                    pageSize: state.pageSize
                })
            });
            state.lastData = data;
            document.getElementById('bcSchCrumb').textContent = data.schemeName || 'Scheme';
            document.getElementById('bcSchGroup').textContent = data.groupName || '';
            document.getElementById('bcSchName').textContent = data.schemeName || '';
            document.getElementById('bcSchSub').textContent = `Beneficiaries for ${data.schemeName || ''} (${data.ruleStatus || ''})`;
            document.getElementById('bcTabAppCount').textContent = String(data.appliedTotal || 0);
            document.getElementById('bcTabEligCount').textContent = String(data.eligibleTotal || 0);

            document.getElementById('bcSchCountLine').textContent = `${data.totalCount} beneficiary(ies)` + (state.query ? ` matching \u201c${state.query}\u201d.` : '.');
            renderTable(data);
        } catch (err) {
            body.innerHTML = `<tr><td colspan="10" class="text-danger">${BC.esc(err.message)}</td></tr>`;
        }
    }

    function renderTable(data) {
        const head = document.getElementById('bcSchHead');
        const body = document.getElementById('bcSchBody');
        const cols = state.kind === 'applied'
            ? ['Name', 'Application No.', 'Age', 'District', 'Mobile', 'Aadhaar', 'Cost', 'Submitted', 'Status', 'View']
            : ['Name', 'Aadhaar', 'Age', 'District', 'Mobile', 'Gender', 'Caste', 'Latest Status', 'View'];
        head.innerHTML = `<tr>${cols.map(c => `<th>${BC.esc(c)}</th>`).join('')}</tr>`;

        const items = data.items || [];
        if (items.length === 0) {
            body.innerHTML = `<tr><td colspan="${cols.length}" class="text-center py-4 text-muted">No beneficiary here yet.</td></tr>`;
        } else if (state.kind === 'applied') {
            body.innerHTML = items.map(r => `<tr class="bc-sch-row" data-id="${r.masterId}" style="cursor:pointer;">
                <td><strong>${BC.esc(r.memberName)}</strong></td>
                <td class="bc-mono">${BC.esc(r.applicationNumber)}</td>
                <td>${r.age ?? '\u2014'}</td>
                <td>${BC.esc(r.district)}</td>
                <td class="bc-mono">${BC.esc(r.mobile)}</td>
                <td class="bc-mono">${BC.esc(r.aadhaar)}</td>
                <td>${BC.esc(r.costDisplay)}</td>
                <td>${BC.esc(r.submittedDisplay)}</td>
                <td>${BC.statusChipHtml(r.status, r.stageBucket)}</td>
                <td><button type="button" class="btn btn-sm btn-outline-primary bc-view-btn bc-open-overlay" data-id="${r.masterId}"><i class="fa fa-eye"></i></button></td>
            </tr>`).join('');
        } else {
            body.innerHTML = items.map(r => `<tr class="bc-sch-row" data-id="${r.masterId}" style="cursor:pointer;">
                <td><strong>${BC.esc(r.memberName)}</strong></td>
                <td class="bc-mono">${BC.esc(r.aadhaar)}</td>
                <td>${r.age ?? '\u2014'}</td>
                <td>${BC.esc(r.district)}</td>
                <td class="bc-mono">${BC.esc(r.mobile)}</td>
                <td>${BC.esc(r.gender)}</td>
                <td>${BC.esc(r.caste)}</td>
                <td>${BC.statusChipHtml(r.status)}</td>
                <td><a class="btn btn-sm btn-outline-primary bc-view-btn" href="/BeneficiaryConsole/Profile/${r.masterId}?from=${encodeURIComponent(window.location.pathname)}&fromLabel=Scheme"><i class="fa fa-eye"></i></a></td>
            </tr>`).join('');
        }

        body.querySelectorAll('.bc-open-overlay').forEach(btn => {
            btn.addEventListener('click', e => {
                e.stopPropagation();
                openApplicationOverlay(btn.getAttribute('data-id'));
            });
        });
        body.querySelectorAll('.bc-sch-row').forEach(tr => {
            tr.addEventListener('click', function (e) {
                if (e.target.closest('a,button')) return;
                openApplicationOverlay(this.getAttribute('data-id'));
            });
        });

        BC.renderPager(document.getElementById('bcSchPager'), {
            tableKey: 'scheme_detail',
            totalCount: data.totalCount,
            page: data.page,
            pageSize: data.pageSize
        }, (pg, sz) => { state.page = pg; state.pageSize = sz; loadMembers(); });
    }

    async function openApplicationOverlay(masterId) {
        const ret = encodeURIComponent(window.location.pathname + window.location.search);
        document.getElementById('bcOverlayProfileLink').href = `/BeneficiaryConsole/Profile/${masterId}?from=${ret}&fromLabel=Scheme`;
        document.getElementById('bcOverlayBody').innerHTML = '<div class="small text-muted">Reading the application\u2026</div><div class="bc-skeleton"></div>';
        BC.showModal('bcAppOverlayModal');

        try {
            const p = await BC.fetchJson(`/BeneficiaryConsole/Api/Profile/${masterId}`);
            document.getElementById('bcOverlaySub').textContent = `${p.memberName} (${p.primaryCode})`;
            const apps = (p.applications || []).filter(a => a.schemeId === schemeId);
            const shownApps = apps.length > 0 ? apps : (p.applications || []);

            document.getElementById('bcOverlayBody').innerHTML = shownApps.map(a => `
                <div class="border rounded p-3 mb-3">
                    <div class="d-flex justify-content-between align-items-center mb-2">
                        <strong>${BC.esc(a.schemeName)}</strong>
                        ${BC.statusChipHtml(a.statusName, a.statusBucket)}
                    </div>
                    <div class="small mb-2">
                        <div><strong>Application No.:</strong> <span class="bc-mono">${BC.esc(a.applicationNumber)}</span></div>
                        <div><strong>Submitted:</strong> ${BC.esc(a.submittedDisplay)} &middot; <strong>Amount:</strong> ${BC.esc(a.schemeCostDisplay)}</div>
                    </div>
                    <div class="small fw-bold mt-2">Approval history (${(a.approvalHistory || []).length})</div>
                    ${(a.approvalHistory || []).length === 0
                        ? '<div class="small text-muted">No approval move recorded yet — the application sits where it was filed.</div>'
                        : `<ul class="ps-3 mb-0 small">${a.approvalHistory.map(h => `<li>${BC.esc(h.fromStatus)} &rarr; ${BC.esc(h.toStatus)} (${BC.esc(h.dateDisplay)}) ${h.reason ? `— ${BC.esc(h.reason)}` : ''}</li>`).join('')}</ul>`}
                </div>`).join('') || '<div class="small text-muted">No application found for this scheme.</div>';
        } catch (_) {
            document.getElementById('bcOverlayBody').innerHTML = '<div class="alert alert-danger small">That application could not be read. Try again in a moment.</div>';
        }
    }

    document.querySelectorAll('#bcSchTabs a').forEach(a => {
        a.addEventListener('click', e => {
            e.preventDefault();
            document.querySelectorAll('#bcSchTabs a').forEach(x => x.classList.remove('active'));
            a.classList.add('active');
            state.kind = a.getAttribute('data-kind');
            loadMembers(1);
        });
    });

    const searchInput = document.getElementById('bcSchSearch');
    searchInput.addEventListener('input', () => {
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(() => { state.query = searchInput.value.trim(); loadMembers(1); }, 300);
    });
    searchInput.addEventListener('keydown', e => e.stopPropagation());

    document.getElementById('bcSchFilterToggle').addEventListener('click', () => {
        document.getElementById('bcSchFiltersPanel').classList.toggle('d-none');
    });
    document.getElementById('bcSchApplyBtn').addEventListener('click', () => {
        state.filters = { fy: msFy.getValues(), districts: msDistrict.getValues(), genders: msGender.getValues(), communities: msComm.getValues() };
        const cnt = Object.values(state.filters).filter(a => a.length > 0).length;
        document.getElementById('bcSchFilterBadge').textContent = String(cnt);
        loadMembers(1);
    });
    document.getElementById('bcSchClearBtn').addEventListener('click', () => {
        msFy.clear(); msDistrict.clear(); msGender.clear(); msComm.clear();
        state.filters = { fy: [], districts: [], genders: [], communities: [] };
        document.getElementById('bcSchFilterBadge').textContent = '0';
        loadMembers(1);
    });

    document.getElementById('bcSchExportBtn').addEventListener('click', () => {
        if (!state.lastData) return;
        const cols = ['Name', 'Application No.', 'Age', 'District', 'Mobile', 'Aadhaar', 'Cost', 'Submitted', 'Status'];
        const rows = (state.lastData.items || []).map(r => [r.memberName, r.applicationNumber, String(r.age ?? ''), r.district, r.mobile, r.aadhaar, r.costDisplay, r.submittedDisplay, r.status]);
        BC.downloadExcel('/BeneficiaryConsole/Api/Export', {
            title: `${state.lastData.schemeName || 'Scheme'} — ${state.kind}`,
            fileName: `scheme-${schemeId}-${state.kind}.xlsx`,
            columns: cols,
            rows: rows,
            notes: [document.getElementById('bcSchCountLine').textContent]
        }, `scheme-${schemeId}-${state.kind}.xlsx`, document.getElementById('bcSchExportBtn'));
    });

    document.getElementById('bcOverlayXClose').addEventListener('click', () => BC.hideModal('bcAppOverlayModal'));
    document.getElementById('bcOverlayCloseBtn').addEventListener('click', () => BC.hideModal('bcAppOverlayModal'));

    initLookups().then(() => loadMembers(1));
})();
