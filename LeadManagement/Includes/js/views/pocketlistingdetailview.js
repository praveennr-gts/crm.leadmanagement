define(["uimanager", "addonmanager", "api", "backbone"], function (UIManager, AddonManager, api) {

    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("idListing", options.id);
                api.setViewCache("photos", []);
                if (options.id > 0) {
                    api.setViewCache("action", "Update");
                } else if (options.id < 0) {
                    api.setViewCache("action", "Add");
                } else {
                    api.setViewCache("action", "Detail");
                }
                me.render(options);
            });


        },

        events: {
            "click .submit": "processListing",
            "click .button-delete": "deleteListing",
            "click #btn-addressDetail": "handleBtnAddressDetail"

        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            }
            else {
                this.renderBrowser(options);
            }

            return this;
        },
        renderBrowser: function (options) {
            api.getViewCache("addon").init();

            var action = api.getViewCache("action");
            var self = this;
            var $el = this.$el;
            var title = "";

            if (action == "Update") {
                title = "Edit Listing";
            } else if (action == "Add") {
                title = "New Listing";
            } else {
                title = "View Details";
            }

            var loadGoogleMap = $.proxy(this.loadGoogleMap, this);
            var showListingPhotos = $.proxy(this.showListingPhotos, this);
            var generateImage = $.proxy(this.generateImage, this);
            var showHideAddressDetails = $.proxy(this.showHideAddressDetails, this);
            api.getPocketListing({ "idlisting": api.getViewCache("idListing"), type: ListingTypeEnum.POCKET }, function (response) {
                if (response.Status) {
                    var data = response.Data;
                    var filtercontext = {};
                    for (var key in data.Filters) {
                        if (data.Filters.hasOwnProperty(key)) {
                            filtercontext[key.replace(" ", "").toLowerCase()] = data.Filters[key];
                        }
                    }

                    var templateData = $.extend({}, options, {
                        enableMapLookup: api.getViewCache("enableMapLookup"),
                        title: title,
                        allowUpdate: (action == "Add") ? true : (data.Listing.AllowUpdate == "Y"),
                        showDelete: (api.getViewCache("idListing") > 0 && data.Listing.AllowUpdate == "Y"),
                        ServiceUrl: data.ServiceUrl
                    }, filtercontext, api.getViewCache("addon").getContactInfo(data.ContactInfo));

                    api.setViewCache("ServiceUrl", data.ServiceUrl);
                    console.log(data.Listing.AllowUpdate == "Y");
                    $el.html(UIManager.getTemplate({ template: "pocketlistingdetail", data: templateData }));
                    UIManager.formatView(self);
                    showHideAddressDetails("hide");

                    $("#frmListing").deserializeJSON(data.Listing);
                    api.setViewCache("photos", data.Listing && data.Listing.Photos ? data.Listing.Photos.split('^') : []);
                    showListingPhotos();
                    $.uniform.update();
                    $(self).find(".btn-group .btn.active").removeClass("active");
                    $el.find('.tip').tooltip();

                    //custom button-group click event for accelerating mobile devices
                    $(self).on('click', '[data-toggle=crm-buttons]', function (e) {

                        var $btn = $(e.target);
                        var $btngroup = $(e.currentTarget);

                        if (!$btn.hasClass('btn')) $btn = $btn.closest('.btn');
                        if ($btn.hasClass("active")) return false;
                        else {
                            $btngroup.find("input[type=radio]").prop("checked", false);
                            $btn.find("input[type=radio]").prop("checked", true);
                            $btngroup.find(".active").removeClass("active");
                            $btn.addClass("active");
                            e.preventDefault();
                        }
                    });

                    //remove and drag & drop   
                    $(".drag-drop").on("click", ".js-remove-photo", function (e) {
                        //if data("url") is defined this file was uploaded and saved - lets remove it from final photos data arrray...
                        
                        var temp = $.grep(api.getViewCache("photos"), function (ele) {
                            return ele != $(e.currentTarget).data("url");
                        });
                        api.setViewCache("photos", temp);                        
                        $(e.currentTarget).parent().remove();

                    });
                    var imageDropZone = $(".js-dotted"),
                        selectImage = $(".js-select-image");

                    imageDropZone.on('drop dragdrop', function () {
                        imageDropZone.removeClass("is-hovered");
                        event.preventDefault();
                        for (var i = 0; i < event.dataTransfer.files.length; i++) {
                            var file = event.dataTransfer.files[i];
                            generateImage(event, file);
                        }
                       
                    });

                    imageDropZone.on('dragleave', function () {
                        imageDropZone.removeClass("is-hovered");
                    });

                    imageDropZone.on('dragover', function (event) {
                        imageDropZone.addClass("is-hovered");
                        event.preventDefault();
                    });

                    imageDropZone.on('ondragend', function (event) {
                        event.preventDefault();
                    });

                    imageDropZone.on('click', function (event) {
                        event.preventDefault();
                        selectImage.trigger('click');
                    });

                    //browse and select image
                    selectImage.on('change', function () {
                        for (var i = 0; i < this.files.length; i++) {
                            var file = this.files[i];
                            generateImage(this, file);
                        }
                       
                    });

                    $('.js-sortable').sortable({ items: ".image" });

                    loadGoogleMap();
                }
            });



        },
        deleteListing: function () {
            api.updatePocketListing({ IdListing: api.getViewCache("idListing"), active: 'N' }, function (data) {
                if (data.Status) {
                    Growl.success({ title: "Delete Pocket Listing", text: "Success Deleting Pocket Listing" });
                    window.setTimeout(function () {
                        UIManager.navigateTo("PocketListingManager");
                    }, 500);
                } else {
                    Growl.error({ title: "Delete Pocket Listing", text: "Error Deleting Pocket Listing" });
                }
            });
            return false;
        },
        processListing: function () {
            var params = {};
            var form = $("#frmListing");

            if (!$("#Channel").val()) {
                $("#selChannel").validationEngine('showPrompt', 'Channel is required!', 'load');
                return false;
            }
           
            if ( $("#Price").val() !="" && isNaN(parseFloat($("#Price").val())) ){
                $("#selPrice").validationEngine('showPrompt', 'Price must be valid number!', 'load');
                return false;
            }
            

            if (form.validationEngine("validate")) {
                var formData = form.serializeObject();
                params = $.extend({}, formData, { "Photos": api.getViewCache("photos").length ? api.getViewCache("photos").join('^') : "" });
                if (api.getViewCache("enableMapLookup")) {
                    if (params["Address"] == "" || params["AddrCity"] == "" || params["AddrCountry"] == "") {

                        $("#Address").validationEngine('showPrompt', 'Incomplete property address. Please provide more details to the address field.', 'load');
                        this.showHideAddressDetails("show");
                        return false;
                    }
                }

                params = { listinginfo: JSON.stringify(params) };
                if (api.getViewCache("action") == "Add") {
                    api.addPocketListing(params, function (data) {
                        if (data.Status) {
                            api.setViewCache("idListing", data.Data);
                            Growl.success({ title: "Add Pocket Listing", text: "Success Adding Pocket Listing" });
                            window.setTimeout(function () {
                                UIManager.navigateTo("PocketListingManager");
                            }, 500);
                        } else {
                            Growl.error({ title: "Add Pocket Listing", text: "Error Adding Pocket Listing" });
                        }
                    });
                } else if (api.getViewCache("action") == "Update") {
                    params = $.extend({}, params, { IdListing: api.getViewCache("idListing") });
                    api.updatePocketListing(params, function (data) {
                        if (data.Status) {
                            Growl.success({ title: "Edit Pocket Listing", text: "Success Editing Pocket Listing" });
                            window.setTimeout(function () {
                                UIManager.navigateTo("PocketListingManager");
                            }, 500);
                        } else {
                            Growl.error({ title: "Edit Pocket Listing", text: "Error Editing Pocket Listing" });
                        }
                    });
                }
            } else {
                this.showHideAddressDetails("show");
            }
            return false;
        },
        handleBtnAddressDetail: function (e) {
            var isVisible = $('#addressDetail').is(':visible');
            var action = isVisible ? "hide" : "show";
            this.showHideAddressDetails(action);
            return false;
        },
        showHideAddressDetails: function (action) {

            var buttontitle = "Show Address Detail";
            if (action == "show") {
                buttontitle = "Hide Address Detail";
                $('#addressDetail').show();
            } else {
                $('#addressDetail').hide();
            }
            $("#btn-addressDetail").html(buttontitle);
            return false;
        },

        generateImage: function (val, file) {

            //first lets try to upload the file data 
            //if uploaded successfully lets then display it...

            var xmlHttpRequest = new XMLHttpRequest();
            xmlHttpRequest.onreadystatechange = function (e) {
                console.log(e);
                //we cant access status or most of the xmlHttpRequest data...

                if (xmlHttpRequest.readyState == 4 && xmlHttpRequest.status == 200) {
                    try {
                        var message = JSON.parse(xmlHttpRequest.responseText);
                        if (message.status) {
                            Growl.success({ title: message.title, text: message.text });
                            api.getViewCache("photos").push(message.url);
                            var sortable = $(".js-sortable");
                            sortable.append('<li class="image">' + '<a class="remove js-remove-photo" data-url="' + message.url + '"></a>' + '<img src="' + message.url + '"/>' + '</li>');
                            sortable.sortable({ items: ".image" });
                        }
                        else {
                            console.log(message.error);
                            Growl.error({ title: message.title, text: message.text });
                        }


                    } catch (ex) {
                        console.log("ex");
                    }

                }
            };

            var uploadListingUrl = api.getViewCache("ServiceUrl") + "/uploadmedia";
            xmlHttpRequest.open("POST", uploadListingUrl, true);
            var dashes = '--';
            var boundary = 'crmlisting';
            var crlf = '\r\n';
            if (file.getAsBinary) { // Firefox
                var uploadeddata = dashes + boundary + crlf +
                            "Content-Disposition: form-data;" +
                            "name=\"" + settings.name + "\";" +
                            "filename=\"" + unescape(encodeURIComponent(file.name)) + "\"" + crlf +
                            "Content-Type: application/octet-stream" + crlf + crlf +
                            file.getAsBinary() + crlf + dashes + boundary + dashes;

                xmlHttpRequest.setRequestHeader("Content-Type", "multipart/form-data;boundary=" + boundary);
                xmlHttpRequest.sendAsBinary(uploadeddata);

            } else if (window.FormData) { // Chrome

                var formData = new FormData();
                formData.append("file", file);
                xmlHttpRequest.send(formData);
            }

            /*var reader = new FileReader();
            reader.onload = function (val) {
                var sortable = $(".js-sortable");
                sortable.append('<li class="image">' + '<a class="remove js-remove-photo"></a>' + '<img src="' + val.target.result + '"/>' + '</li>');
                sortable.sortable({ items: ".image" });
            };

            reader.readAsDataURL(file);*/
            return false;
        },
        appendListingPhoto: function (url) {
            $(".js-sortable").append('<li class="image">' + '<a class="remove js-remove-photo" data-url="' + url + '"></a>' + '<img src="' + url + '"/>' + '</li>');
        },
        showListingPhotos: function () {
            var appendListingPhoto = $.proxy(this.appendListingPhoto, this);
            $.each(api.getViewCache("photos"), function (ind, url) {
                appendListingPhoto(url);
            });

            //bind to the event imageDropped to update the photo array after sorting is done
            $(".js-sortable").on("imageDropped", function () {
                var images = $(this).find('img');
                var temp = [];
                for (var i = 0; typeof (images[i]) != 'undefined'; temp.push(images[i++].getAttribute('src')));
                api.setViewCache("photos", temp);
            });
        },
        loadGoogleMap: function () {
            if (!api.getViewCache("enableMapLookup")) return;

            require(["goog!maps,3,other_params:sensor=false&libraries=places"], function () {
                var map, marker;



                var mapOptions = {
                    center: new google.maps.LatLng(51.5073509, -0.12775829999998223),
                    zoom: 14,
                    zoomControl: true,
                    scrollwheel: false,
                    streetViewControl: true,
                    disableDefaultUI: true
                };


                map = new google.maps.Map(document.getElementById('google-map'), mapOptions);

                var customIcon = new google.maps.MarkerImage(
                    'http://npgimages.gabriels.net/CRM/misc/location-marker.png',
                    null, // size is determined at runtime
                    null, // origin is 0,0
                    null, // anchor is bottom center of the scaled image
                    new google.maps.Size(55, 55)
                );

                var marker = new google.maps.Marker({
                    map: map,
                    position: new google.maps.LatLng(51.5073509, -0.12775829999998223),
                    icon: customIcon,
                    title: 'Property Submit',
                    draggable: true
                });


                var address = $('#_propertyAddress').val();

                // Get latLng from property address and grab it with callback, as geocode calls asynchonous
                function getLatLng(callback) {
                    var geocoder = new google.maps.Geocoder();
                    if (geocoder) {
                        geocoder.geocode({ 'address': address }, function (results, status) {
                            if (status == google.maps.GeocoderStatus.OK) {
                                latLng = results[0].geometry.location;
                                callback(latLng);
                            }
                        });
                    }
                };


                getLatLng(function (latLng) {

                    marker.setPosition(latLng);
                    map.setCenter(latLng);
                    map.setZoom(14);
                    google.maps.event.addListener(marker, 'click', function () {
                        map.panTo(latLng);
                    });

                });


                var autocompleteInput = document.getElementById('_propertyAddress');
                var autocomplete = new google.maps.places.Autocomplete(autocompleteInput);

                google.maps.event.addListener(autocomplete, 'place_changed', function () {

                    marker.setVisible(false);
                    var place = autocomplete.getPlace();
                    if (!place.geometry) {
                        return;
                    }
                    $("#Address").val("");
                    $("#AddrNeighborhoodPrimary").val("");
                    $("#AddrNeighborhood").val("");
                    $("#AddrCity").val("");
                    $("#AddrCounty").val("");
                    $("#AddrState").val("");
                    $("#AddrStateAbbr").val("");
                    $("#AddrCountry").val("");
                    $("#AddrZip").val("");
                    $("#Latitude").val("");
                    $("#Longitude").val("");
                    $('#_propertyCoordinates').val("");

                    var addressComponent = {
                        street_number: 'short_name',
                        route: 'long_name',
                        neighborhood: 'long_name',
                        locality: 'long_name',
                        sublocality_level_1: 'long_name', //city?
                        administrative_area_level_2: 'short_name',
                        administrative_area_level_1: 'short_name',
                        country: 'long_name',
                        postal_code: 'short_name'
                    };
                    //Clear address fields

                    // Get each component of the address from the place details
                    var oAddress = {};
                    for (var i = 0; i < place.address_components.length; i++) {
                        var addressType = place.address_components[i].types[0];
                        if (addressComponent[addressType]) {
                            if (addressType == "administrative_area_level_1") {
                                oAddress["state"] = place.address_components[i]["long_name"];
                                oAddress["state_abbr"] = place.address_components[i]["short_name"];
                            } else {
                                oAddress[addressType] = place.address_components[i][addressComponent[addressType]];
                            }

                        }
                    }

                    var arrAddress = [];

                    if (oAddress["street_number"]) {
                        arrAddress.push(oAddress["street_number"]);
                    }
                    if (oAddress["route"]) {
                        arrAddress.push(oAddress["route"]);
                    }
                    if (arrAddress.length) {
                        $("#Address").val(arrAddress.join(" "));
                    }
                    if (oAddress['neighborhood']) {
                        $("#AddrNeighborhoodPrimary").val(oAddress['neighborhood']);
                        $("#AddrNeighborhood").val(oAddress['neighborhood']);
                    }

                    //which one do we use for city? 
                    if (oAddress["locality"]) {
                        $("#AddrCity").val(oAddress["locality"]);
                    } else if (oAddress["sublocality_level_1"]) {
                        $("#AddrCity").val(oAddress["sublocality_level_1"]);
                    }



                    if (oAddress["administrative_area_level_2"]) {
                        $("#AddrCounty").val(oAddress["administrative_area_level_2"]);
                    }

                    if (oAddress["state"]) {
                        $("#AddrState").val(oAddress["state"]);
                    }

                    if (oAddress["state_abbr"]) {
                        $("#AddrStateAbbr").val(oAddress["state_abbr"]);
                    }

                    if (oAddress["country"]) {
                        $("#AddrCountry").val(oAddress["country"]);
                    }
                    if (oAddress["postal_code"]) {
                        $("#AddrZip").val(oAddress["postal_code"]);
                    }

                    if ($("#AddrDisplay").val() == "") {
                        $("#AddrDisplay").val($("#_propertyAddress").val());
                    }
                    // If the place has a geometry, then present it on a map.
                    if (place.geometry.viewport) {
                        map.fitBounds(place.geometry.viewport);
                    } else {
                        map.setCenter(place.geometry.location);
                        map.setZoom(17);  // Why 17? Because it looks good.
                    }

                    marker.setPosition(place.geometry.location);
                    marker.setVisible(true);

                    // Update Property Coordinates
                    var newCoordinates = String(place.geometry.location);
                    newCoordinates = newCoordinates.substring(1, newCoordinates.length - 1);
                    $("#Latitude").val(place.geometry.location.lat());
                    $("#Longitude").val(place.geometry.location.lng());
                    $('#_propertyCoordinates').val(newCoordinates);


                    var form = $("#frmListing");
                    if (!form.validationEngine("validate")) {
                        showHideAddressDetails("show");
                    }
                });

                // After Marker Has Been Dragged To Exact Location
                google.maps.event.addListener(marker, 'dragend', function () {
                    var newCoordinatesAfterDragging = String(marker.getPosition());
                    newCoordinatesAfterDragging = newCoordinatesAfterDragging.substring(1, newCoordinatesAfterDragging.length - 1);

                    $("#Latitude").val(marker.getPosition().lat());
                    $("#Longitude").val(marker.getPosition().lng());

                    $('#_propertyCoordinates').val(newCoordinatesAfterDragging);
                });

            });

        },
        renderMobile: function (options) {

        }


    });

});