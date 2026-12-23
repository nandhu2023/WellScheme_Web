(function () {
    const BC = window.BeneficiaryConsole;
    const bodyEl = document.getElementById('bcSchedBody');
    const alertEl = document.getElementById('bcSchedAlert');
    const modalErrEl = document.getElementById('bcSchedModalErr');

    let schedules = [];
    let lookups = { roles: [], officers: [], summaryReports: [], districts: [], schemes: [], applicationStatuses: [] };
    let msDistricts, msStatuses, msSchemes, msRoles, msUsers;

    function showBanner(msg, type) {
        alertEl.className = `alert alert-${type || 'info'} small mb-3`;
        alertEl.textContent = msg;
        alertEl.classList.remove('d-none');
    }

    function initControls() {
        msDistricts = BC.createMultiSelect(document.getElementById('bcSchedDistricts'), { defaultLabel: 'All districts' });
        msStatuses = BC.createMultiSelect(document.getElementById('bcSchedStatuses'), { defaultLabel: 'Any status' });
        msSchemes = BC.createMultiSelect(document.getElementById('bcSchedSchemes'), { defaultLabel: 'All schemes' });
        msRoles = BC.createMultiSelect(document.getElementById('bcSchedRoles'), { defaultLabel: 'Select roles' });
        msUsers = BC.createMultiSelect(document.getElementById('bcSchedUsers'), { defaultLabel: 'Select officers' });
    }

    function syncVisibility() {
        const kind = document.getElementById('bcSchedKind').value;
        document.getElementById('bcSchedSummaryWrap').classList.toggle('d-none', kind !== 'summary');
        document.getElementById('bcSchedSchemeWrap').classList.toggle('d-none', kind !== 'scheme_detail');
        document.getElementById('bcSchedStatusWrap').classList.toggle('d-none', kind === 'summary');
        document.getElementById('bcSchedDupWrap').classList.toggle('d-none', kind !== 'member_detail');
        document.getElementById('bcSchedMissingWrap').classList.toggle('d-none', kind !== 'member_detail');
        document.getElementById('bcSchedMembershipWrap').classList.toggle('d-none', kind !== 'summary');

        const freq = document.getElementById('bcSchedFreq').value;
        document.getElementById('bcSchedDowWrap').classList.toggle('d-none', freq !== 'Weekly');
        document.getElementById('bcSchedDomWrap').classList.toggle('d-none', freq !== 'Monthly');
        document.getElementById('bcSchedTimeWrap').classList.toggle('d-none', freq === 'IntervalMinutes');
        document.getElementById('bcSchedIntWrap').classList.toggle('d-none', freq !== 'IntervalMinutes');

        const recMode = document.getElementById('bcSchedRecMode').value;
        document.getElementById('bcSchedRolesWrap').classList.toggle('d-none', recMode !== 'ByRole');
        document.getElementById('bcSchedUsersWrap').classList.toggle('d-none', recMode !== 'SpecificUsers');
    }

    function populateLookups() {
        msDistricts.setOptions(lookups.districts || []);
        msStatuses.setOptions(lookups.applicationStatuses || []);
        msSchemes.setOptions(lookups.schemes || []);
        msRoles.setOptions((lookups.roles || []).map(r => ({
            value: String(r.roleId),
            label: `${r.roleName} (${r.activeOfficerCount} email)`
        })));
        msUsers.setOptions((lookups.officers || []).map(o => ({
            value: String(o.userId),
            label: `${o.fullName} · ${o.roleName} (${o.email})`
        })));

        const sumSel = document.getElementById('bcSchedSummaryKey');
        sumSel.innerHTML = (lookups.summaryReports || []).map(s =>
            `<option value="${BC.esc(s.key)}">${BC.esc(s.group)} — ${BC.esc(s.title)}</option>`
        ).join('');
    }

    async function loadAll() {
        try {
            const data = await BC.fetchJson('/ReportSchedule/Api/List');
            schedules = data.schedules || [];
            lookups = data.lookups || lookups;
            populateLookups();
            renderTable();
        } catch (err) {
            bodyEl.innerHTML = `<tr><td colspan="8" class="text-danger">${BC.esc(err.message)}</td></tr>`;
        }
    }

    function statusChip(status) {
        const s = (status || '').toLowerCase();
        if (s === 'success' || s === 'sent') return BC.statusChipHtml(status, 'approved');
        if (s === 'failed' || s === 'partialfailure') return BC.statusChipHtml(status, 'rejected');
        if (s === 'running') return BC.statusChipHtml(status, 'pending');
        return BC.statusChipHtml(status || 'Pending', 'pending');
    }

    function renderTable() {
        if (schedules.length === 0) {
            bodyEl.innerHTML = '<tr><td colspan="8" class="text-center py-4 text-muted">No scheduled reports configured yet. Click <strong>New Schedule</strong> to create one.</td></tr>';
            return;
        }

        bodyEl.innerHTML = schedules.map(s => `<tr>
            <td>
                <strong>${BC.esc(s.name)}</strong>
                ${s.lastMessage ? `<div class="small text-muted">${BC.esc(s.lastMessage)}</div>` : ''}
            </td>
            <td>${BC.esc(s.reportDisplay)}</td>
            <td>${BC.esc(s.cadenceDisplay)}</td>
            <td class="small">${BC.esc(s.recipientSummary)}</td>
            <td class="small">${BC.esc(s.nextRunIstDisplay)}</td>
            <td>
                ${statusChip(s.lastStatus)}
                <div class="small text-muted mt-1">${BC.esc(s.lastRunIstDisplay)}</div>
            </td>
            <td>
                <input type="checkbox" class="bc-sched-toggle" data-id="${s.id}" ${s.isEnabled ? 'checked' : ''} />
            </td>
            <td>
                <div class="btn-group btn-group-sm">
                    <button type="button" class="btn btn-outline-primary bc-run-now" data-id="${s.id}" title="Send report emails now"><i class="fa fa-play"></i> Run Now</button>
                    <button type="button" class="btn btn-outline-secondary bc-view-logs" data-id="${s.id}" title="Delivery logs"><i class="fa fa-history"></i> Logs</button>
                    <button type="button" class="btn btn-outline-secondary bc-edit-sched" data-id="${s.id}" title="Edit"><i class="fa fa-edit"></i></button>
                    <button type="button" class="btn btn-outline-danger bc-del-sched" data-id="${s.id}" title="Delete"><i class="fa fa-trash"></i></button>
                </div>
            </td>
        </tr>`).join('');

        bodyEl.querySelectorAll('.bc-sched-toggle').forEach(cb => {
            cb.addEventListener('change', async function () {
                const id = this.getAttribute('data-id');
                try {
                    await BC.fetchJson(`/ReportSchedule/Api/Toggle/${id}`, {
                        method: 'POST',
                        body: JSON.stringify({ isEnabled: this.checked })
                    });
                    await loadAll();
                } catch (err) {
                    showBanner(err.message, 'danger');
                    this.checked = !this.checked;
                }
            });
        });

        bodyEl.querySelectorAll('.bc-run-now').forEach(btn => {
            btn.addEventListener('click', async function () {
                const id = this.getAttribute('data-id');
                const orig = this.innerHTML;
                this.disabled = true;
                this.innerHTML = '<i class="fa fa-spinner fa-spin"></i> Sending...';
                try {
                    const res = await BC.fetchJson(`/ReportSchedule/Api/RunNow/${id}`, { method: 'POST' });
                    showBanner(`Manual run finished: ${res.summary}`, res.ok ? 'success' : 'warning');
                    await loadAll();
                } catch (err) {
                    showBanner(err.message, 'danger');
                } finally {
                    this.disabled = false;
                    this.innerHTML = orig;
                }
            });
        });

        bodyEl.querySelectorAll('.bc-view-logs').forEach(btn => {
            btn.addEventListener('click', () => openLogs(btn.getAttribute('data-id')));
        });

        bodyEl.querySelectorAll('.bc-edit-sched').forEach(btn => {
            btn.addEventListener('click', () => openEditor(parseInt(btn.getAttribute('data-id'), 10)));
        });

        bodyEl.querySelectorAll('.bc-del-sched').forEach(btn => {
            btn.addEventListener('click', async function () {
                if (!confirm('Delete this scheduled report?')) return;
                const id = this.getAttribute('data-id');
                try {
                    await BC.fetchJson(`/ReportSchedule/Api/Delete/${id}`, { method: 'DELETE' });
                    showBanner('Schedule deleted.', 'info');
                    await loadAll();
                } catch (err) {
                    showBanner(err.message, 'danger');
                }
            });
        });
    }

    function openEditor(id) {
        modalErrEl.classList.add('d-none');
        const s = id ? schedules.find(x => x.id === id) : null;
        document.getElementById('bcSchedModalTitle').textContent = s ? 'Edit Report Schedule' : 'New Report Schedule';
        document.getElementById('bcSchedId').value = s ? String(s.id) : '0';
        document.getElementById('bcSchedName').value = s ? s.name : '';
        document.getElementById('bcSchedEnabled').checked = s ? s.isEnabled : true;
        document.getElementById('bcSchedKind').value = s ? s.reportKind : 'member_detail';
        if (s && s.summaryReportKey) document.getElementById('bcSchedSummaryKey').value = s.summaryReportKey;
        document.getElementById('bcSchedFormat').value = s ? s.attachmentFormat : 'Both';
        document.getElementById('bcSchedDateWindow').value = s ? s.dateWindowMode : 'all';

        const f = (s && s.filters) ? s.filters : {};
        msDistricts.setValues(f.districts || []);
        msStatuses.setValues(f.applicationStatuses || []);
        msSchemes.setValues((f.schemeIds || []).map(String));
        document.getElementById('bcSchedDup').value = f.duplicateFilter || 'all';
        document.getElementById('bcSchedMissing').value = f.missingFilter || 'any';
        document.getElementById('bcSchedMembership').value = f.membership || 'active';

        document.getElementById('bcSchedFreq').value = s ? s.frequency : 'Daily';
        document.getElementById('bcSchedTime').value = s ? (s.runTimeIst || '08:00') : '08:00';
        document.getElementById('bcSchedDow').value = s && s.dayOfWeek !== null && s.dayOfWeek !== undefined ? String(s.dayOfWeek) : '1';
        document.getElementById('bcSchedDom').value = s && s.dayOfMonth !== null && s.dayOfMonth !== undefined ? String(s.dayOfMonth) : '1';
        document.getElementById('bcSchedIntMin').value = s && s.intervalMinutes ? String(s.intervalMinutes) : '60';

        document.getElementById('bcSchedRecMode').value = s ? s.recipientMode : 'ByRole';
        msRoles.setValues((s ? s.roleIds : []).map(String));
        msUsers.setValues((s ? s.userIds : []).map(String));
        document.getElementById('bcSchedEmails').value = s ? (s.additionalEmailsCsv || '') : '';
        document.getElementById('bcSchedRespectScope').checked = s ? s.respectOfficerScope : true;
        document.getElementById('bcSchedSkipEmpty').checked = s ? s.skipIfEmpty : false;

        syncVisibility();
        BC.showModal('bcScheduleModal');
    }

    async function saveSchedule() {
        modalErrEl.classList.add('d-none');
        const payload = {
            id: parseInt(document.getElementById('bcSchedId').value, 10) || 0,
            name: document.getElementById('bcSchedName').value.trim(),
            isEnabled: document.getElementById('bcSchedEnabled').checked,
            reportKind: document.getElementById('bcSchedKind').value,
            summaryReportKey: document.getElementById('bcSchedSummaryKey').value,
            attachmentFormat: document.getElementById('bcSchedFormat').value,
            dateWindowMode: document.getElementById('bcSchedDateWindow').value,
            filters: {
                districts: msDistricts.getValues(),
                applicationStatuses: msStatuses.getValues(),
                schemeIds: msSchemes.getValues().map(Number),
                duplicateFilter: document.getElementById('bcSchedDup').value,
                missingFilter: document.getElementById('bcSchedMissing').value,
                membership: document.getElementById('bcSchedMembership').value
            },
            frequency: document.getElementById('bcSchedFreq').value,
            runTimeIst: document.getElementById('bcSchedTime').value || '08:00',
            dayOfWeek: parseInt(document.getElementById('bcSchedDow').value, 10),
            dayOfMonth: parseInt(document.getElementById('bcSchedDom').value, 10),
            intervalMinutes: parseInt(document.getElementById('bcSchedIntMin').value, 10) || 60,
            recipientMode: document.getElementById('bcSchedRecMode').value,
            roleIds: msRoles.getValues().map(Number),
            userIds: msUsers.getValues().map(Number),
            additionalEmailsCsv: document.getElementById('bcSchedEmails').value.trim(),
            respectOfficerScope: document.getElementById('bcSchedRespectScope').checked,
            skipIfEmpty: document.getElementById('bcSchedSkipEmpty').checked
        };

        if (!payload.name) {
            modalErrEl.textContent = 'Schedule Name is required.';
            modalErrEl.classList.remove('d-none');
            return;
        }

        const btn = document.getElementById('bcSchedSaveBtn');
        btn.disabled = true;
        try {
            await BC.fetchJson('/ReportSchedule/Api/Save', {
                method: 'POST',
                body: JSON.stringify(payload)
            });
            BC.hideModal('bcScheduleModal');
            showBanner('Report schedule saved successfully.', 'success');
            await loadAll();
        } catch (err) {
            modalErrEl.textContent = err.message;
            modalErrEl.classList.remove('d-none');
        } finally {
            btn.disabled = false;
        }
    }

    async function openLogs(id) {
        const s = schedules.find(x => x.id == id);
        document.getElementById('bcLogsTitle').textContent = `Delivery Logs — ${s ? s.name : id}`;
        const logsBody = document.getElementById('bcLogsBody');
        logsBody.innerHTML = '<tr><td colspan="7"><div class="bc-skeleton"></div></td></tr>';
        BC.showModal('bcScheduleLogsModal');

        try {
            const data = await BC.fetchJson(`/ReportSchedule/Api/Logs/${id}`);
            const logs = data.logs || [];
            logsBody.innerHTML = logs.length === 0
                ? '<tr><td colspan="7" class="text-center py-4 text-muted">No delivery attempts recorded yet.</td></tr>'
                : logs.map(l => `<tr>
                    <td class="small">${BC.esc(l.executedIstDisplay)}</td>
                    <td class="bc-mono small">${BC.esc(l.recipientEmail)}</td>
                    <td>${BC.esc(l.attachmentFormat)}</td>
                    <td class="small">${BC.esc(l.attachmentFileName || '\u2014')}</td>
                    <td>${l.rowCount.toLocaleString()}</td>
                    <td>${statusChip(l.status)}</td>
                    <td class="small text-danger">${BC.esc(l.errorMessage)}</td>
                </tr>`).join('');
        } catch (err) {
            logsBody.innerHTML = `<tr><td colspan="7" class="text-danger">${BC.esc(err.message)}</td></tr>`;
        }
    }

    initControls();
    document.getElementById('bcNewScheduleBtn').addEventListener('click', () => openEditor(0));
    document.getElementById('bcSchedKind').addEventListener('change', syncVisibility);
    document.getElementById('bcSchedFreq').addEventListener('change', syncVisibility);
    document.getElementById('bcSchedRecMode').addEventListener('change', syncVisibility);
    document.getElementById('bcSchedSaveBtn').addEventListener('click', saveSchedule);
    document.getElementById('bcSchedModalX').addEventListener('click', () => BC.hideModal('bcScheduleModal'));
    document.getElementById('bcSchedModalClose').addEventListener('click', () => BC.hideModal('bcScheduleModal'));
    document.getElementById('bcLogsX').addEventListener('click', () => BC.hideModal('bcScheduleLogsModal'));
    document.getElementById('bcLogsClose').addEventListener('click', () => BC.hideModal('bcScheduleLogsModal'));

    loadAll();
})();
