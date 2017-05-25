define(["uimanager", "api"], function (UIManager, api) {
    return function (title, defaults, spinnerTarget, spinnerEle) {

        var priceLookup = [0, 500, 1000, 1500, 2000, 2500, 3000, 3500, 4000, 5000, 6000, 7000, 8000, 9000, 10000, 100000, 200000, 250000, 300000, 350000, 400000, 450000, 500000, 550000, 600000, 650000, 700000, 750000, 800000, 850000, 900000, 950000, 1000000, 2000000, 3000000, 4000000, 5000000, 6000000, 7000000, 8000000, 9000000, 10000000, 100000000, 999000000];
        var sqfeetLookup = [0, 500, 1100, 1200, 1300, 1400, 1500, 1600, 1700, 1800, 1900, 2000, 2100, 2200, 2300, 2400, 2500, 2600, 2700, 2800, 2900, 3000, 3100, 3200, 3300, 3400, 3500, 4000, 4500, 5000, 6000, 7000, 8000, 9000, 10000, 20000, 30000, 40000, 50000, 100000, 200000, 500000, 1000000, 999000000];
        var sqmeterLookup = [0, 50, 60, 70, 80, 100, 120, 140, 160, 200, 250, 300, 350, 400, 450, 500, 600, 700, 800, 900, 1000, 1500, 2000, 3000, 4000, 5000, 6000, 7000, 8000, 9000, 1000, 5000, 10000, 20000, 50000, 100000, 200000, 500000, 1000000, 5000000, 10000000, 50000000, 92810097];
        var wizardContext = null; //contains ajax filters to load initialy into dropdowns
        //defaults = JSON.parse('{ "location": "31844:2000310000463|ATLANTA,MS,USA", "pricemin": "0|$0", "pricemax": "800000|$800.0K", "keyword": "drive", "propertytype": ["114612|Single Family Home", "114587|Townhouse"], "channel": "119603|Sales", "beds": "2|2+", "baths": "3|3+" }');
        var wizardDefaults = {};
        //console.log($.extend({}, { source: 'filter module initialization 1' }, defaults));
        setWizardDefaults(defaults);

        // fix to remove last loaded filters bug ..
        // var selectedFilters = {}; the only change made for loading last saved search...
        var selectedFilters = $.extend({}, defaults);
        //console.log($.extend({}, { source: 'filter module in initialization 2' }, selectedFilters));

        var name = "modal-filter-listings";

        this.removeAll = function (callback) {
            setWizardDefaults({});
            selectedFilters = {};
            callback({});

        };

        this.remove = function (filterkey, callback) {
            delete selectedFilters[filterkey];
            if (filterkey == "keyword") {
                delete selectedFilters["si"];
                $("#si").val("address").change();
                $.uniform.update();
            }
            selectedFilters.location = (filterkey == "location") ? "" : JSON.stringify(selectedFilters.location);
            callback(selectedFilters);
        };
        this.showModal = function (callback, defaults) {
            setWizardDefaults(defaults);

            if (wizardContext) {
                //TODO: if you want to poison someone's life remove empty {}!!!
                selectedFilters = $.extend({}, wizardDefaults, selectedFilters);
                //these are jquery custom controls that are not part of serialization
                var modal = UIManager.getModal(name, selectedFilters,
                    function (formData, modalComplete) {

                        modalComplete(formData, false);
                        selectedFilters = getSelectedFilters(formData);
                        callback(selectedFilters);
                    });

                modal.modal("show");

                $('.autocomplete-location').val(null);
                $("#multilocation").html("");

                $.each(selectedFilters.location, function (ind, loc) {
                    $("#multilocation").append(locationEle(loc, loc.split("|")[1]));
                });

                var min = parseInt(selectedFilters["pricemin"].split("|")[0]);
                var max = parseInt(selectedFilters["pricemax"].split("|")[0]);

                $(".formatMoney-min").val(formatMoney(Number(min), 0, "") == "0" ? "" : formatMoney(Number(min), 0, ""));
                $(".formatMoney-max").val(formatMoney(Number(max), 0, "") == "999,000,000" ? "" : formatMoney(Number(max), 0, ""));

                updatePrice(min, max);

                //                $(".ranged-slider-label.price").html(pricemin.split("|")[1] + "-" + pricemax.split("|")[1]);

                //                var min = 0;
                //                var max = priceLookup.length - 1;
                //                $.each(priceLookup, function (ind, value) {
                //                    if (value == pricemin.split("|")[0]) {
                //                        min = ind;
                //                    }
                //                    if (value == pricemax.split("|")[0]) {
                //                        max = ind;
                //                    }
                //                });
                //                $(".ranged-slider-ui.normal.price").slider('option', 'values', [min, max]);

                var minparts = selectedFilters["sizemin"].split("|");
                var maxparts = selectedFilters["sizemax"].split("|");
                console.log(minparts);
                console.log(maxparts);
                if ($(".ranged-slider-label.sqfeetinterior").length > 0) {
                    $(".ranged-slider-label.sqfeetinterior").html(minparts[1] + "-" + maxparts[1]);
                    var smin = 0;
                    var smax = sqfeetLookup.length - 1;
                    $.each(sqfeetLookup, function (ind, value) {
                        if (value == minparts[0]) {
                            smin = ind;
                        }
                        if (value == maxparts[0]) {
                            smax = ind;
                        }
                    });
                    $(".ranged-slider-ui.normal.sqfeetinterior").slider('option', 'values', [smin, smax]);
                    console.log("here");

                    $(".sizemin").val(minparts[0] == "0" ? "" : minparts[0]);
                    $(".sizemax").val(maxparts[0] == "999000000" ? "" : maxparts[0]);

                   } else if ($(".ranged-slider-label.sqmeterinterior").length > 0) {


                    var sqmetermin = minparts[0] * 0.092903;
                    var sqmetermax = maxparts[0] * 0.092903;

                    $(".ranged-slider-label.sqmeterinterior").html(minparts[1] + "-" + maxparts[1]);


                    var mmin = 0;
                    var mmax = sqmeterLookup.length - 1;
                    $.each(sqmeterLookup, function (ind, value) {
                        //since we calculating back and forth sometimes the result of calculation is not an exact match 
                        //thats why we do not exactly match value from lookup but allow approximation
                        if (((value - 2) < sqmetermin) && (sqmetermin < (value + 2))) {
                            mmin = ind;
                        }
                        if (((value - 2) < sqmetermax) && (sqmetermax < (value + 2))) {
                            mmax = ind;
                        }
                    });
                    $(".ranged-slider-ui.normal.sqmeterinterior").slider('option', 'values', [mmin, mmax]);
                } 

            } else {

                api.getSearchFilters(function (result) {
                    if (result.Status) {
                        wizardContext = {
                            "title": title,
                            "submitText": "Apply",
                            "showPreview": false,
                            "wrapped": function () {
                                return function (text, render) {
                                    if (render(text) == "Local MLS Listings") {
                                        return "MLS Listings";
                                    } else return render(text);
                                };
                            }
                        };
                        if (title.indexOf("Alert") > -1) {
                            wizardContext["showPreview"] = true;
                            wizardContext["submitText"] = "Add Listing Alert";
                        }
                        //console.log(result.Data.filters);
                        for (var key in result.Data.filters) {
                            if (result.Data.filters.hasOwnProperty(key)) {
                                wizardContext[key.replace(" ", "").replace("_", "").toLowerCase()] = result.Data.filters[key];
                            }
                        }
                        console.log(wizardContext["lotacreage"]);
                        
                        //show customfilters if defined only on Listings view... the campaigns and all are not...

                        if (wizardContext["customfilters"] && title.indexOf("Listings") > -1) {
                            wizardContext["showCustomFilters"] = true;
                        }
                        if (title.indexOf("Listings") > -1) {
                            wizardContext["showOffice"] = true;
                        } else {
                            wizardContext["showOffice"] = false;
                        }

                        initializeModal(callback);
                    }

                }, spinnerTarget, spinnerEle);
            }


        };
        function setWizardDefaults(defaults) {

            var defaultFilterSettings = api.getViewCache("filterDefaults") || {
                "lifestyle": "",
                "propertytype": "",
                "petpolicy": "",
                "beds": "0|0+",
                "baths": "0|0+",
                "keyword": "",
                "si": "address",
                "channel": "",
                "location": "",
                "pricemin": "0|$0",
                "pricemax": "999000000|$Max",
                "sizemin": "0|0 sq.ft.",
                "sizemax": "999000000|Max sq.ft.",
                "openhouse": "",
                "datasourcetype": "",
                "parking": "",
                "lotacreage": "",
                "customfilters": "",
                "areas": "",
                "office":"",
                "agent": "",
                "neighborhood": ""                
            };

            wizardDefaults = $.extend({}, defaultFilterSettings, defaults);
            //console.log($.extend({}, { source: 'filter module - in set default wizzard ' }, wizardDefaults));
            if (defaults["dateavailablefrom"])
                $(".form_datetime[name='dateavailablefrom']").datetimepicker("setDate", new Date(defaults["dateavailablefrom"]));

            if (defaults["dateavailableto"])
                $(".form_datetime[name='dateavailableto']").datetimepicker("setDate", new Date(defaults["dateavailableto"]));


        };
        function initializeModal(callback, options) {
            console.log(wizardContext);
            console.log(wizardDefaults);
            var modal = UIManager.loadModal(
                name,
                wizardContext,
                wizardDefaults,
                function (formData, modalComplete) {
                    modalComplete(formData, false);
                    selectedFilters = getSelectedFilters(formData);
                    callback(selectedFilters);
                }, true);


            if (!modal.loaded) {

                modal.on("click", ".btn-preview", function (e) {
                    var formData = $("#filterListings").serializeObject();
                    selectedFilters = getSelectedFilters(formData);
                    api.saveSessionData("selectedFilters", selectedFilters);
                    window.open('/ListingManager', "_blank");

                });

                modal.on("click", ".remove", function (e) {
                    var ele = $(e.currentTarget).parent();
                    ele.remove();
                });
                modal.on('mousewheel DOMMouseScroll', function (e) {
                    if ($(".form_datetime[name='dateavailablefrom']")) {
                        $(".form_datetime[name='dateavailablefrom']").datetimepicker('hide');
                    }
                    if ($(".form_datetime[name='dateavailableto']")) {
                        $(".form_datetime[name='dateavailableto']").datetimepicker('hide');
                    }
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

            $(".form_datetime[name='dateavailablefrom']").datetimepicker("setStartDate");
            $(".form_datetime[name='dateavailableto']").datetimepicker("setStartDate");

            var tempTop = null;

            $(".form_datetime").datetimepicker().on("show", function (e) {
                var top = modal.height() - ($(".datetimepicker:visible").offset().top + $(".datetimepicker:visible").height());
                if (top < 0) {
                    tempTop = ($(".datetimepicker:visible").offset().top + top) + "px";
                    $(".datetimepicker:visible").css({ 'top': tempTop });
                }
            });
            $(".form_datetime").datetimepicker().on("hide", function (e) {
                tempTop = null;
            });
            //custom event added in application-min.js - 
            $(".form_datetime").datetimepicker().on("placed", function (e) {
                if (tempTop != null) {
                    $(".datetimepicker:visible").css({ 'top': tempTop });
                }
            });

            $('.autocomplete-location').val(null);
            $("#multilocation").html("");


            //this is to make sure that old (single location) filter will open - multilocation saves the filter as array
            //single saved it as flat string value

            var locations = wizardDefaults["location"] || "";
            if (typeof locations == "string" && locations != "") {
                $("#multilocation").append(locationEle(locations, locations.split("|")[1]));
            } else {
                $.each(locations, function (ind, loc) {
                    $("#multilocation").append(locationEle(loc, loc.split("|")[1]));
                });
            }

            $(".autocomplete-location").one("keydown", function () {

                $(".autocomplete-location").autocomplete({
                    source: ajaxSource,
                    minLength: 3,
                    select: function (e, ui) {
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

            $(".formatMoney-min").val(formatMoney(Number(defaultPriceMin), 0, "") == "0" ? "" : formatMoney(Number(defaultPriceMin), 0, ""));
            $(".formatMoney-max").val(formatMoney(Number(defaultPriceMax), 0, "") == "999,000,000" ? "" : formatMoney(Number(defaultPriceMax), 0, ""));

            $(".formatMoney-min").on("keyup", function () {
                if ($(this).val() == '') {
                    updatePrice(0, parseInt($("[name=pricemax]").val().split("|")[0]));
                    return;
                }
                var val = $(this).val().replace(/\D/g, '');
                if (Number(val) != NaN) {
                    $(this).val(formatMoney(Number(val), 0, ""));
                    updatePrice(parseInt(val), parseInt($("[name=pricemax]").val().split("|")[0]));
                }

            });

            $(".formatMoney-max").on("keyup", function () {
                if ($(this).val() == '') {
                    updatePrice(parseInt($("[name=pricemin]").val().split("|")[0]), 999000000);
                    return;
                }
                var val = $(this).val().replace(/\D/g, '');
                if (Number(val) != NaN) {
                    $(this).val(formatMoney(Number(val), 0, ""));
                    updatePrice(parseInt($("[name=pricemin]").val().split("|")[0]), parseInt(val));
                }
            });

            //            var defaultPriceMin = parseInt(wizardDefaults["pricemin"].split("|")[0]);
            //            var defaultPriceMax = parseInt(wizardDefaults["pricemax"].split("|")[0]);
            //            var min = $.inArray(defaultPriceMin, priceLookup);
            //            var max = $.inArray(defaultPriceMax, priceLookup);

            /*            $(".ranged-slider-ui.normal.price").slider({
            range: true,
            min: 0,
            max: priceLookup.length - 1,
            step: 1,
            values: [min, max],
            slide: function (event, ui) {
            updatePriceSliderLabel(ui.values[0], ui.values[1]);
            }
            });
            */
            var defaulSqFeetMin = parseInt(wizardDefaults["sizemin"].split("|")[0]);
            var defaulSqFeetMax = parseInt(wizardDefaults["sizemax"].split("|")[0]);

            console.log(defaulSqFeetMin);
            console.log(defaulSqFeetMax);

            var smin = $.inArray(defaulSqFeetMin, sqfeetLookup);
            var smax = $.inArray(defaulSqFeetMax, sqfeetLookup);

            $(".ranged-slider-ui.normal.sqfeetinterior").slider({
                range: true,
                min: 0,
                max: sqfeetLookup.length - 1,
                step: 1,
                values: [smin, smax],
                slide: function (event, ui) {
                    updateSqFeetSliderLabel(ui.values[0], ui.values[1]);
                }
            });

            var defaulSqMeterMin = Number(wizardDefaults["sizemin"].split("|")[0]) * 0.092903;
            var defaulSqMeterMax = Number(wizardDefaults["sizemax"].split("|")[0]) * 0.092903;
            var mmin = $.inArray(defaulSqMeterMin, sqmeterLookup);
            var mmax = $.inArray(defaulSqMeterMax, sqmeterLookup);

            //console.log(mmin, mmax);
            $(".ranged-slider-ui.normal.sqmeterinterior").slider({
                range: true,
                min: 0,
                max: sqmeterLookup.length - 1,
                step: 1,
                values: [mmin, mmax],
                slide: function (event, ui) {
                    updateSqMeterSliderLabel(ui.values[0], ui.values[1]);
                }
            });

            $(".sizemin").on("keyup", function () {
                if ($(this).val() == '') {
                    updateSize(0, parseInt($("[name=sizemax]").val().split("|")[0]));
                    return;
                }
                var val = $(this).val().replace(/\D/g, '');
                if (Number(val) != NaN) {
                    updateSize(parseInt(val), parseInt($("[name=sizemax]").val().split("|")[0]));
                }

            });
            $(".sizemax").on("keyup", function () {
                if ($(this).val() == '') {
                    updateSize(parseInt($("[name=sizemin]").val().split("|")[0]), 999000000);
                    return;
                }
                var val = $(this).val().replace(/\D/g, '');
                if (Number(val) != NaN) {
                    updateSize(parseInt($("[name=sizemin]").val().split("|")[0]), parseInt(val));
                }
            });

            $(".sizemin").val(defaulSqFeetMin == "0" ? "" : defaulSqFeetMin);
            $(".sizemax").val(defaulSqFeetMax == "999000000" ? "" : defaulSqFeetMax);

            // updatePriceSliderLabel(min, max);
            updatePrice(defaultPriceMin, defaultPriceMax);
            if ($(".ranged-slider-ui.normal.sqfeetinterior").length>0) {
                updateSqFeetSliderLabel(smin, smax);                
            } else if ($(".ranged-slider-ui.normal.sqmeterinterior").length>0) {
                updateSqMeterSliderLabel(smin, smax);
            }
            else {
                updateSize(defaulSqFeetMin, defaulSqFeetMax);
            }   

            modal.modal("show");

        };
        function updateSize(min, max) {
            var sliderLabel = $(".ranged-slider-label.sqfeetinterior");
            sliderLabel.html(formatSqFt(min) + " - " + formatSqFt(max));
            $("[name=sizemin]").val(min + "|" + formatSqFt(min));
            $("[name=sizemax]").val(max + "|" + formatSqFt(max, ""));
        }
        function updatePrice(min, max) {
            var sliderLabel = $(".ranged-slider-label.price");
            sliderLabel.html(nFormatter(min, api.getViewCache("curSymbol")) + " - " + nFormatter(max, api.getViewCache("curSymbol")));
            $("[name=pricemin]").val(min + "|" + nFormatter(min, api.getViewCache("curSymbol")));
            $("[name=pricemax]").val(max + "|" + nFormatter(max, api.getViewCache("curSymbol")));

        };
        function updatePriceSliderLabel(min, max) {
            var sliderLabel = $(".ranged-slider-label.price");
            sliderLabel.html(nFormatter(priceLookup[min], api.getViewCache("curSymbol")) + "-" + nFormatter(priceLookup[max], api.getViewCache("curSymbol")));

        };
        function updateSqFeetSliderLabel(min, max) {
            var sliderLabel = $(".ranged-slider-label.sqfeetinterior");
            sliderLabel.html(formatSqFt(sqfeetLookup[min], api.getViewCache("curSymbol")) + "-" + formatSqFt(sqfeetLookup[max], api.getViewCache("curSymbol")));
        };

        function updateSqMeterSliderLabel(min, max) {
            var sliderLabel = $(".ranged-slider-label.sqmeterinterior");
            sliderLabel.html(formatSqMeter(sqmeterLookup[min]) + "-" + formatSqMeter(sqmeterLookup[max]));
        };

        function locationEle(id, displayValue) {
            var remove = $("<a/>");
            remove.addClass("remove");
            remove.html("<span><i class='icon-remove-sign'></i></span>");

            var ele = $("<span/>");
            ele.data("id", id);
            ele.addClass("tag location");
            ele.html(displayValue);
            ele.append(remove);

            return ele;

        };

        function getSelectedFilters(formData) {
            //locations
            formData = $.extend({}, {
                "lifestyle": "",
                "propertytype": "",
                "petpolicy": "",
                "beds": "0|0+",
                "baths": "0|0+",
                "keyword": "",
                "si": "address",
                "channel": "",
                "location": "",
                "pricemin": "0|$0",
                "pricemax": "999000000|$Max",
                "sizemin": "0|0 sq.ft.",
                "sizemax": "999000000|Max sq.ft.",
                "openhouse": "",
                "datasourcetype": "",
                "parking": "",
                "lotacreage": "",
                "customfilters": "",
                "areas": "",
                "agent": "",
                "neighborhood":""
            }, formData);

            var locations = [];
            console.log($("#multilocation .location"));
            $.each($("#multilocation .location"), function (ind, ele) {
                locations.push($(ele).data("id"));
            });
            formData.location = (locations.length == 0) ? "" : JSON.stringify(locations);

            var min = parseInt($("[name=pricemin]").val().split('|')[0]);
            var max = parseInt($("[name=pricemax]").val().split('|')[0]);
            var temp;
            if (min > max) {
                temp = $("[name=pricemin]").val();
                formData["pricemin"] = $("[name=pricemax]").val();
                formData["pricemax"] = temp;
            }
            //sqfeetmin, sqfeetmax
            var sqfeetmin = wizardDefaults["sizemin"];
            var sqfeetmax = wizardDefaults["sizemax"];

            if ($(".ranged-slider-ui.normal.sqfeetinterior").length > 0) {
                var sqfeetRangeArr = $(".ranged-slider-ui.normal.sqfeetinterior").slider("values");
                sqfeetmin = sqfeetLookup[sqfeetRangeArr[0]];
                sqfeetmin = sqfeetmin + "|" + formatSqFt(sqfeetmin);
                sqfeetmax = sqfeetLookup[sqfeetRangeArr[1]];
                sqfeetmax = sqfeetmax + "|" + formatSqFt(sqfeetmax);
            } else if ($(".ranged-slider-ui.normal.sqmeterinterior").length > 0) {
                var sqmeterRangeArr = $(".ranged-slider-ui.normal.sqmeterinterior").slider("values");
                sqfeetmin = sqmeterLookup[sqmeterRangeArr[0]] / 0.092903;
                sqfeetmin = sqfeetmin + "|" + formatSqMeter(sqmeterLookup[sqmeterRangeArr[0]]);
                sqfeetmax = sqmeterLookup[sqmeterRangeArr[1]] / 0.092903;
                sqfeetmax = sqfeetmax + "|" + formatSqMeter(sqmeterLookup[sqmeterRangeArr[1]]);
            } else {
                sqfeetmin = parseInt($(".sizemin").val());
                sqfeetmax = parseInt($(".sizemax").val());
                sqfeetmin = sqfeetmin + "|" + formatSqFt(sqfeetmin);
                sqfeetmax = sqfeetmax + "|" + formatSqFt(sqfeetmax);                
            }
            formData["sizemin"] = sqfeetmin;
            formData["sizemax"] = sqfeetmax;
            
            if (formData["keyword"] == "") {
                formData["si"] = "";
            }

            var sel = $.extend({}, wizardDefaults,  formData);
            console.log($.extend({}, { 'source': 'filter module - getSelectedFilters' }, sel));
            return sel;
        };



    };
});
