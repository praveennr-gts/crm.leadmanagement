define(["uimanager", "api", 'module'], function (UIManager, api, module) {
    var filter = function (name, defaults) {
        var priceLookup = [0, 500, 1000, 1500, 2000, 2500, 3000, 3500, 4000, 5000, 6000, 7000, 8000, 9000, 10000, 100000, 200000, 250000, 300000, 350000, 400000, 450000, 500000, 550000, 600000, 650000, 700000, 750000, 800000, 850000, 900000, 950000, 1000000, 2000000, 3000000, 4000000, 5000000, 6000000, 7000000, 8000000, 9000000, 10000000, 100000000, 999000000];
        var wizardContext = null; //contains ajax filters to load initialy into dropdowns
        var wizardName = name;
        var wizardDefaults = defaults;
        var selectedFilters = {};

        //default options but we can pass more options I guess to extend these (later :) )
        var wizardOptions = {
            buttons: {
                submitText: "Apply",
                submittingText: "Applying..."
            }
        };

        this.remove = function (filterkey, callback) {
            delete selectedFilters[filterkey];
            callback(selectedFilters);
        };

        this.showWizard = function (callback) {
            if (wizardContext) {
                selectedFilters = $.extend({}, wizardDefaults, selectedFilters);
                UIManager.getWizard(name, selectedFilters).show();

                
                if (selectedFilters ["location"]=="") {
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
            } else {
                api.getSearchFilters(function (result) {
                    if (result.Status) {
                        wizardContext = {};
                        for (key in result.Data)
                            wizardContext[key.replace(" ", "").toLowerCase()] = result.Data[key];
                        initializeWizard(callback);
                    }
                });
            }


        };

        function initializeWizard(callback) {
            var wizardModal = UIManager.loadWizard(wizardName, wizardContext, wizardOptions);

            wizardModal.on("submit", function (wizard) {
                var form = wizardModal.el.find("form");
                var data = form.serializeObject();

                wizard.submitSuccess();
                wizard.hideButtons();
                wizard.updateProgressBar(0);
                wizard.reset();
                wizard.hide();

                $.extend(selectedFilters, data);
                console.log("applying filters...");
                console.log(selectedFilters);
                callback(selectedFilters);
            });

            //setting autocomplete on the wizard if class exists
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
                }
            });

            var formSelecterClassName = "." + wizardName;
            $(".autocomplete-location").autocomplete("option", "appendTo", formSelecterClassName);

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

            wizardModal.show();
        };

        function updateSliderLabel(min, max) {
            $(".ranged-slider-label").html(nFormatter(priceLookup[min]) + "-" + nFormatter(priceLookup[max]));
        }

    };
    return filter;
});
