(function () {
    const BC = window.BeneficiaryConsole;
    const root = document.getElementById('bcProfileRoot');
    const masterId = root.getAttribute('data-master-id');
    const loadEl = document.getElementById('bcProfileLoading');
    const errEl = document.getElementById('bcProfileError');
    const contentEl = document.getElementById('bcProfileContent');
    let loadedProfile = null;

    function renderCard(title, rows, emptyText) {
        const inner = (rows && rows.length > 0)
            ? rows.map(r => `<div class="bc-kv-row"><span class="bc-kv-label">${BC.esc(r.label)}</span><span class="bc-kv-val">${BC.esc(r.value)}</span></div>`).join('')
            : `<div class="small text-muted">${BC.esc(emptyText)}</div>`;
        return `<div class="bc-card mb-0"><h6 class="fw-bold mb-2">${BC.esc(title)}</h6>${inner}</div>`;
    }

    function renderDocumentsCard(docs, totalCount) {
        const shown = (docs || []).slice(0, 12);
        const countBadge = totalCount > 12 ? `12 of ${totalCount}` : String(totalCount);
        const body = shown.length === 0
            ? '<div class="small text-muted">No documents are uploaded against this record.</div>'
            : shown.map(d => `<div class="bc-kv-row align-items-center">
                <div>
                    <div>${BC.esc(d.documentName)} ${d.isRequired ? '<span class="bc-badge bc-badge-blue">Required</span>' : ''}</div>
                    <div class="small text-muted">${BC.esc(d.originalFileName || 'No file name')}</div>
                </div>
                <div class="btn-group btn-group-sm">
                    ${d.canOpen
                        ? `<a class="btn btn-outline-primary" target="_blank" href="/BeneficiaryConsole/Document?masterId=${d.masterId}&docId=${d.docId}&download=false">View</a>
                           <a class="btn btn-outline-secondary" href="/BeneficiaryConsole/Document?masterId=${d.masterId}&docId=${d.docId}&download=true">Download</a>`
                        : '<span class="small text-muted">File unavailable</span>'}
                </div>
            </div>`).join('');
        return `<div class="bc-card mb-0"><h6 class="fw-bold mb-2">Document details <span class="bc-badge bc-badge-gray">${BC.esc(countBadge)}</span></h6>${body}</div>`;
    }

    async function load() {
        const stop = BC.startLoadingMessage(document.getElementById('bcProfileLoadText'));
        try {
            const p = await BC.fetchJson(`/BeneficiaryConsole/Api/Profile/${masterId}`);
            loadedProfile = p;

            document.getElementById('bcProfName').textContent = p.memberName;
            document.getElementById('bcProfDistrict').textContent = p.district;
            document.getElementById('bcProfCode').textContent = p.primaryCode;
            document.getElementById('bcProfStatusPill').innerHTML = BC.statusChipHtml(p.isActive ? 'Active' : 'Inactive', p.isActive ? 'active' : 'inactive');

            const avatar = document.getElementById('bcAvatarBox');
            if (p.hasPhoto) {
                avatar.innerHTML = `<img src="/BeneficiaryConsole/Photo/${p.masterId}" alt="Photo" style="width:100%;height:100%;object-fit:cover;" onerror="this.remove();"/>`;
            } else {
                avatar.textContent = p.initials || 'B';
            }

            document.getElementById('bcSummaryCards').innerHTML = [
                renderCard('Member details', p.memberDetails, 'Nothing is recorded against this beneficiary.'),
                renderCard('Application status', p.applicationStatusCard, 'No status recorded.'),
                renderCard('Address details', p.addressDetails, 'No address details recorded.'),
                renderCard('Bank details', p.bankDetails, 'No bank account recorded.'),
                renderDocumentsCard(p.documents, p.totalDocumentCount || 0),
                renderCard('Records & IDs', p.recordsAndIds, 'No IDs recorded.'),
                renderCard('Approved by', p.approvedBy, 'No approval move recorded yet.')
            ].join('');

            const apps = p.applications || [];
            document.getElementById('bcAppliedCountBadge').textContent = String(apps.length);
            const chipsContainer = document.getElementById('bcAppliedChips');
            function renderChips(showAll) {
                if (apps.length === 0) {
                    chipsContainer.innerHTML = '<span class="text-muted small">No application has been filed by this beneficiary.</span>';
                    return;
                }
                const visible = showAll ? apps : apps.slice(0, 12);
                chipsContainer.innerHTML = visible.map(a =>
                    `<span title="${BC.esc(a.applicationNumber)} | ${BC.esc(a.statusName)}">${BC.statusChipHtml(`${a.schemeName} (${a.statusName})`, a.statusBucket || a.statusCode)}</span>`
                ).join('') + (apps.length > 12
                    ? `<button type="button" class="btn btn-link btn-sm p-0 ms-1" style="height:auto;" id="bcToggleAllChips">${showAll ? 'Show fewer' : `Show all (${apps.length})`}</button>`
                    : '');
                const toggleBtn = document.getElementById('bcToggleAllChips');
                if (toggleBtn) toggleBtn.addEventListener('click', () => renderChips(!showAll));
            }
            renderChips(false);

            document.getElementById('bcAppsTableWrap').innerHTML = apps.length === 0 ? '' : `
                <div class="bc-table-wrap"><table class="bc-table">
                    <thead><tr><th>Scheme</th><th>Application No.</th><th>Stage</th><th>Cost</th><th>Submitted</th><th>Approval history</th></tr></thead>
                    <tbody>${apps.map(a => `<tr>
                        <td><strong>${BC.esc(a.schemeName)}</strong>${a.schemeNameTa ? `<div class="small text-muted">${BC.esc(a.schemeNameTa)}</div>` : ''}</td>
                        <td class="bc-mono">${BC.esc(a.applicationNumber)} ${a.isDraft ? '<span class="bc-badge bc-badge-gray">Draft</span>' : ''}</td>
                        <td>${BC.statusChipHtml(a.statusName, a.statusBucket || a.statusCode)}</td>
                        <td>${BC.esc(a.schemeCostDisplay)}</td>
                        <td>${BC.esc(a.submittedDisplay)}</td>
                        <td class="small">${(a.approvalHistory || []).length === 0
                            ? '<span class="text-muted">No move recorded</span>'
                            : a.approvalHistory.map(h => `<div>#${h.sequence} ${BC.esc(h.fromStatus)} &rarr; ${BC.esc(h.toStatus)} (${BC.esc(h.dateDisplay)}) ${h.isBulk ? '<span class="bc-badge bc-badge-blue">bulk</span>' : ''}</div>`).join('')}
                        </td>
                    </tr>`).join('')}</tbody>
                </table></div>`;

            const elig = p.eligibleSchemes || [];
            document.getElementById('bcEligibleList').innerHTML = elig.length === 0
                ? '<div class="small text-muted">No scheme in the catalogue matches this beneficiary\u2019s record. Each scheme below says why.</div>'
                : elig.map(s => `<div class="border rounded p-2 mb-2 d-flex justify-content-between align-items-center">
                    <div>
                        <strong>${BC.esc(s.schemeName)}</strong> <span class="bc-badge bc-badge-green ms-1">Eligible</span>
                        <div class="small text-muted">${BC.esc(s.groupName)} &middot; Age: ${BC.esc(s.ageRange)}</div>
                    </div>
                    <a class="btn btn-sm btn-outline-primary" href="/BeneficiaryConsole/SchemeDetail/${s.schemeId}">View scheme</a>
                </div>`).join('');

            const other = p.otherSchemes || [];
            document.getElementById('bcOtherList').innerHTML = other.length === 0
                ? '<div class="small text-muted">Every scheme in the catalogue already matches.</div>'
                : other.map(s => `<div class="border rounded p-2 mb-2">
                    <div class="d-flex justify-content-between">
                        <strong>${BC.esc(s.schemeName)}</strong>
                        ${!s.hasRule ? '<span class="bc-badge bc-badge-gray">No rule</span>' : '<span class="bc-badge bc-badge-amber">Not eligible</span>'}
                    </div>
                    <div class="small text-muted">${BC.esc(s.failureReason)}</div>
                </div>`).join('');

            contentEl.classList.remove('d-none');
        } catch (err) {
            errEl.textContent = err.message;
            errEl.classList.remove('d-none');
        } finally {
            stop();
            loadEl.classList.add('d-none');
        }
    }

    document.getElementById('bcOtherToggle').addEventListener('click', () => {
        const list = document.getElementById('bcOtherList');
        const hidden = list.classList.toggle('d-none');
        document.getElementById('bcOtherArrow').textContent = hidden ? 'Show' : 'Hide';
    });

    document.getElementById('bcProfExportBtn').addEventListener('click', () => {
        if (!loadedProfile) return;
        const p = loadedProfile;
        const rows = [];
        const pushRows = (sec, list) => (list || []).forEach(f => rows.push([sec, f.label, f.value]));
        pushRows('Member details', p.memberDetails);
        pushRows('Application status', p.applicationStatusCard);
        pushRows('Address details', p.addressDetails);
        pushRows('Bank details', p.bankDetails);
        pushRows('Records & IDs', p.recordsAndIds);
        pushRows('Approved by', p.approvedBy);
        (p.applications || []).forEach(a => rows.push(['Applications', a.schemeName, `${a.applicationNumber} | ${a.statusName} | ${a.schemeCostDisplay}`]));
        (p.documents || []).forEach(d => rows.push(['Documents', d.documentName, d.originalFileName || 'Uploaded']));
        const safeName = (p.memberName || 'beneficiary').replace(/[^a-zA-Z0-9_-]/g, '_');
        BC.downloadExcel('/BeneficiaryConsole/Api/Export', {
            title: `Beneficiary Profile - ${p.memberName}`,
            fileName: `member-${safeName}.xlsx`,
            columns: ['Section', 'Field', 'Value'],
            rows: rows,
            notes: [`Primary Application: ${p.primaryCode}`, `District: ${p.district}`]
        }, `member-${safeName}.xlsx`, document.getElementById('bcProfExportBtn'));
    });

    load();
})();
