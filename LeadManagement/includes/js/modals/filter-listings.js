define(["uimanager", "api", 'module'], function (UIManager, api, module) {
    return function () {
        var priceLookup = [0, 500, 1000, 1500, 2000, 2500, 3000, 3500, 4000, 5000, 6000, 7000, 8000, 9000, 10000, 100000, 200000, 250000, 300000, 350000, 400000, 450000, 500000, 550000, 600000, 650000, 700000, 750000, 800000, 850000, 900000, 950000, 1000000, 2000000, 3000000, 4000000, 5000000, 6000000, 7000000, 8000000, 9000000, 10000000, 100000000, 999000000];
        var wizardContext = null; //contains ajax filters to load initialy into dropdowns
        var wizardDefaults = { 
            "propertytype": "",
            "beds": "",
            "baths": "",
            "keyword": "",
            "channel": "",
            "location": "",
            "pricemin": "0|$0",
            "pricemax": "999000000|$Max"
        };
        var selectedFilters = {};
        var name = "modal-filter-listings";

        this.remove = function (filterkey, callback) {
            delete selectedFilters[filterkey];
            callback(selectedFilters);
        };

        this.showModal = function (callback) {
            if (wizardContext) {
                selectedFilters = $.extend({}, wizardDefaults, selectedFilters);
                var modal = UIManager.getModal(name, selectedFilters,
                    function (formData, modalComplete) {
                        modalComplete(formData, false);
                        $.extend(selectedFilters, formData);
                        callback(selectedFilters);
                    });
                modal.modal("show");

                if (selectedFilters["location"] == "") {
                    $('.autocomplete-location').val(null);
                }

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
                $(".btn-group .btn").find("input[type='radio']:checked").closest(".btn").button("toggle");

            } else {
                api.getSearchFilters(function (result) {
                    if (result.Status) {
                        wizardContext = {};
                        for (key in result.Data)
                            wizardContext[key.replace(" ", "").toLowerCase()] = result.Data[key];
                        initializeModal(callback);
                    }

                });
            }


        };
        function initializeModal(callback) {

            var modal = UIManager.loadModal(
                name,
                wizardContext,
                {},
                function (formData, modalComplete) {
                    modalComplete(formData, false);
                    $.extend(selectedFilters, formData);
                    callback(selectedFilters);
                });

            $(".autocomplete-location").autocomplete({
                source: function (request, response) {
                    api.getSuggest(request.term, function (data) {
                        response($.map(data, function (item) {
                            return {
                                label: item.Key,
                                value: item.Key,
                                id: item.Value + "|" + item.Key
                            };
                        }));
                    });
                },
                minLength: 3,
                select: function (e, ui) {
                    selectedFilters.location = ui.item.id;
                },
                appendTo: "#suggestBox"
            });

            $(".ranged-slider-ui.normal").slider({
                range: true,
                min: 0,
                max: priceLookup.length - 1,
                step: 1,
                values: [0, priceLookup.length - 1],
                slide: function (event, ui) {
                    updateSliderLabel(ui.values[0], ui.values[1]);
                },
                stop: function (event, ui) {
                    selectedFilters.pricemin = priceLookup[ui.values[0]] + "|" + nFormatter(priceLookup[ui.values[0]]);
                    selectedFilters.pricemax = priceLookup[ui.values[1]] + "|" + nFormatter(priceLookup[ui.values[1]]);
                }
            });
            updateSliderLabel(0, priceLookup.length - 1);

            $(".btn-group").each(function () {
                $(this).children(":first").button("toggle");
            });

            modal.modal("show");

        };

        function updateSliderLabel(min, max) {
            $(".ranged-slider-label").html(nFormatter(priceLookup[min]) + "-" + nFormatter(priceLookup[max]));
        };

    };
});
