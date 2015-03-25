define(["uimanager", "api"], function (UIManager, api) {
    return function (title, defaults, spinnerTarget, spinnerEle) {
        var priceLookup = [0, 500, 1000, 1500, 2000, 2500, 3000, 3500, 4000, 5000, 6000, 7000, 8000, 9000, 10000, 100000, 200000, 250000, 300000, 350000, 400000, 450000, 500000, 550000, 600000, 650000, 700000, 750000, 800000, 850000, 900000, 950000, 1000000, 2000000, 3000000, 4000000, 5000000, 6000000, 7000000, 8000000, 9000000, 10000000, 100000000, 999000000];
        var wizardContext = null; //contains ajax filters to load initialy into dropdowns
        //defaults = JSON.parse('{ "location": "31844:2000310000463|ATLANTA,MS,USA", "pricemin": "0|$0", "pricemax": "800000|$800.0K", "keyword": "drive", "propertytype": ["114612|Single Family Home", "114587|Townhouse"], "channel": "119603|Sales", "beds": "2|2+", "baths": "3|3+" }');
        var wizardDefaults = $.extend({},
            {
                "lifestyle": "",
                "propertytype": "",
                "beds": "0|0+",
                "baths": "0|0+",
                "keyword": "",
                "channel": "",
                "location": "",
                "pricemin": "0|$0",
                "pricemax": "999000000|$Max",
                "openhouse": "",
                "datasourcetype": "",
                "customfilters": ""
            }, defaults);

        var selectedFilters = {};
        var selectedLocations = []; //temp array that holds the multi-locations array
        var name = "modal-filter-listings";

        this.remove = function (filterkey, callback) {
            delete selectedFilters[filterkey];
            if (filterkey == "location") {
                selectedLocations = [];
            }
            selectedFilters.location = JSON.stringify(selectedLocations);
            callback(selectedFilters);
        };

        this.showModal = function (callback) {
            if (wizardContext) {
                //TODO: if you want to poison someone's life remove empty {}!!!
                selectedFilters = $.extend({}, wizardDefaults, selectedFilters);
                //these are jquery custom controls that are not part of serialization
                var modal = UIManager.getModal(name, selectedFilters,
                    function (formData, modalComplete) {
                        //console.log(formData);
                        modalComplete(formData, false);
                        //reset filter values if key is not present in the formdata...

                        for (var key in selectedFilters) {
                            if (!formData[key] && !(key == "pricemin" || key == "pricemax")) {
                                selectedFilters[key] = wizardDefaults[key];
                            }
                        }
                        selectedFilters = $.extend({}, wizardDefaults, selectedFilters, formData);
                        selectedFilters.location = JSON.stringify(selectedLocations);
                        callback(selectedFilters);
                    });
                modal.modal("show");

                $('.autocomplete-location').val(null);
                $("#multilocation").html("");

                $.each(selectedLocations, function (ind, loc) {
                    $("#multilocation").append(locationEle(loc.split("|")[0], loc.split("|")[1]));
                });

                var pricemin = selectedFilters["pricemin"];
                var pricemax = selectedFilters["pricemax"];

                $(".ranged-slider-label").html(pricemin.split("|")[1] + "-" + pricemax.split("|")[1]);

                var min = 0;
                var max = priceLookup.length - 1;
                $.each(priceLookup, function (ind, value) {
                    if (value == pricemin.split("|")[0]) {
                        min = ind;
                    }
                    if (value == pricemax.split("|")[0]) {
                        max = ind;
                    }
                });
                $(".ranged-slider-ui.normal").slider('option', 'values', [min, max]);
            } else {
                api.getSearchFilters(function (result) {
                    if (result.Status) {
                        wizardContext = {
                            "title": title,
                            "wrapped": function () {
                                return function (text, render) {
                                    if (render(text) == "Local MLS Listings") {
                                        return "MLS Listings";
                                    } else return render(text);
                                };
                            }
                        };
                        for (var key in result.Data.filters) {
                            if (result.Data.filters.hasOwnProperty(key)) {
                                wizardContext[key.replace(" ", "").toLowerCase()] = result.Data.filters[key];
                            }
                        }
                        //show customfilters if defined only on Listings view...
                        if (wizardContext["customfilters"] && title.indexOf("Listings") > -1)
                            wizardContext["showCustomFilters"] = true;
                        initializeModal(callback);
                    }

                }, spinnerTarget, spinnerEle);
            }


        };
        function initializeModal(callback) {

            var modal = UIManager.loadModal(
                name,
                wizardContext,
                wizardDefaults,
                function (formData, modalComplete) {
                    modalComplete(formData, false);
                    $.extend(selectedFilters, formData);
                    selectedFilters.location = JSON.stringify(selectedLocations);
                    callback(selectedFilters);
                }, true);


            if (!modal.loaded) {
                modal.on("click", ".remove", function (e) {
                    var ele = $(e.currentTarget).parent();
                    //console.log(ele);
                    var loc = ele.data("id");
                    //console.log(loc);
                    selectedLocations = $.grep(selectedLocations, function (ele, ind) {
                        return ele.split("|")[0] != loc;
                    });
                    //console.log(selectedLocations);
                    ele.remove();
                });
            }
            var ajaxSource = function (request, response) {
                api.getSuggest(request.term, function (returndata) {
                    if (returndata.Status) {
                        response($.map(returndata.Data.suggest, function (item) {
                            return {
                                label: item.Key,
                                value: item.Key,
                                id: item.Value + "|" + item.Key
                            };
                        }));
                    }

                });
            };



            $('.autocomplete-location').val(null);
            $("#multilocation").html("");
            //console.log(typeof wizardDefaults["location"]);

            //this is to make sure that old (single location) filter will open - multilocation saves the filter as array
            //single saved it as flat string value
            if (typeof wizardDefaults["location"] == "string" && wizardDefaults["location"] != "") {
                selectedLocations.push(wizardDefaults["location"]);
            } else {
                selectedLocations = wizardDefaults["location"] ? wizardDefaults["location"] : [];
            }


            $.each(selectedLocations, function (ind, loc) {
                //console.log(loc.split("|")[0]);
                //console.log(loc.split("|")[1]);
                $("#multilocation").append(locationEle(loc.split("|")[0], loc.split("|")[1]));
            });


            $(".autocomplete-location").one("keydown", function () {

                $(".autocomplete-location").autocomplete({
                    source: ajaxSource,
                    minLength: 3,
                    select: function (e, ui) {

                        selectedLocations.push(ui.item.id);
                        $("#multilocation").append(locationEle(ui.item.id, ui.item.value));
                        $(this).val(null);
                        return false;

                    },
                    appendTo: "#suggestBox"
                });

                $(".autocomplete-location").one("autocompletesearch", function () {
                    $(".autocomplete-location").autocomplete("option", "source", ajaxSource);
                });


            });

            var defaultPriceMin = parseInt(wizardDefaults["pricemin"].split("|")[0]);
            var defaultPriceMax = parseInt(wizardDefaults["pricemax"].split("|")[0]);
            var min = $.inArray(defaultPriceMin, priceLookup);
            var max = $.inArray(defaultPriceMax, priceLookup);

            selectedFilters.pricemin = wizardDefaults["pricemin"];
            selectedFilters.pricemax = wizardDefaults["pricemax"];

            $(".ranged-slider-ui.normal").slider({
                range: true,
                min: 0,
                max: priceLookup.length - 1,
                step: 1,
                values: [min, max],
                slide: function (event, ui) {
                    updateSliderLabel(ui.values[0], ui.values[1]);
                },
                stop: function (event, ui) {
                    selectedFilters.pricemin = priceLookup[ui.values[0]] + "|" + nFormatter(priceLookup[ui.values[0]]);
                    selectedFilters.pricemax = priceLookup[ui.values[1]] + "|" + nFormatter(priceLookup[ui.values[1]]);
                }
            });

            updateSliderLabel(min, max);

            //            $(".btn-group").each(function () {
            //                $(this).children(":first").button("toggle");
            //            });

            modal.modal("show");




        };

        function updateSliderLabel(min, max) {
            $(".ranged-slider-label").html(nFormatter(priceLookup[min]) + "-" + nFormatter(priceLookup[max]));
        };

        function locationEle(id, displayValue) {
            var remove = $("<a/>");
            remove.addClass("remove");
            remove.html("<span><i class='icon-remove-sign'></i></span>");

            var ele = $("<span/>").data("id", id);
            ele.addClass("tag location"); //YAN?
            ele.html(displayValue);
            ele.append(remove);

            return ele;

        };

    };
});
