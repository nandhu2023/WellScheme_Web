(function ($) {

    const MAX_WIDTH = 520;
    const MAX_HEIGHT = 360;
    const MIME_TYPE = "image/jpeg";
    const QUALITY = 0.9;

    $.fn.setCoordinates = function () {

        geoLocation(coords => {
            var coordinates = coords.latitude + "," + coords.longitude;
            $(this).val(coordinates);
        });
    };

    $.fn.LocationImageUpload = function (object) {

        if (object == null || object == undefined) {
            console.error("Pass valid parameter to => LocationImageUpload(): missing object");
        }
        else if (object.coords_input == undefined) {
            console.error("Pass valid parameter to => LocationImageUpload(): missing input 'ID' to set coords");
        }
        else if (object.namePrefix == undefined) {
            console.error("Pass valid parameter to => LocationImageUpload(): missing prefix value to generate image name");
        }
        else if (object.name_input == undefined) {
            console.error("Pass valid parameter to => LocationImageUpload(): missing input 'ID' to set uploaded image name");
        }
        else {

            var divId = $(this).attr('id');

            var pluginElement = "";
            pluginElement += '<div class="' + divId + '_container">';
            pluginElement += '<div class="row">';
            pluginElement += '<div class="col-lg-6 col-md-12 col-sm-12">';
            pluginElement += '<label for="' + divId + '_cameraFileInput">';
            pluginElement += '<span class="btn btn-primary" style="margin: 10px 10px 10px 0px;">Capture</span>';
            pluginElement += '<input id="' + divId + '_cameraFileInput" type="file" accept="image/*" capture="environment" style="display: none;" />';
            pluginElement += '<canvas id="' + divId + '_canvas" style="display:none;"></canvas>';
            pluginElement += '<img id="' + divId + '_hiddenImage" style="display:none;">';
            pluginElement += '</label>';
            pluginElement += '</div>';
            pluginElement += '<div class="col-lg-12 col-md-12 col-sm-12">';
            pluginElement += '<div class="' + divId + '_imagesBox locationImageBox" style="display: flex;flex-wrap: wrap;"></div>';
            pluginElement += '</div>';
            pluginElement += '</div>';
            pluginElement += '</div>';

            $(this).append(pluginElement);

            document.getElementById(divId + "_cameraFileInput").addEventListener("change", function () {

                ShowLoader();

                geoLocation(coords => {
                    $("#" + object.coords_input).val(coords.latitude + "," + coords.longitude);
                    $(".vs_coordinates_error").html("");
                    processSelectedImage(divId, this, coords, object.namePrefix, object.name_input);
                });
            });
        }

    };



    async function processSelectedImage(divId, source, coords, namePrefix, name_input) {

        let canvas = document.querySelector("#" + divId + "_canvas");
        let _LocationImageCanvasCtx = canvas.getContext('2d');

        document.getElementById(divId + "_hiddenImage").setAttribute("src", window.URL.createObjectURL(source.files[0]));

        var imageBitMap = createImageBitmap(source.files[0]);

        imageBitMap.then(function (result) {

            canvas.width = $('#' + divId + '_hiddenImage').width();
            canvas.crossOrigin = "Anonymous";
            canvas.height = $('#' + divId + '_hiddenImage').height();

            var currentdate = new Date();
            var datetime = currentdate.getDate() + "/" +
                (currentdate.getMonth() + 1) + "/" +
                currentdate.getFullYear() + " @ " +
                currentdate.getHours() + ":" +
                currentdate.getMinutes() + ":" +
                currentdate.getSeconds();

            _LocationImageCanvasCtx.drawImage(result, 0, 0);
            //canvas.getContext('2d').drawImage(result, 0, 0, canvas.width, canvas.height);

            var coordinates = coords.latitude + "," + coords.longitude;

            var image_data_url_2 = new Promise((resolve, reject) => {
                //let ctx = canvas.getContext('2d')
                // Set fill size and font, style
                _LocationImageCanvasCtx.clearRect(0, 0, canvas.width, canvas.height);
                _LocationImageCanvasCtx.drawImage($('#' + divId + '_hiddenImage').get(0), 0, 0);
                _LocationImageCanvasCtx.font = "20px Times New Roman"
                //_LocationImageCanvasCtx.fillStyle = "#FFFFFF" // White 
                _LocationImageCanvasCtx.fillStyle = "#fc0303" // White #553cfa
                //_LocationImageCanvasCtx.style.background = "#FFFFFF";
                // Set right alignment
                _LocationImageCanvasCtx.textAlign = 'right'

                var pos = 20;
                _LocationImageCanvasCtx.fillText(coordinates, canvas.width - 20, canvas.height - pos);
                pos += 50;
                _LocationImageCanvasCtx.fillText(datetime, canvas.width - 20, canvas.height - pos);

                fetch(`https://maps.googleapis.com/maps/api/geocode/json?latlng=${coordinates}&sensor=false&key=AIzaSyBEymMciK7soUZ1nZPgYjabJs0muXnrQLc`)
                    .then(response => response.json())
                    .then(function (response) {

                        var address = removeFirstWord(response.plus_code.compound_code);
                        var addressList = address.split(', ');

                        var possibleLocalities = processRevGeocode(response.results);
                        var pincode = possibleLocalities[0];

                        if (pincode != "" && pincode != null) {
                            pos += 50;
                            _LocationImageCanvasCtx.fillText(pincode, canvas.width - 20, canvas.height - pos);
                        }

                        if (addressList.length > 2) {
                            pos += 50;
                            _LocationImageCanvasCtx.fillText(addressList[2], canvas.width - 20, canvas.height - pos);
                        }
                        if (addressList.length > 1) {
                            pos += 50;
                            _LocationImageCanvasCtx.fillText(addressList[1], canvas.width - 20, canvas.height - pos);
                        }
                        if (addressList.length > 0) {
                            pos += 50;
                            _LocationImageCanvasCtx.fillText(addressList[0], canvas.width - 20, canvas.height - pos);
                        }

                        //canvas.toBlob(blob => resolve(blob));
                        canvas.toBlob(
                            (blob) => {

                                SetImageInElement(blob, divId, namePrefix, name_input);
                            },
                            MIME_TYPE,
                            QUALITY
                        );

                    });
            });


        });
    }

    function SetImageInElement(image_blob, parentSelecter, namePrefix, name_input) {

        var reader = new FileReader();
        reader.readAsDataURL(image_blob);
        reader.onloadend = function () {
            var base64data = reader.result;

            $.ajax({
                type: "POST",
                url: "/Home/UploadLocationImage",
                dataType: "text",
                data: { ImageString: base64data, ImageNamePrefix: namePrefix },
                success: function (response) {
                    var existValue = $("#" + name_input).val();
                    existValue = existValue + ',' + response;
                    $("#" + name_input).val(existValue.replace(/^,|,$/g, ''));

                    var imageTag = '<div class="image">';
                    imageTag += '<span class="image_close_btn">X</span>';
                    imageTag += '<img style="width: 100%;height: auto;" src="" id="' + response + '" class="' + response + '">';
                    imageTag += '</div>';

                    $("." + parentSelecter + "_imagesBox").append(imageTag);

                    var imageElement = document.getElementById(response);
                    imageElement.src = base64data;

                    $(".image_close_btn").click(function () {
                        var selectedId = $(this).next().attr('id');

                        var newValue = $("#" + name_input).val().replace(selectedId, '').replace(',,', ',').replace(/^,|,$/g, '');
                        $("#" + name_input).val(newValue);

                        var removeElement = $(this).parent();
                        DeleteUploadedImage(selectedId, removeElement);
                    });

                    $("#" + parentSelecter + "_cameraFileInput").val("");

                    HideLoader();

                },
                error: function (e) {
                    console.log(e.responseText);
                }
            });

        }
    }

    function DeleteUploadedImage(ImageName, removeElement) {
        $.ajax({
            type: "GET",
            url: "/Home/RemoveUploadedImage",
            data: { ImageName: ImageName },
            success: function (response) {
                removeElement.remove();
            },
            error: function (e) {
                swal(e.responseText, "error");
            }
        });
    }


    function geoLocation(callBack) {

        function onSuccess(position) {
            callBack({
                latitude: position.coords.latitude,
                longitude: position.coords.longitude
            });
        }

        function onError(error) {
            callBack({
                latitude: null,
                longitude: null
            });
        }
        return navigator.geolocation.getCurrentPosition(onSuccess, onError);
    }

    function removeFirstWord(str) {
        const indexOfSpace = str.indexOf(' ');
        if (indexOfSpace === -1) {
            return '';
        }
        return str.substring(indexOfSpace + 1);
    }

    function processRevGeocode(results) {
        return displayPostcode(results[0].address_components);
    }

    function displayPostcode(address) {
        let postalcodes = [];
        for (p = address.length - 1; p >= 0; p--) {
            if (address[p].types.indexOf("postal_code") != -1) {
                if (address[p].long_name) {
                    postalcodes.push(address[p].long_name);
                }
            }
        }
        return postalcodes;
    }

    function calculateSize(img, maxWidth, maxHeight) {
        let width = img.width;
        let height = img.height;

        // calculate the width and height, constraining the proportions
        if (width > height) {
            if (width > maxWidth) {
                height = Math.round((height * maxWidth) / width);
                width = maxWidth;
            }
        } else {
            if (height > maxHeight) {
                width = Math.round((width * maxHeight) / height);
                height = maxHeight;
            }
        }
        return [width, height];
    }

}(jQuery));
