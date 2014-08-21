define(["mustache", "uimanager", "api", "mobile", "config", "modals/showing-manager", "modals/upload-protected-manager", "backbone"], function (Mustache, UIManager, api, mobile, config, showingManager, protectedUpload) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("idListing", options["id"]);
            api.setViewCache("sumDoc", 0);
            this.render(options);
        },

        render: function (options) {
            var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];
            var loadRowData = $.proxy(this.loadRowData, this);
            var updateSliderLabel = $.proxy(this.updateSliderLabel, this);
            var updateCommissionInput = $.proxy(this.updateCommissionInput, this);

            this.$el.html(UIManager.getTemplate({ template: "listingdetail", data: options }));
            UIManager.formatView(this);

            api.getListing({ "idlisting": api.getViewCache("idListing") }, function (listingResult) {
                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: listingResult });
                $("#dataListing").html(listinghtml);
                var file = new protectedUpload({ IdSource: api.getViewCache("idListing"), IdFileType: FileTypeEnum.LISTING, "displayFilesEle": $("#dataListing").find("#Docs") });
                api.setViewCache("file", file);
                api.getViewCache("file").getFiles();
                showingManager.render($("#dataListing"), api.getViewCache("idListing"));
            });

            UIManager.loadModal('modal-add-deal');

            $(".ranged-slider-ui.commission-slide").slider({
                range: "min",
                min: 0,
                max: 100,
                step: 1,
                value: 50,
                slide: function (event, ui) {
                    updateSliderLabel(ui.value);
                },
                stop: function (event, ui) {
                    updateSliderLabel(ui.value);
                }
            });

            $("body").on("change", "#Start", function () {
                var value = $(this).val();
                var index = timeArr.indexOf(value);

                $("#End option").removeAttr("disabled").removeAttr("selected");
                for (var i = 0; i < index + 1; i++) {
                    $("#End option").eq(i).attr("disabled", "disabled");
                }
                if (index == ($("#End option").length - 1)) $("#End option").eq(0).removeAttr('disabled').attr('selected', 'selected');
                else $("#End option").eq(index + 1).attr('selected', 'selected');

                $.uniform.update(".uniform");
            });


            $("body").on("mouseover", ".doc", function () {
                $(this).find(".download").show();
            }).on("mouseout", ".doc", function () {
                $(this).find(".download").hide();
            }).on("click", ".doc", function () {
                var idlistingfile = $(this).data("id");
                var isPasswordProtected = $(this).data("protected");
                api.getViewCache("file").getFile(idlistingfile, isPasswordProtected);
            });

            $("body").on("click", ".btn-addDoc", function () {
                api.getViewCache("file").showFileUpload();
            });

            $("body").on("refresh.protectedUpload", function () {
                api.getViewCache("file").getFiles();
            });

            $("body").on("change", ".deal-type", function () {
                var value = $(this).val();

                switch (value) {
                    case "1":
                        $(".agents").hide();
                        $(".list-agent").show();
                        break;
                    case "2":
                        $(".agents").hide();
                        $(".buy-agent").show();
                        break;
                    case "3":
                        $(".agents").show();
                        break;
                }
            });

            $("body").on("keyup", ".deal-info", function () {
                // validationEngine returns inversed for fields
                if (!$(this).validationEngine("validate")) {
                    var value = $(this).val();

                    if (!value || !$(".deal-info").not(this).val()) {
                        $(".overlay").addClass("oncover");
                        $(".list-side, .buy-side").find("input").val("");
                        $(".ranged-slider-ui.commission-slide").slider("option", "value", 0);
                    }
                    else {
                        if ($(this).attr("name") == "commission" && (parseFloat(value) < 0 || parseFloat(value) > 100)) {
                            $(this).validationEngine("showPrompt", "Percentage must be between 0% - 100%", "load");
                            $(".overlay").addClass("oncover");
                            $(".list-side, .buy-side").find("input").val("");
                            $(".ranged-slider-ui.commission-slide").slider("option", "value", 0);
                        } else {
                            $(".overlay").removeClass("oncover");

                            if (value.indexOf(".") > 0 && value.split(".")[1].length > 2) {
                                value = parseFloat(value).toFixed(2);
                                $(this).val(value);
                            }

                            var sliderValue = $(".ranged-slider-ui.commission-slide").slider("option", "value");
                            updateSliderLabel(sliderValue);
                        }
                    }
                }
            });

            $("body").on("keyup", ".percent-info", function () {
                if (!$(this).validationEngine("validate")) {
                    var value = parseFloat($(this).val());
                    var commission = parseFloat($(".deal-info[name=commission]").val());

                    if (value < 0 || value > commission) {
                        $(this).validationEngine("showPrompt", "Percentage must be between 0% - " + commission + "%", "load");
                    } else {
                        if (value) {
                            var name = $(this).attr("name");

                            if (value.toString().indexOf(".") > 0 && value.toString().split(".")[1].length > 2) {
                                value = parseFloat(value.toFixed(2));
                            }
                            updateCommissionInput(name, value);
                            //console.log(value);
                        }
                    }
                }
            });

            $("body").on("keyup", ".price-info", function () {
                if (!$(this).validationEngine("validate")) {
                    var value = parseFloat($(this).val());
                    var commission = parseFloat($(".deal-info[name=commission]").val());
                    var price = parseFloat($(".deal-info[name=dealPrice]").val());
                    price = price * commission / 100;

                    if (value < 0 || value > price) {
                        $(this).validationEngine("showPrompt", "Price must be between 0 - " + price, "load");
                    } else {
                        if (value) {
                            var name = $(this).attr("name");

                            if (value.toString().indexOf(".") > 0 && value.toString().split(".")[1].length > 2) {
                                value = parseFloat(value.toFixed(2));
                            }
                            updateCommissionInput(name, value);
                            //console.log(value);
                        }
                    }
                }
            });

            return this;
        },

        events: {
            "click #btn_addShowing": "processShowing",
            "click .btn-editShowing": "editShowing",
            "click #btn_editInstruct": "editInstruct",
            "click #btn_addDeal": "addDeal"
        },

        processShowing: function () {
            showingManager.showAddShowing();
        },

        editShowing: function (e) {
            var id = $(e.currentTarget).data("id");
            showingManager.editShowing(id);
        },

        editInstruct: function () {
            showingManager.editInstruct();
        },

        addDeal: function () {
            var modal = UIManager.getModal(
                'modal-add-deal',
                { "dealType": "1", "dealPrice": "", "commission": "", "listPer": "", "listPrice": "", "buyPer": "", "buyPrice": "", "listAgent": "", "buyAgent": "" },
                function (formData, modalComplete) {
                    console.log(formData);
                }
            );
            modal.find(".agents").hide();
            modal.find(".list-agent").show();
            modal.find(".overlay").addClass("oncover");
            $(".ranged-slider-ui.commission-slide").slider("option", "value", 0);
            modal.modal("show");
        },

        updateSliderLabel: function (val) {
            var price = parseFloat($("#dealDetails").find("input[name=dealPrice]").val());
            var percentage = parseFloat($("#dealDetails").find("input[name=commission]").val());
            var listPer = (val / 100) * (percentage / 100) * 100;
            var listPrice = listPer / 100 * price;
            var buyPer = percentage - listPer;
            var buyPrice = buyPer / 100 * price;

            $(".list-side").find("input[name=listPer]").val(listPer.toFixed(2));
            $(".list-side").find("input[name=listPrice]").val(listPrice.toFixed(2));
            $(".buy-side").find("input[name=buyPer]").val(buyPer.toFixed(2));
            $(".buy-side").find("input[name=buyPrice]").val(buyPrice.toFixed(2));
        },

        updateCommissionInput: function (name, val) {
            var calculatePer = $.proxy(this.calculatePer, this);
            var calculatePrice = $.proxy(this.calculatePrice, this);
            var inputs;
            var price = parseFloat($("#dealDetails").find("input[name=dealPrice]").val());
            var percentage = parseFloat($("#dealDetails").find("input[name=commission]").val());

            switch (name) {
                case "listPer":
                    inputs = calculatePer(name, val, price, percentage);
                    break;
                case "listPrice":
                    inputs = calculatePrice(name, val, price, percentage);
                    break;
                case "buyPer":
                    inputs = calculatePer(name, val, price, percentage);
                    break;
                case "buyPrice":
                    inputs = calculatePrice(name, val, price, percentage);
                    break;
            }
            //console.log(inputs);

            for (var key in inputs) {
                $("input[name=" + key + "]").val(inputs[key]);
            }
        },

        calculatePer: function (name, val, price, percentage) {
            var inputs = {};
            var sidePer = percentage - val;
            var sidePrice1 = val / 100 * price;
            var sidePrice2 = sidePer / 100 * price;
            var sliderVal1 = val / percentage * 100;
            var sliderVal2 = sidePer / percentage * 100;
            var round = function (value) {
                return Math.round(value * 100) / 100;
            };

            if (name == "listPer") {
                inputs["listPrice"] = round(sidePrice1);
                inputs["buyPer"] = round(sidePer);
                inputs["buyPrice"] = round(sidePrice2);
                $(".ranged-slider-ui.commission-slide").slider("option", "value", sliderVal1.toFixed());
            } else if (name == "buyPer") {
                inputs["buyPrice"] = round(sidePrice1);
                inputs["listPer"] = round(sidePer);
                inputs["listPrice"] = round(sidePrice2);
                $(".ranged-slider-ui.commission-slide").slider("option", "value", sliderVal2.toFixed());
            }
            inputs[name] = val;

            return inputs;
        },

        calculatePrice: function (name, val, price, percentage) {
            var inputs = {};
            var sidePrice = price * percentage / 100 - val;
            var sidePer1 = val / price * 100;
            var sidePer2 = percentage - sidePer1;
            var sliderVal1 = sidePer1 / percentage * 100;
            var sliderVal2 = sidePer2 / percentage * 100;
            var round = function (value) {
                return Math.round(value * 100) / 100;
            };

            if (name == "listPrice") {
                inputs["listPer"] = round(sidePer1);
                inputs["buyPer"] = round(sidePer2);
                inputs["buyPrice"] = round(sidePrice);
                $(".ranged-slider-ui.commission-slide").slider("option", "value", sliderVal1.toFixed());
            } else if (name == "buyPrice") {
                inputs["buyPer"] = round(sidePer1);
                inputs["listPer"] = round(sidePer2);
                inputs["listPrice"] = round(sidePrice);
                $(".ranged-slider-ui.commission-slide").slider("option", "value", sliderVal2.toFixed());
            }
            inputs[name] = val;

            return inputs;
        }

    });
});