$(document).ready(function () {


    $("#ApplrovalCirtificate_Form_Model_Close_btn").click(function () {
        $("#ApplrovalCirtificate_modelHeader").html("");
        $("#ApplrovalCirtificate_Form_Div").html("");
        $("#ApplrovalCirtificate_Form_Model").modal("hide");
    });


});

function ClosePopuUp_UC_Form3() {

    $("#ApplrovalCirtificate_modelHeader").html("");
    $("#ApplrovalCirtificate_Form_Div").html("");
    $("#ApplrovalCirtificate_Form_Model").modal("hide");
}

function ShowCreatePopUp_UC(Id, SchemeId, ApplicationId) {

    $.ajax({
        type: 'GET',
        url: 'EDP/Edit_Utilisation_Certificate',
        data: { Id: Id, SchemeId: SchemeId, ApplicationId: ApplicationId },
        async: true,
        onbegin: function () {
        },
        success: function (data) {

            $("#ApplrovalCirtificate_modelHeader").html("Utilisation Certificate");
            $("#ApplrovalCirtificate_Form_Div").html(data);
            $("#ApplrovalCirtificate_Form_Model").modal("show");
        },
        error: function (data) {
            $.notify("Failed to open, Please try again!", "error");
        }
    });
}

function Save_UC_Form(ApplicationId) {

    ShowLoader();

    $.ajax({
        type: 'POST',
        cache: false,
        url: 'EDP/Save_Utilisation_Certificate',
        data: new FormData(document.querySelector('#UtilisationCertificateForm')),
        async: true,
        traditional: false,
        processData: false,
        contentType: false,
        onbegin: function () {
            
        },
        success: function (data) {

            HideLoader();

            if (data > 0) {
                $.notify("Saved Successfully", "success");
                ClosePopuUp_UC_Form3();
                Reload_GRID_UC(ApplicationId);
            } else {
                $.notify("Failed to save, Please try again!", "error");
            }
 
        },
        error: function (data) {
            $.notify("Failed to open, Please try again!", "error");
        }
    });
}

function Reload_GRID_UC(ApplicationId) {

    $.ajax({
        type: 'GET',
        url: 'EDP/Utilisation_Certificate',
        data: { ApplicationId: ApplicationId, CanEdit: $("#CanEditUtilisationCertificate").val() },
        async: true,
        onbegin: function () {
        },
        success: function (data) {

            $("#Utilisation_Certificate_table_container").html(data);
        },
        error: function (data) {
            $.notify("Failed to load, Please try again!", "error");
        }
    });
}

function DeleteUCRecord(Id, ApplicationId) {

    $.ajax({
        type: 'GET',
        url: 'EDP/Delete_Utilisation_Certificate',
        data: { Id: Id },
        async: true,
        onbegin: function () {
        },
        success: function (data) {

            if (data == 1) {
                $.notify("Record Deleted Successfully", "success");
                Reload_GRID_UC(ApplicationId);
            } else {
                $.notify("Failed to delete, Please try again!", "error");
            }
        },
        error: function (data) {
            $.notify("Failed to load, Please try again!", "error");
        }
    });
}






function ShowCreatePopUp_Form3(Id, SchemeId, ApplicationId) {

    $.ajax({
        type: 'GET',
        url: 'EDP/Edit_Scheme_Form_3',
        data: { Id: Id, SchemeId: SchemeId, ApplicationId: ApplicationId },
        async: true,
        onbegin: function () {
        },
        success: function (data) {

            $("#ApplrovalCirtificate_modelHeader").html("Form III");
            $("#ApplrovalCirtificate_Form_Div").html(data);
            $("#ApplrovalCirtificate_Form_Model").modal("show");
        },
        error: function (data) {
            $.notify("Failed to open, Please try again!", "error");
        }
    });
}

function Save_Form3_Form(ApplicationId) {

    if (form3IsValid()) {

        ShowLoader();

        $.ajax({
            type: 'POST',
            cache: false,
            url: 'EDP/Save_Scheme_Form_3',
            data: new FormData(document.querySelector('#Form3Form')),
            async: true,
            traditional: false,
            processData: false,
            contentType: false,
            onbegin: function () {

            },
            success: function (data) {

                HideLoader();

                if (data > 0) {
                    $.notify("Saved Successfully", "success");
                    ClosePopuUp_UC_Form3();
                    Reload_GRID_Form3(ApplicationId);
                } else {
                    $.notify("Failed to save, Please try again!", "error");
                }
            },
            error: function (data) {
                $.notify("Failed to open, Please try again!", "error");
            }
        });
    }
}

function form3IsValid() {

    var valid = true;

    $("#Form3Form").find(".form-group").each(function (index, element) {

        var input_ele = $(element).find("input");
        if (input_ele.val() == "" || input_ele.val() == null) {
            valid = false;

            $(element).find(".field-validation-valid").html("Please enter valid input");
            input_ele.keyup(function () {
                $(element).find(".field-validation-valid").html("");
            });
        }

    });

    return valid;
}

function Reload_GRID_Form3(ApplicationId) {

    $.ajax({
        type: 'GET',
        url: 'EDP/Scheme_Form_3',
        data: { ApplicationId: ApplicationId, CanEdit: $("#CanEditForm3").val() },
        async: true,
        onbegin: function () {
        },
        success: function (data) {

            $("#Scheme_Form_3_table_container").html(data);
        },
        error: function (data) {
            $.notify("Failed to load, Please try again!", "error");
        }
    });
}

function DeleteForm3Record(Id, ApplicationId) {

    $.ajax({
        type: 'GET',
        url: 'EDP/Delete_Form_3',
        data: { Id: Id },
        async: true,
        onbegin: function () {
        },
        success: function (data) {

            if (data == 1) {
                $.notify("Record Deleted Successfully", "success");
                Reload_GRID_Form3(ApplicationId);
            } else {
                $.notify("Failed to delete, Please try again!", "error");
            }
        },
        error: function (data) {
            $.notify("Failed to load, Please try again!", "error");
        }
    });

}