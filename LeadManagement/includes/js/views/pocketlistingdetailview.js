define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("idListing", options.id);
            if (options.id > 0) {
                api.setViewCache("action", "Update");
            } else {
                api.setViewCache("action", "Add");
            }
            this.render(options);
        },

        events: {
            "click .newlisting": "addNewListing"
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
        addNewListing: function () {
            console.log($("#frmListing").serializeObject());
            return false;
        },
        renderBrowser: function (options) {
            var action = api.getViewCache("action");
            var self = this;
            var $el = this.$el;
            var title = "";
            if (action == "Update") {
                title = "Edit Listing";
            } else {
                title = "New Listing";
            }
            var loadGoogleMap = $.proxy(this.loadGoogleMap, this);
            api.getListing({ "idlisting": api.getViewCache("idListing"), type: ListingTypeEnum.POCKET }, function (data) {
                var filtercontext = {};
                for (var key in data.Filters) {
                    if (data.Filters.hasOwnProperty(key)) {
                        filtercontext[key.replace(" ", "").toLowerCase()] = data.Filters[key];
                    }
                }
                var templateData = $.extend({}, options, data.Listing, { title: title }, filtercontext);
                console.log(templateData);
                $el.html(UIManager.getTemplate({ template: "pocketlistingdetail", data: templateData }));
                UIManager.formatView(self);
                $(self).find(".btn-group .btn.active").removeClass("active");

                //custom button-group click event for accelerating mobile devices
                $(self).on('click', '[data-toggle=crm-buttons]', function (e) {
                    //console.log(e.target);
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

                loadGoogleMap();
            });

        },
        loadGoogleMap: function () {
            console.log("start loading maps...");

            require(["goog!maps,3,other_params:sensor=false&libraries=places"], function () {
                var map, marker;

                console.log(google.maps);

                var mapOptions = {
                    center: new google.maps.LatLng(51.5073509, -0.12775829999998223),
                    zoom: 14,
                    scrollwheel: false,
                    streetViewControl: true,
                    disableDefaultUI: true
                };


                map = new google.maps.Map(document.getElementById('google-map'), mapOptions);

                var customIcon = new google.maps.MarkerImage(
                    'http://demo.themetrail.com/realty/wp-content/themes/realty/lib/images/map-marker/map-marker-green-fat.png',
                    null, // size is determined at runtime
                    null, // origin is 0,0
                    null, // anchor is bottom center of the scaled image
                    new google.maps.Size(50, 69)
                );

                var marker = new google.maps.Marker({
                    map: map,
                    position: new google.maps.LatLng(51.5073509, -0.12775829999998223),
                    icon: customIcon,
                    title: 'Property Submit',
                    draggable: true
                });


                var address = $('#property-address').val();
                console.log(address);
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


                var autocompleteInput = document.getElementById('property-address');
                var autocomplete = new google.maps.places.Autocomplete(autocompleteInput);

                // Autocomplete
                google.maps.event.addListener(autocomplete, 'place_changed', function () {

                    marker.setVisible(false);
                    var place = autocomplete.getPlace();
                    console.log(place);
                    if (!place.geometry) {
                        return;
                    }

                    var addressComponent = {
                        street_number: 'short_name',
                        route: 'long_name',
                        neighborhood: 'long_name',
                        locality: 'long_name',
                        administrative_area_level_2: 'short_name',
                        administrative_area_level_1: 'short_name',
                        country: 'long_name',
                        postal_code: 'short_name'
                    };

                    // Get each component of the address from the place details
                    var oAddress = {};
                    for (var i = 0; i < place.address_components.length; i++) {
                        var addressType = place.address_components[i].types[0];
                        if (addressComponent[addressType]) {
                            oAddress[addressType] = place.address_components[i][addressComponent[addressType]];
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
                    if (oAddress["locality"]) {
                        $("#AddrCity").val(oAddress["locality"]);
                    }
                    if (oAddress["administrative_area_level_2"]) {
                        $("#AddrCounty").val(oAddress["administrative_area_level_2"]);
                    }
                    if (oAddress["administrative_area_level_1"]) {
                        $("#AddrState").val(oAddress["administrative_area_level_1"]);
                    }
                    if (oAddress["country"]) {
                        $("#AddrCountry").val(oAddress["country"]);
                    }
                    if (oAddress["postal_code"]) {
                        $("#AddrZip").val(oAddress["postal_code"]);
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
                    $('#property-coordinates').val(newCoordinates);
                });

                // After Marker Has Been Dragged To Exact Location
                google.maps.event.addListener(marker, 'dragend', function () {
                    var newCoordinatesAfterDragging = String(marker.getPosition());
                    newCoordinatesAfterDragging = newCoordinatesAfterDragging.substring(1, newCoordinatesAfterDragging.length - 1);
                    //console.log( newCoordinatesAfterDragging );
                    $("#Latitude").val(marker.getPosition().lat());
                    $("#Longitude").val(marker.getPosition().lng());
                    console.log($("#Longitude").val());
                    $('#property-coordinates').val(newCoordinatesAfterDragging);
                });

            });

        },
        renderMobile: function (options) {

        }


    });
});