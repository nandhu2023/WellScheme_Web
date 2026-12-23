$(document).ready(function () {

    $(".vs-readonly-input-text").focus(function () {
        $(this).blur();
    });

    // Allow numbers only
    $('.vs_number_only_field').keypress(function (e) {
        var charCode = (e.which) ? e.which : e.keyCode
        if (String.fromCharCode(charCode).match(/[^0-9]/g)) {
            return false;
        }
    });

    // Allow decimal values only (with Dot)
    $('.vs_decimal_only_field').keypress(function (event) {
        if ((event.which != 46 || $(this).val().indexOf('.') != -1) && (event.which < 48 || event.which > 57)) {
            event.preventDefault();
        }
    });

    // Allow 10 digit values only
    $('.vs_mobile_number_field').keypress(function (event) {
        var charCode = (event.which) ? event.which : event.keyCode
        if (String.fromCharCode(charCode).match(/[^0-9]/g)) {
            return false;
        } else {
            if ($(this).val().length >= 10) {
                event.preventDefault();
            };
        }
    });

    // Allow only digit and characters
    $('.vs_aplpha_numericfieldonly').keypress(function (e) {
        if (e.shiftKey || e.ctrlKey || e.altKey) {
            e.preventDefault();
        } else {
            var key = e.keyCode;
            if (!((key == 8) || (key == 32) || (key == 46) || (key >= 35 && key <= 40) || (key >= 65 && key <= 90) || (key >= 48 && key <= 57) || (key >= 96 && key <= 105))) {
                e.preventDefault();
            } 
            if ($(this).val().length >= 10) {
                e.preventDefault();
            };
        }
    });

    // Allow 12 digit values only
    $('.vs_aplpha_numericfieldonly_123').keypress(function (event) {
        var charCode = (event.which) ? event.which : event.keyCode
        if (String.fromCharCode(charCode).match("[^a-zA-Z0-9]+$")) {
            return false;
        } else {
            if ($(this).val().length >= 10) {
                event.preventDefault();
            };
        }
    });
    $('.vs_aplpha_numericfieldonly_12').keypress(function (event) {
        var charCode = (event.which) ? event.which : event.keyCode
        if (String.fromCharCode(charCode).match("[^a-zA-Z0-9]+$")) {
            return false;
        } else {
            if ($(this).val().length >= 12) {
                event.preventDefault();
            };
        }
    });
    $('.vs_aplpha_numericfieldonly_123').keyup(function (event) {
        $(this).val($(this).val().toUpperCase());
    });
    
    // Allow 12 digit values only
    $('.vs_aadhaar_number_field').keypress(function (event) {
        var charCode = (event.which) ? event.which : event.keyCode
        if (String.fromCharCode(charCode).match(/[^0-9]/g)) {
            return false;
        } else {
            if ($(this).val().length >= 12) {
                event.preventDefault();
            };
        }
    });

    // Allow 12 digit values only
    $('.vs_family_card_number_field').keypress(function (event) {
        var charCode = (event.which) ? event.which : event.keyCode
        if (String.fromCharCode(charCode).match(/[^0-9]/g)) {
            return false;
        } else {
            if ($(this).val().length >= 12) {
                event.preventDefault();
            };
        }
    });

    // Allow 6 digit values only
    $('.vs_pincode_number_field').keypress(function (event) {
        var charCode = (event.which) ? event.which : event.keyCode
        if (String.fromCharCode(charCode).match(/[^0-9]/g)) {
            return false;
        } else {
            if ($(this).val().length >= 6) {
                event.preventDefault();
            };
        }
    });
});

function isEmail(email) {
    var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
    return regex.test(email);
}