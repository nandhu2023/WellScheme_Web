(function ($) {

    $.fn.SetBankInfo = function (object) {
        if (object == null || object == undefined) {
            console.error("Pass valid parameter to => SetBankInfo(): missing object");
        }
        else if (object.out_bank == undefined) {
            console.error("Pass valid parameter to => SetBankInfo(): missing input 'out_bank' to set bank name");
        }
        else if (object.out_branch == undefined) {
            console.error("Pass valid parameter to => SetBankInfo(): missing input 'out_branch' to set branch name");
        }
        else {
            var divId = $(this).attr('id');

            document.getElementById(divId).addEventListener("change", function () {

                var ifsccode = $(this).val();
                $.get("https://ifsc.razorpay.com/" + ifsccode, function (data, status) {
                    if (status == 'success') {
                        if (data) {
                            $("#" + object.out_bank).val(data.BANK);
                            $("#" + object.out_bank).parent("div").find(".validation_error").html("");
                            $("#" + object.out_branch).val(data.BRANCH);
                            $("#" + object.out_branch).parent("div").find(".validation_error").html("");
                        } else {
                            $("#" + object.out_bank).val("");
                            $("#" + object.out_branch).val("");
                        }
                    } else {
                        $("#" + object.out_bank).val("");
                        $("#" + object.out_branch).val("");
                    }
                }).fail(function () {
                    $("#" + object.out_bank).val("");
                    $("#" + object.out_branch).val("");
                });

            });
        }
    };

}(jQuery));