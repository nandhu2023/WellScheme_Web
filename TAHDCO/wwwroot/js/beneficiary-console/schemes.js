(function () {
    const BC = window.BeneficiaryConsole;
    const state = {
        ruleStatus: 'all',
        searchText: '',
        groupsData: [],
        pollTimer: null,
        applied: { groupCodes: [], financialYears: [], fromDate: '', toDate: '', genderIds: [], districts: [] }
    };

    const fromEl = document.getElementById('bcCatFrom');
    const toEl = document.getElementById('bcCatTo');
    const searchEl = document.getElementById('bcCatSearch');
    const searchNote = document.getElementById('bcCatSearchNote');
    const pendingNote = document.getElementById('bcCatPendingNote');
    const bodyEl = document.getElementById('bcCatBody');
    const tableWrap = document.getElementById('bcCatTableWrap');
    const pollNote = document.getElementById('bcCatPollNote');
    const dateErr = document.getElementById('bcCatDateErr');

    let msGroup, msFy, msGender, msDistrict;

    BC.wireDateInput(fromEl);
    BC.wireDateInput(toEl);

    function markPending() {
        pendingNote.classList.remove('d-none');
    }

    function fmtDateDdMmYyyy(d) {
        const dd = String(d.getDate()).padStart(2, '0');
        const mm = String(d.getMonth() + 1).padStart(2, '0');
        return `${dd}-${mm}-${d.getFullYear()}`;
    }

    function getDraftFilter() {
        return {
            groupCodes: msGroup ? msGroup.getValues() : [],
            financialYears: msFy ? msFy.getValues().map(Number) : [],
            fromDate: fromEl.value.trim(),
            toDate: toEl.value.trim(),
            genderIds: msGender ? msGender.getValues().map(Number) : [],
            districts: msDistrict ? msDistrict.getValues() : []
        };
    }

    function countActiveFilters(f) {
        let c = 0;
        if (f.groupCodes.length) c++;
        if (f.financialYears.length || f.fromDate || f.toDate) c++;
        if (f.genderIds.length) c++;
        if (f.districts.length) c++;
        return c;
    }

    async function initLookups() {
        msGroup = BC.createMultiSelect(document.getElementById('bcCatGroup'), { defaultLabel: 'All groups', onChange: markPending });
        msFy = BC.createMultiSelect(document.getElementById('bcCatFy'), {
            defaultLabel: 'Any year',
            onChange: vals => {
                const hasFy = vals.length > 0;
                if (hasFy) { fromEl.value = ''; toEl.value = ''; }
                fromEl.disabled = hasFy;
                toEl.disabled = hasFy;
                markPending();
            }
        });
        msGender = BC.createMultiSelect(document.getElementById('bcCatGender'), { defaultLabel: 'Any gender', onChange: markPending });
        msDistrict = BC.createMultiSelect(document.getElementById('bcCatDistrict'), { defaultLabel: 'All districts', onChange: markPending });

        try {
            const opts = await BC.fetchJson('/BeneficiaryConsole/Api/FilterOptions');
            msFy.setOptions(opts.financialYears || []);
            msGender.setOptions(opts.genders || []);
            msDistrict.setOptions(opts.districts || []);
        } catch (_) {}
    }

    async function loadCatalogue(jobId) {
        if (state.pollTimer) { clearTimeout(state.pollTimer); state.pollTimer = null; }
        const f = state.applied;
        document.getElementById('bcCatFilterCount').textContent = String(countActiveFilters(f));

        try {
            const resp = await BC.fetchJson('/BeneficiaryConsole/Api/Schemes/Catalogue', {
                method: 'POST',
                body: JSON.stringify({
                    filter: {
                        financialYears: f.financialYears,
                        fromDate: f.fromDate || null,
                        toDate: f.toDate || null,
                        genderIds: f.genderIds,
                        districts: f.districts
                    },
                    jobId: jobId || null
                })
            });

            document.getElementById('bcCatPeriodNote').textContent = resp.periodNote || '';
            if (!resp.ready) {
                tableWrap.classList.add('bc-stale');
                pollNote.textContent = resp.progressText || 'Counting the registry for these filters\u2026';
                state.pollTimer = setTimeout(() => loadCatalogue(resp.jobId), 4000);
                return;
            }

            tableWrap.classList.remove('bc-stale');
            pollNote.textContent = '';
            state.groupsData = resp.groups || [];
            const groupOpts = state.groupsData.map(g => ({ value: g.groupCode, label: g.groupName }));
            msGroup.setOptions(groupOpts, true);
            renderTable();
        } catch (err) {
            tableWrap.classList.remove('bc-stale');
            pollNote.textContent = err.message;
        }
    }

    function getFilteredRows() {
        const selectedGroups = state.applied.groupCodes || [];
        const words = (state.searchText || '').trim().toLowerCase().split(/\s+/).filter(Boolean);
        let cAll = 0, cAct = 0, cInact = 0, cNoRule = 0;

        const outGroups = [];
        for (const g of state.groupsData) {
            if (selectedGroups.length > 0 && !selectedGroups.includes(g.groupCode)) continue;
            const visibleSchemes = [];
            for (const s of (g.schemes || [])) {
                cAll++;
                if (s.ruleStatus === 'Active') cAct++;
                else if (s.ruleStatus === 'Inactive') cInact++;
                else cNoRule++;

                if (state.ruleStatus !== 'all' && s.ruleStatus !== state.ruleStatus) continue;
                if (words.length > 0) {
                    const hay = [
                        s.schemeName, s.schemeNameTa, g.groupName, s.ageRange, s.amountRange, s.ruleStatus,
                        s.appliedCount, s.approvedCount, s.fundReleasedAmount, s.paymentPendingCount, s.fundToBeReleasedAmount, s.eligibleCount
                    ].join(' ').toLowerCase().replace(/,/g, '');
                    if (!words.every(w => hay.includes(w.replace(/,/g, '')))) continue;
                }
                visibleSchemes.push(s);
            }
            if (visibleSchemes.length > 0) outGroups.push({ group: g, schemes: visibleSchemes });
        }

        document.getElementById('cntAll').textContent = String(cAll);
        document.getElementById('cntActive').textContent = String(cAct);
        document.getElementById('cntInactive').textContent = String(cInact);
        document.getElementById('cntNoRule').textContent = String(cNoRule);
        return outGroups;
    }

    function renderTable() {
        const groups = getFilteredRows();
        if (groups.length === 0) {
            bodyEl.innerHTML = '<tr><td colspan="10" class="text-center py-4 text-muted">No data found.</td></tr>';
            return;
        }

        let html = '';
        for (const entry of groups) {
            const g = entry.group;
            html += `<tr class="bc-group-row">
                <td colspan="10">
                    <strong>${BC.esc(g.groupName)}</strong>
                    ${g.groupNameTa ? `<span class="text-muted ms-2">${BC.esc(g.groupNameTa)}</span>` : ''}
                    <span class="bc-badge bc-badge-gray ms-2">${entry.schemes.length}</span>
                </td>
            </tr>`;

            for (const s of entry.schemes) {
                html += `<tr class="bc-scheme-row" data-id="${s.schemeId}" style="cursor:pointer;">
                    <td>
                        <a href="/BeneficiaryConsole/SchemeDetail/${s.schemeId}" class="fw-bold text-dark text-decoration-none">${BC.esc(s.schemeName)}</a>
                        ${s.schemeNameTa ? `<div class="small text-muted">${BC.esc(s.schemeNameTa)}</div>` : ''}
                    </td>
                    <td>${BC.esc(s.ageRange)}</td>
                    <td>
                        <span>${BC.esc(s.amountRange)}</span>
                        ${s.hasCommunityCost
                            ? `<button type="button" class="btn btn-link btn-sm p-0 ms-1 bc-comm-btn" style="height:auto;" data-id="${s.schemeId}">By community</button>`
                            : '<span class="small text-muted ms-1">(no community rate)</span>'}
                    </td>
                    <td>${s.appliedCount.toLocaleString()}</td>
                    <td>${s.approvedCount.toLocaleString()}</td>
                    <td>₹${Number(s.fundReleasedAmount).toLocaleString()} <div class="small"><a href="/BeneficiaryConsole/SchemeDetail/${s.schemeId}?stage=COMPLETED">${s.fundReleasedCount} application(s)</a></div></td>
                    <td>${s.paymentPendingCount.toLocaleString()}</td>
                    <td>₹${Number(s.fundToBeReleasedAmount).toLocaleString()} <div class="small text-muted">${s.pendingNoAmountCount > 0 ? `${s.pendingNoAmountCount} no amount yet` : ''}</div></td>
                    <td>${s.eligibleCount.toLocaleString()}</td>
                    <td>${BC.statusChipHtml(s.ruleStatus, s.ruleStatus === 'Active' ? 'approved' : (s.ruleStatus === 'Inactive' ? 'rejected' : ''))}</td>
                </tr>
                <tr class="d-none bc-comm-subrow" id="commRow_${s.schemeId}"><td colspan="10" class="bg-light p-3"></td></tr>`;
            }
        }
        bodyEl.innerHTML = html;

        bodyEl.querySelectorAll('.bc-comm-btn').forEach(btn => {
            btn.addEventListener('click', async function (e) {
                e.stopPropagation();
                const id = this.getAttribute('data-id');
                const subRow = document.getElementById(`commRow_${id}`);
                const isHidden = subRow.classList.toggle('d-none');
                if (isHidden) return;
                const td = subRow.querySelector('td');
                td.innerHTML = '<span class="small text-muted">Reading the community costs\u2026</span>';
                try {
                    const m = await BC.fetchJson(`/BeneficiaryConsole/Api/Schemes/${id}/CommunityCosts`);
                    if (!m.hasData) {
                        td.innerHTML = '<span class="small text-muted">No community-wise cost is configured for this scheme.</span>';
                        return;
                    }
                    td.innerHTML = `<div class="small fw-bold mb-2">Cost by community &middot; ${m.communities.length} communities ${m.usualRateLabel ? `&middot; ${BC.esc(m.usualRateLabel)}` : ''}</div>
                        <div class="bc-table-wrap"><table class="table table-sm table-bordered mb-0 bg-white">
                            <thead><tr>${m.communities.map(c => `<th>${BC.esc(c)}</th>`).join('')}</tr></thead>
                            <tbody><tr>${m.cells.map(c => `<td class="bc-matrix-cell ${c.differsFromUsual ? 'diff' : ''}">${BC.esc(c.displayValue)}</td>`).join('')}</tr></tbody>
                        </table></div>`;
                } catch (_) {
                    td.innerHTML = '<span class="small text-danger">The community costs could not be read just now.</span>';
                }
            });
        });

        bodyEl.querySelectorAll('.bc-scheme-row').forEach(row => {
            row.addEventListener('click', function (e) {
                if (e.target.closest('a,button')) return;
                window.location.href = `/BeneficiaryConsole/SchemeDetail/${this.getAttribute('data-id')}`;
            });
        });
    }

    // Bind UI events
    document.querySelectorAll('#bcCatStatusChips button').forEach(btn => {
        btn.addEventListener('click', function () {
            document.querySelectorAll('#bcCatStatusChips button').forEach(b => b.classList.remove('active'));
            this.classList.add('active');
            state.ruleStatus = this.getAttribute('data-rule');
            renderTable();
        });
    });

    searchEl.addEventListener('input', function () {
        // SC-03 character whitelist (letters including Tamil, digits, spaces, ()/-.,&'₹)
        const cleaned = this.value.replace(/[^\p{L}\p{M}\d\s()\/\-–.,&'₹]/gu, '');
        if (cleaned !== this.value) {
            this.value = cleaned;
            searchNote.textContent = "That character can't be used. Search with letters, numbers, spaces and ( ) / - . , & ' \u20B9 only.";
            searchNote.classList.remove('d-none');
        } else {
            searchNote.classList.add('d-none');
        }
        state.searchText = this.value;
        renderTable();
    });
    searchEl.addEventListener('keydown', e => e.stopPropagation());

    [fromEl, toEl].forEach(el => {
        el.addEventListener('input', () => {
            if (fromEl.value.trim() || toEl.value.trim()) msFy.clear();
            markPending();
        });
    });

    document.querySelectorAll('#bcCatQuickRanges button').forEach(btn => {
        btn.addEventListener('click', function () {
            const days = parseInt(this.getAttribute('data-days'), 10);
            const today = new Date();
            const from = new Date(today.getFullYear(), today.getMonth(), today.getDate() - days);
            msFy.clear();
            fromEl.disabled = false;
            toEl.disabled = false;
            fromEl.value = fmtDateDdMmYyyy(from);
            toEl.value = fmtDateDdMmYyyy(today);
            markPending();
        });
    });

    document.getElementById('bcCatApplyBtn').addEventListener('click', () => {
        const check = BC.validateDateRange(fromEl.value, toEl.value);
        if (!check.ok) {
            dateErr.textContent = `${check.error} Applied, the table shows no data.`;
            dateErr.classList.remove('d-none');
            bodyEl.innerHTML = '<tr><td colspan="10" class="text-center py-4 text-muted">No data found.</td></tr>';
            return;
        }
        dateErr.classList.add('d-none');
        state.applied = getDraftFilter();
        pendingNote.classList.add('d-none');
        loadCatalogue();
    });

    document.getElementById('bcCatClearBtn').addEventListener('click', () => {
        msGroup.clear(); msFy.clear(); msGender.clear(); msDistrict.clear();
        fromEl.value = ''; toEl.value = '';
        fromEl.disabled = false; toEl.disabled = false;
        dateErr.classList.add('d-none');
        pendingNote.classList.add('d-none');
        state.applied = getDraftFilter();
        loadCatalogue();
    });

    document.getElementById('bcCatExportBtn').addEventListener('click', () => {
        const groups = getFilteredRows();
        const cols = ['Group', 'Scheme', 'Age range', 'Amount', 'Applied', 'Approved', 'Fund released (₹)', 'Fund released apps', 'Payment pending', 'Fund to be released (₹)', 'Pending no amount yet', 'Eligible', 'Status'];
        const rows = [];
        groups.forEach(g => g.schemes.forEach(s => {
            rows.push([
                g.group.groupName, s.schemeName, s.ageRange, s.amountRange,
                String(s.appliedCount), String(s.approvedCount),
                String(s.fundReleasedAmount), String(s.fundReleasedCount),
                String(s.paymentPendingCount), String(s.fundToBeReleasedAmount),
                String(s.pendingNoAmountCount), String(s.eligibleCount), s.ruleStatus
            ]);
        }));
        BC.downloadExcel('/BeneficiaryConsole/Api/Export', {
            title: 'Scheme Catalogue',
            fileName: 'scheme-catalogue.xlsx',
            columns: cols,
            rows: rows,
            notes: [document.getElementById('bcCatPeriodNote').textContent]
        }, 'scheme-catalogue.xlsx', document.getElementById('bcCatExportBtn'));
    });

    initLookups().then(() => loadCatalogue());
})();
