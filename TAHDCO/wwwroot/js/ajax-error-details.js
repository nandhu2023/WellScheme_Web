// Shows the details of any failed jQuery AJAX request (500, 404, 403, ...) in a popup,
// instead of only a generic "Failed, please try again" message.
// The page's own error handling still runs; this popup is shown in addition to it.
// The server decides how much detail it returns (see ErrorController.HandleException):
// full exception text locally (Development) and for a Super Admin, an error ID for everyone else.
(function ($) {
    if (!$) { return; }

    function escapeHtml(s) {
        return String(s == null ? '' : s)
            .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;').replace(/'/g, '&#39;');
    }

    // Turns the response body into readable text.
    function responseDetails(xhr) {
        var text = xhr.responseText || '';
        var type = (xhr.getResponseHeader && xhr.getResponseHeader('Content-Type')) || '';
        if (!text) { return ''; }

        if (type.indexOf('json') >= 0) {
            try {
                var json = JSON.parse(text);
                return json.detail || json.details || json.message || json.title || JSON.stringify(json, null, 2);
            } catch (e) { /* not JSON after all */ }
        }
        if (type.indexOf('html') >= 0 || /^\s*</.test(text)) {
            var doc = new DOMParser().parseFromString(text, 'text/html');
            $(doc).find('script, style, head').remove();
            text = (doc.body ? doc.body.textContent : text) || '';
            text = text.replace(/[ \t]+/g, ' ').replace(/\s*\n\s*/g, '\n').trim();
        }
        // The Development error page appends the request headers (cookies included): leave them out.
        var headersAt = text.search(/\r?\nHEADERS\r?\n=+/);
        if (headersAt > 0) { text = text.substring(0, headersAt); }
        return text.trim().substring(0, 8000);
    }

    function show(title, summary, details) {
        if (window.Swal) {
            var html = '<div class="ajax-err-summary">' + escapeHtml(summary) + '</div>';
            if (details) {
                html += '<pre class="ajax-err-details">' + escapeHtml(details) + '</pre>' +
                        '<button type="button" class="ajax-err-copy">Copy details</button>';
            }
            Swal.fire({
                icon: 'error',
                title: title,
                html: html,
                width: details ? 900 : 500,
                confirmButtonText: 'Close',
                confirmButtonColor: (getComputedStyle(document.documentElement).getPropertyValue('--theme-primary') || '').trim() || '#063553',
                didOpen: function (popup) {
                    var btn = popup.querySelector('.ajax-err-copy');
                    if (!btn) { return; }
                    btn.addEventListener('click', function () {
                        var all = summary + '\n\n' + details;
                        if (navigator.clipboard) {
                            navigator.clipboard.writeText(all).then(function () { btn.textContent = 'Copied'; });
                        }
                    });
                }
            });
        } else {
            window.alert(title + '\n\n' + summary + (details ? '\n\n' + details.substring(0, 1500) : ''));
        }
    }

    $(document).ajaxError(function (event, xhr, settings, thrownError) {
        if (!xhr || xhr.statusText === 'abort') { return; }
        if (settings && settings.showErrorDetails === false) { return; }

        var method = ((settings && (settings.type || settings.method)) || 'GET').toUpperCase();
        var url = (settings && settings.url) || '';
        var summary = method + ' ' + url;
        var title;

        if (xhr.status === 0) {
            title = 'Server not reachable';
            show(title, summary, 'The request did not reach the server (network problem, or the server is stopped).');
            return;
        }
        if (xhr.status < 400) {
            // e.g. a response that could not be parsed as the expected type
            title = 'Unexpected response (' + xhr.status + ')';
            show(title, summary, (thrownError ? String(thrownError) + '\n\n' : '') + responseDetails(xhr));
            return;
        }

        title = 'Error ' + xhr.status + (xhr.statusText && xhr.statusText !== 'error' ? ' – ' + xhr.statusText : '');
        show(title, summary, responseDetails(xhr) || (thrownError ? String(thrownError) : 'No details were returned by the server.'));
    });

    // Popup styles (kept here so every layout gets them with the script)
    var css = '.ajax-err-summary{font-family:monospace;font-size:13px;color:#475569;word-break:break-all;margin-bottom:10px}' +
              '.ajax-err-details{text-align:left;font-size:12px;line-height:1.45;max-height:340px;overflow:auto;background:#0f172a;color:#e2e8f0;' +
              'padding:12px 14px;border-radius:6px;white-space:pre-wrap;word-break:break-word;margin:0}' +
              '.ajax-err-copy{margin-top:10px;border:1px solid #cbd5e1;background:#fff;border-radius:4px;padding:4px 12px;font-size:12px;cursor:pointer}';
    var style = document.createElement('style');
    style.appendChild(document.createTextNode(css));
    (document.head || document.documentElement).appendChild(style);
})(window.jQuery);
