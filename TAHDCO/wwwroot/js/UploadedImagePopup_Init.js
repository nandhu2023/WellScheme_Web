function ShowUploadedImage(departmentId, formId, subFormId, subFormRecordId) {

    $.ajax({
        type: 'GET',
        cache: false,
        url: '/Common/GetUploadedImageList',
        data: { subFormRecordId: subFormRecordId, departmentId: departmentId, formId: formId, subFormId: subFormId },
        async: false,
        traditional: true,
        success: function (data) {

            if (data.length > 0) {

                $('#hidden_button_show_uploaded_images_in_popup').magnificPopup({
                    items: data,
                    gallery: {
                        enabled: true
                    },
                    type: 'image'
                });

                $("#hidden_button_show_uploaded_images_in_popup").click();

            } else {

                $.notify("No Images uploaded", "info");
            }
        }
    });
}