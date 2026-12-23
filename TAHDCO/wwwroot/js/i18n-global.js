(function () {
    function getLang() {
        var urlLang = new URLSearchParams(window.location.search).get('lang');
        var lang = urlLang || localStorage.getItem('preferredLang') || 'en';
        localStorage.setItem('preferredLang', lang);
        return lang;
    }
    window.currentLang = getLang();

    function apply(root) {
        root = root || document;

        // System 1: data-i18n + dictionary lookup
        root.querySelectorAll('[data-i18n]').forEach(function (el) {
            var entry = window.I18N_DICT[el.getAttribute('data-i18n')];
            if (!entry) return;
            var text = entry[window.currentLang] || entry.en;
            if (['INPUT', 'SELECT', 'TEXTAREA'].includes(el.tagName)) {
                el.setAttribute('placeholder', text);
            } else {
                el.textContent = text;
            }
        });

        // System 2 (legacy): .i18n class + data-en / data-ta directly on element
        root.querySelectorAll('.i18n').forEach(function (el) {
            var text = el.getAttribute('data-' + window.currentLang);
            if (text !== null) {
                if (['INPUT', 'SELECT'].includes(el.tagName)) {
                    el.setAttribute('placeholder', text);
                } else {
                    el.textContent = text;
                }
            }
        });

        // System 2b: .i18n-html class + data-en-html / data-ta-html (footer)
        root.querySelectorAll('.i18n-html').forEach(function (el) {
            var html = el.getAttribute('data-' + window.currentLang + '-html');
            if (html !== null) {
                el.innerHTML = html;
            }
        });
    }
    window.applyGlobalI18n = apply;

    document.addEventListener('DOMContentLoaded', function () {
        apply(document);
        new MutationObserver(function (mutations) {
            mutations.forEach(function (m) {
                m.addedNodes.forEach(function (n) {
                    if (n.nodeType === 1) apply(n.matches('[data-i18n],.i18n,.i18n-html') ? n.parentNode : n);
                });
            });
        }).observe(document.body, { childList: true, subtree: true });
    });
})();