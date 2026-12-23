// Page loader.
// When a loader image is configured in Settings > General Configuration
// (window.APP_BRAND.loaderImage, written by _BrandingHead.cshtml) that image
// is shown; otherwise the original animated loader (jquery.loadingModal) is used.
(function () {
    var brand = window.APP_BRAND || {};
    var loaderImage = brand.loaderImage || '';

    function initDefaultLoader() {
        $('body').loadingModal({
            position: 'auto',
            text: '',
            color: '#fff',
            opacity: '0.7',
            backgroundColor: 'rgb(0,0,0)',
            animation: 'doubleBounce'
        });
    }

    if (loaderImage && document.body) {
        var overlay = document.createElement('div');
        overlay.className = 'brand-loader-overlay show';
        var img = document.createElement('img');
        img.alt = '';
        // If the configured image cannot be loaded, fall back to the default loader.
        img.onerror = function () {
            var wasShown = overlay.classList.contains('show');
            overlay.parentNode && overlay.parentNode.removeChild(overlay);
            window.APP_BRAND_LOADER = null;
            initDefaultLoader();
            if (!wasShown) { $('body').loadingModal('hide'); }
        };
        img.src = loaderImage;
        overlay.appendChild(img);
        document.body.appendChild(overlay);
        window.APP_BRAND_LOADER = overlay;
    } else {
        initDefaultLoader();
    }
})();

$(document).ready(function () {
    HideLoader();
});

function ShowLoader() {
    if (window.APP_BRAND_LOADER) {
        window.APP_BRAND_LOADER.classList.add('show');
    } else {
        $('body').loadingModal('show');
    }
}
function HideLoader() {
    if (window.APP_BRAND_LOADER) {
        window.APP_BRAND_LOADER.classList.remove('show');
    } else {
        $('body').loadingModal('hide');
    }
}
