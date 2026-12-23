(function () {
    const BC = window.BeneficiaryConsole;
    const root = document.getElementById('bcReportsRoot');
    const state = {
        activeTab: root.getAttribute('data-initial-tab') || 'summary',
        catalogue: [],
        summaryResults: {},
        summaryPollers: {},
        activeModalKey: null,
        modalPage: 1,
        detailSortCol: 'created',
        detailSortDir: 'desc',
        detailPage: 1,
        detailPageSize: BC.getSavedPageSize('report_detail', 25),
        detailRefreshTimer: null
    };

    const sumFy = document.getElementById('bcSumFy');
    const sumFrom = document.getElementById('bcSumFrom');
    const sumTo = document.getElementById('bcSumTo');
    const sumMem = document.getElementById('bcSumMembership');
    const sumPeriodErr = document.getElementById('bcSumPeriodErr');
    const detFrom = document.getElementById('bcDetFrom');
    const detTo = document.getElementById('bcDetTo');

    let msSumDist, msDetDist, msDetBlock, msDetVp, msDetUrban, msDetScheme, msDetStatus, msDetFy;

    BC.wireDateInput(sumFrom);
    BC.wireDateInput(sumTo);
    BC.wireDateInput(detFrom);
    BC.wireDateInput(detTo);

    function fmtDdMmYyyy(d) {
        return `${String(d.getDate()).padStart(2, '0')}-${String(d.getMonth() + 1).padStart(2, '0')}-${d.getFullYear()}`;
    }

    function updateSumBasis() {
        const fyText = sumFy.value ? sumFy.options[sumFy.selectedIndex].text : '';
        const rangeText = (sumFrom.value || sumTo.value) ? `${sumFrom.value || 'start'} to ${sumTo.value || 'today'}` : '';
        const period = fyText || rangeText || 'all dates';
        const dCount = msSumDist ? msSumDist.getValues().length : 0;
        const dist = dCount === 0 ? 'all scoped districts' : `${dCount} district(s)`;
        document.getElementById('bcSumBasis').textContent = `Covering ${period} in ${dist}.`;

        const check = BC.validateDateRange(sumFrom.value, sumTo.value);
        if (!check.ok) {
            sumPeriodErr.textContent = `${check.error} A report run for this period shows no data.`;
            sumPeriodErr.classList.remove('d-none');
        } else {
            sumPeriodErr.classList.add('d-none');
        }
        return check.ok;
    }

    async function initLookups() {
        msSumDist = BC.createMultiSelect(document.getElementById('bcSumDistrict'), { defaultLabel: 'All districts', onChange: updateSumBasis });
        msDetDist = BC.createMultiSelect(document.getElementById('bcDetDistrict'), { defaultLabel: 'All districts', onChange: onDetailDistrictChange });
        msDetBlock = BC.createMultiSelect(document.getElementById('bcDetBlock'), { defaultLabel: 'All blocks', onChange: onBlockChange });
        msDetVp = BC.createMultiSelect(document.getElementById('bcDetVp'), { defaultLabel: 'All panchayats' });
        msDetUrban = BC.createMultiSelect(document.getElementById('bcDetUrbanBody'), { defaultLabel: 'All urban bodies' });
        msDetScheme = BC.createMultiSelect(document.getElementById('bcDetScheme'), { defaultLabel: 'All schemes' });
        msDetStatus = BC.createMultiSelect(document.getElementById('bcDetStatus'), { defaultLabel: 'Any status' });
        msDetFy = BC.createMultiSelect(document.getElementById('bcDetFy'), { defaultLabel: 'Any year' });

        try {
            const opts = await BC.fetchJson('/BeneficiaryConsole/Api/FilterOptions');
            (opts.financialYears || []).forEach(y => {
                const o = document.createElement('option');
                o.value = y.value;
                o.textContent = y.label;
                sumFy.appendChild(o);
            });
            msSumDist.setOptions(opts.districts || []);
            msDetDist.setOptions(opts.districts || []);
            msDetScheme.setOptions(opts.schemes || []);
            msDetStatus.setOptions(opts.applicationStatuses || []);
            msDetFy.setOptions(opts.financialYears || []);
        } catch (_) {}

        try {
            state.catalogue = await BC.fetchJson('/BeneficiaryConsole/Api/Reports/SummaryCatalogue');
            renderSummaryCatalogue();
        } catch (err) {
            document.getElementById('bcSummaryCardsContainer').innerHTML = `<div class="alert alert-danger">${BC.esc(err.message)}</div>`;
        }
        updateSumBasis();
    }

    function renderSummaryCatalogue() {
        const container = document.getElementById('bcSummaryCardsContainer');
        const groups = [];
        const map = {};
        for (const item of state.catalogue) {
            if (!map[item.group]) { map[item.group] = []; groups.push({ name: item.group, items: map[item.group] }); }
            map[item.group].push(item);
        }

        container.innerHTML = groups.map(g => `
            <div class="mb-3">
                <h6 class="fw-bold text-uppercase text-muted small mb-2">${BC.esc(g.name)}</h6>
                <div class="bc-grid-cards">
                    ${g.items.map(r => {
                        const res = state.summaryResults[r.key];
                        const statusPill = !res
                            ? '<span class="bc-badge bc-badge-gray">Not run</span>'
                            : res.error
                                ? '<span class="bc-badge bc-badge-red">Failed</span>'
                                : res.ready
                                    ? `<span class="bc-badge bc-badge-green">Ready</span> <span class="small ms-1 fw-bold">${res.primaryCount.toLocaleString()}</span>`
                                    : '<span class="bc-badge bc-badge-amber">Running</span>';
                        return `<div class="bc-card mb-0" data-report-card="${BC.esc(r.key)}">
                            <div class="d-flex justify-content-between align-items-start mb-2" style="gap:8px;">
                                <strong>${BC.esc(r.title)}</strong>
                                <div>${statusPill}</div>
                            </div>
                            <p class="small text-muted mb-3">${BC.esc(r.footnote)}</p>
                            ${res && res.error ? `<div class="small text-danger mb-2">${BC.esc(res.error)}</div>` : ''}
                            <div class="d-flex justify-content-between align-items-center">
                                <div class="d-flex align-items-center" style="gap:6px;">
                                    <button type="button" class="btn btn-primary btn-sm bc-sum-run" data-key="${BC.esc(r.key)}">${res && res.ready ? 'Run again' : 'Run'}</button>
                                    ${res && res.ready ? `<button type="button" class="btn btn-outline-primary btn-sm bc-sum-view" data-key="${BC.esc(r.key)}">View</button>` : ''}
                                </div>
                                <button type="button" class="btn btn-link btn-sm p-0 text-success text-decoration-none bc-sum-xlsx" style="height:auto;" data-key="${BC.esc(r.key)}"><i class="fa fa-file-excel"></i> Excel</button>
                            </div>
                        </div>`;
                    }).join('')}
                </div>
            </div>`).join('');

        container.querySelectorAll('.bc-sum-run').forEach(b => b.addEventListener('click', () => runSummaryReport(b.getAttribute('data-key'))));
        container.querySelectorAll('.bc-sum-view').forEach(b => b.addEventListener('click', () => openSummaryModal(b.getAttribute('data-key'))));
        container.querySelectorAll('.bc-sum-xlsx').forEach(b => b.addEventListener('click', function () {
            if (!updateSumBasis()) return;
            const key = this.getAttribute('data-key');
            BC.downloadExcel('/BeneficiaryConsole/Api/Reports/SummaryExport', getSummaryFilterPayload(key), `${key}.xlsx`, this);
        }));
    }

    function getSummaryFilterPayload(key) {
        return {
            reportKey: key,
            financialYear: sumFy.value ? parseInt(sumFy.value, 10) : null,
            fromDate: sumFrom.value.trim() || null,
            toDate: sumTo.value.trim() || null,
            membership: sumMem.value,
            districts: msSumDist ? msSumDist.getValues() : []
        };
    }

    async function runSummaryReport(key, jobId) {
        if (!updateSumBasis()) return;
        if (state.summaryPollers[key]) { clearTimeout(state.summaryPollers[key]); delete state.summaryPollers[key]; }

        state.summaryResults[key] = { ready: false };
        renderSummaryCatalogue();

        try {
            const res = await BC.fetchJson('/BeneficiaryConsole/Api/Reports/SummaryRun', {
                method: 'POST',
                body: JSON.stringify({ request: getSummaryFilterPayload(key), jobId: jobId || null })
            });
            state.summaryResults[key] = res;
            renderSummaryCatalogue();
            if (!res.ready) {
                state.summaryPollers[key] = setTimeout(() => runSummaryReport(key, res.jobId), 4000);
            } else {
                openSummaryModal(key);
            }
        } catch (err) {
            state.summaryResults[key] = { error: err.message };
            renderSummaryCatalogue();
        }
    }

    function openSummaryModal(key) {
        const res = state.summaryResults[key];
        if (!res || !res.ready) return;
        state.activeModalKey = key;
        state.modalPage = 1;
        document.getElementById('bcSumModalTitle').textContent = res.title;
        document.getElementById('bcSumModalMeta').textContent = `${res.periodBasis} · ${res.rows.length} row(s) · Generated ${res.generatedAtIst}`;
        document.getElementById('bcSumModalFoot').textContent = res.footnote || '';
        document.getElementById('bcSumModalHead').innerHTML = `<tr>${res.columns.map(c => `<th>${BC.esc(c)}</th>`).join('')}</tr>`;
        renderSummaryModalPage();
        BC.showModal('bcSummaryModal');
    }

    function renderSummaryModalPage() {
        const res = state.summaryResults[state.activeModalKey];
        if (!res) return;
        const ps = 50;
        const rows = res.rows || [];
        const slice = rows.slice((state.modalPage - 1) * ps, state.modalPage * ps);
        document.getElementById('bcSumModalBody').innerHTML = slice.length === 0
            ? `<tr><td colspan="${res.columns.length}" class="text-center py-4 text-muted">No data found for the selected period.</td></tr>`
            : slice.map(r => `<tr>${r.map(c => `<td>${BC.esc(c)}</td>`).join('')}</tr>`).join('');
        BC.renderPager(document.getElementById('bcSumModalPager'), { tableKey: 'sum_modal', totalCount: rows.length, page: state.modalPage, pageSize: ps }, pg => {
            state.modalPage = pg;
            renderSummaryModalPage();
        });
    }

    // Local body cascade handlers
    async function onDetailDistrictChange() {
        const dists = msDetDist.getValues().filter(v => v !== 'WITHOUT_DISTRICT');
        const areaSel = document.getElementById('bcDetArea');
        areaSel.value = '';
        areaSel.disabled = dists.length === 0;
        document.getElementById('bcDetUrbanTypeWrap').classList.add('d-none');
        document.getElementById('bcDetUrbanWrap').classList.add('d-none');
        document.getElementById('bcDetBlockWrap').classList.add('d-none');
        document.getElementById('bcDetVpWrap').classList.add('d-none');
        msDetBlock.clear(); msDetVp.clear(); msDetUrban.clear();
        if (dists.length > 0) {
            const c = await BC.fetchJson(`/BeneficiaryConsole/Api/LocalBodyCascade?districts=${encodeURIComponent(dists.join(','))}`);
            areaSel.innerHTML = '<option value="">Any area</option>' + (c.areas || []).map(a => `<option value="${BC.esc(a.value)}">${BC.esc(a.label)}</option>`).join('');
        }
    }

    document.getElementById('bcDetArea').addEventListener('change', async function () {
        const area = this.value;
        const dists = msDetDist.getValues().filter(v => v !== 'WITHOUT_DISTRICT');
        document.getElementById('bcDetUrbanTypeWrap').classList.toggle('d-none', area !== 'Urban');
        document.getElementById('bcDetUrbanWrap').classList.toggle('d-none', area !== 'Urban');
        document.getElementById('bcDetBlockWrap').classList.toggle('d-none', area !== 'Rural');
        document.getElementById('bcDetVpWrap').classList.add('d-none');
        msDetBlock.clear(); msDetVp.clear(); msDetUrban.clear();
        if (!area) return;

        const c = await BC.fetchJson(`/BeneficiaryConsole/Api/LocalBodyCascade?districts=${encodeURIComponent(dists.join(','))}&area=${encodeURIComponent(area)}`);
        if (area === 'Rural') {
            msDetBlock.setOptions(c.blocks || []);
        } else {
            document.getElementById('bcDetUrbanType').innerHTML = '<option value="">Any type</option>' + (c.urbanTypes || []).map(t => `<option value="${BC.esc(t.value)}">${BC.esc(t.label)}</option>`).join('');
            msDetUrban.setOptions(c.urbanBodies || []);
        }
    });

    async function onBlockChange() {
        const blocks = msDetBlock.getValues();
        document.getElementById('bcDetVpWrap').classList.toggle('d-none', blocks.length === 0);
        if (blocks.length === 0) { msDetVp.clear(); return; }
        const dists = msDetDist.getValues().filter(v => v !== 'WITHOUT_DISTRICT');
        const c = await BC.fetchJson(`/BeneficiaryConsole/Api/LocalBodyCascade?districts=${encodeURIComponent(dists.join(','))}&area=Rural&blockIds=${encodeURIComponent(blocks.join(','))}`);
        msDetVp.setOptions(c.villagePanchayats || []);
    }

    function getDetailPayload(forExport) {
        return {
            reportKind: state.activeTab === 'scheme' ? 'schemes' : 'members',
            districts: msDetDist ? msDetDist.getValues() : [],
            localBodyArea: document.getElementById('bcDetArea').value || null,
            urbanBodyType: document.getElementById('bcDetUrbanType').value || null,
            blockIds: msDetBlock ? msDetBlock.getValues().map(Number) : [],
            villagePanchayatIds: msDetVp ? msDetVp.getValues().map(Number) : [],
            urbanBodyIds: msDetUrban ? msDetUrban.getValues().map(Number) : [],
            schemeIds: msDetScheme ? msDetScheme.getValues().map(Number) : [],
            applicationStatuses: msDetStatus ? msDetStatus.getValues() : [],
            duplicateFilter: document.getElementById('bcDetDup').value,
            missingFilter: document.getElementById('bcDetMissing').value,
            financialYears: msDetFy ? msDetFy.getValues().map(Number) : [],
            fromDate: detFrom.value.trim() || null,
            toDate: detTo.value.trim() || null,
            sortColumn: state.detailSortCol,
            sortDirection: state.detailSortDir,
            page: forExport ? 1 : state.detailPage,
            pageSize: state.detailPageSize
        };
    }

    async function loadDetailReport(pageOverride) {
        if (pageOverride) state.detailPage = pageOverride;
        const check = BC.validateDateRange(detFrom.value, detTo.value);
        const errEl = document.getElementById('bcDetDateErr');
        if (!check.ok) {
            errEl.textContent = `${check.error} Correct the date to see the report.`;
            return;
        }
        errEl.textContent = '';

        const body = document.getElementById('bcDetBody');
        body.innerHTML = '<tr><td colspan="12"><div class="bc-skeleton"></div></td></tr>';
        try {
            const data = await BC.fetchJson('/BeneficiaryConsole/Api/Reports/Detail', {
                method: 'POST',
                body: JSON.stringify(getDetailPayload(false))
            });
            renderDetailTable(data);
        } catch (err) {
            document.getElementById('bcDetCountLine').textContent = err.message;
            body.innerHTML = '';
        }
    }

    function renderDetailTable(data) {
        const head = document.getElementById('bcDetHead');
        const body = document.getElementById('bcDetBody');
        const isScheme = state.activeTab === 'scheme';
        document.getElementById('bcDetCountLine').textContent = `${(data.totalCount || 0).toLocaleString()} record(s) match`;

        if (isScheme) {
            head.innerHTML = '<tr><th>View</th><th>Application No.</th><th>Scheme</th><th>Status</th><th>Beneficiary</th><th>Mobile</th><th>Aadhaar</th><th>District</th><th>Cost</th><th>Created</th></tr>';
            const items = data.items || [];
            body.innerHTML = items.length === 0
                ? '<tr><td colspan="10" class="text-center py-4 text-muted">No rows match these filters.</td></tr>'
                : items.map(r => `<tr>
                    <td><a class="btn btn-sm btn-outline-primary bc-view-btn" href="/BeneficiaryConsole/Profile/${r.masterId}?from=/BeneficiaryConsole/Reports?tab=scheme&fromLabel=Reports"><i class="fa fa-eye"></i></a></td>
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
        } else {
            head.innerHTML = `<tr><th>View</th><th>App No.</th><th>Beneficiary</th><th>Mobile</th><th>Aadhaar</th><th>District</th><th>Status</th><th>Caste</th><th>Local Body</th><th>${BC.esc(data.localBodyHeading || 'Name of Local Body')}</th><th>Created</th></tr>`;
            const items = data.items || [];
            body.innerHTML = items.length === 0
                ? '<tr><td colspan="11" class="text-center py-4 text-muted">No rows match these filters.</td></tr>'
                : items.map(r => `<tr>
                    <td><a class="btn btn-sm btn-outline-primary bc-view-btn" href="/BeneficiaryConsole/Profile/${r.latestMasterId}?from=/BeneficiaryConsole/Reports?tab=member&fromLabel=Reports"><i class="fa fa-eye"></i></a></td>
                    <td class="bc-mono">${BC.esc(r.applicationNumber)}</td>
                    <td><strong>${BC.esc(r.memberName)}</strong> ${r.isDuplicate ? `<button type="button" class="bc-badge bc-badge-dup ms-1 bc-dup-trigger" data-id="${r.latestMasterId}">Duplicate</button>` : ''}</td>
                    <td class="bc-mono">${BC.esc(r.mobile)}</td>
                    <td class="bc-mono">${BC.esc(r.aadhaar)}</td>
                    <td>${BC.esc(r.district)}</td>
                    <td>${BC.statusChipHtml(r.applicationStatus)}</td>
                    <td>${BC.esc(r.caste)}</td>
                    <td>${BC.esc(r.localBodyArea)}</td>
                    <td>${BC.esc(r.localBodyName)}</td>
                    <td>${BC.esc(r.createdDateDisplay)}</td>
                </tr>`).join('');
            body.querySelectorAll('.bc-dup-trigger').forEach(btn => btn.addEventListener('click', () => BC.openDuplicatePanel(btn.getAttribute('data-id'))));
        }

        BC.renderPager(document.getElementById('bcDetPager'), {
            tableKey: 'report_detail',
            totalCount: data.totalCount,
            page: data.page,
            pageSize: data.pageSize
        }, (pg, sz) => { state.detailPage = pg; state.detailPageSize = sz; loadDetailReport(); });
    }

    function switchTab(tab) {
        state.activeTab = tab;
        document.querySelectorAll('#bcReportTabs a').forEach(a => a.classList.toggle('active', a.getAttribute('data-tab') === tab));
        document.getElementById('bcTabSummary').classList.toggle('d-none', tab !== 'summary');
        document.getElementById('bcTabDetail').classList.toggle('d-none', tab === 'summary');
        document.getElementById('bcDetSchemeWrap').classList.toggle('d-none', tab !== 'scheme');
        document.querySelectorAll('.member-only-filter').forEach(el => el.classList.toggle('d-none', tab !== 'member'));

        if (state.detailRefreshTimer) { clearInterval(state.detailRefreshTimer); state.detailRefreshTimer = null; }
        if (tab !== 'summary') {
            loadDetailReport(1);
            // CRM-06: refresh every 60s while visible
            state.detailRefreshTimer = setInterval(() => loadDetailReport(), 60000);
        }
    }

    document.querySelectorAll('#bcReportTabs a').forEach(a => {
        a.addEventListener('click', e => {
            e.preventDefault();
            const t = a.getAttribute('data-tab');
            history.replaceState(null, '', `?tab=${t}`);
            switchTab(t);
        });
    });

    sumFy.addEventListener('change', () => {
        const hasFy = Boolean(sumFy.value);
        if (hasFy) { sumFrom.value = ''; sumTo.value = ''; }
        sumFrom.disabled = hasFy; sumTo.disabled = hasFy;
        updateSumBasis();
    });
    [sumFrom, sumTo].forEach(el => el.addEventListener('input', () => {
        if (sumFrom.value.trim() || sumTo.value.trim()) sumFy.value = '';
        updateSumBasis();
    }));
    document.querySelectorAll('#bcSumQuick button').forEach(b => b.addEventListener('click', function () {
        const days = parseInt(this.getAttribute('data-days'), 10);
        const today = new Date();
        const from = new Date(today.getFullYear(), today.getMonth(), today.getDate() - days);
        sumFy.value = '';
        sumFrom.disabled = false; sumTo.disabled = false;
        sumFrom.value = fmtDdMmYyyy(from);
        sumTo.value = fmtDdMmYyyy(today);
        updateSumBasis();
    }));
    document.getElementById('bcSumClearBtn').addEventListener('click', () => {
        sumFy.value = ''; sumFrom.value = ''; sumTo.value = '';
        sumFrom.disabled = false; sumTo.disabled = false;
        sumMem.value = 'active';
        msSumDist.clear();
        updateSumBasis();
    });
    document.getElementById('bcSumModalExport').addEventListener('click', function () {
        if (!state.activeModalKey) return;
        BC.downloadExcel('/BeneficiaryConsole/Api/Reports/SummaryExport', getSummaryFilterPayload(state.activeModalKey), `${state.activeModalKey}.xlsx`, this);
    });

    document.getElementById('bcDetSearchBtn').addEventListener('click', () => loadDetailReport(1));
    document.getElementById('bcDetResetBtn').addEventListener('click', () => {
        msDetDist.clear(); msDetScheme.clear(); msDetStatus.clear(); msDetFy.clear();
        msDetBlock.clear(); msDetVp.clear(); msDetUrban.clear();
        detFrom.value = ''; detTo.value = '';
        document.getElementById('bcDetDup').value = 'all';
        document.getElementById('bcDetMissing').value = 'any';
        onDetailDistrictChange();
        loadDetailReport(1);
    });
    document.getElementById('bcDetExportBtn').addEventListener('click', function () {
        const name = state.activeTab === 'scheme' ? 'scheme-details.xlsx' : 'member-details.xlsx';
        BC.downloadExcel('/BeneficiaryConsole/Api/Reports/DetailExport', getDetailPayload(true), name, this);
    });

    document.getElementById('bcSumModalXClose').addEventListener('click', () => BC.hideModal('bcSummaryModal'));
    document.getElementById('bcSumModalCloseBtn').addEventListener('click', () => BC.hideModal('bcSummaryModal'));

    initLookups().then(() => switchTab(state.activeTab));
})();
