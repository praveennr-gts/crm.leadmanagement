define(["mustache", "uimanager", "api", "mobile", "config", "modals/upload-protected-manager", "modals/deal-manager", "backbone"], function (Mustache, UIManager, api, mobile, config, protectedUpload, dealManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("idDeal", options["id"]);
            this.render(options);
        },

        render: function (options) {
            var data = $.extend(options, { showEdit: api.getUserType() == "Broker" });
            this.$el.html(UIManager.getTemplate({ template: "dealdetail", data: data }));
            UIManager.formatView(this);
            this.getDealData();

            //docs
            $("body").on("mouseover", ".doc", function () {
                $(this).find(".download").show();
            }).on("mouseout", ".doc", function () {
                $(this).find(".download").hide();
            }).on("click", ".doc", function () {
                var iddealfile = $(this).data("id");
                var isPasswordProtected = $(this).data("protected");
                api.getViewCache("file").getFile(iddealfile, isPasswordProtected);
            });

            $("body").on("click", ".btn-addDoc", function () {
                api.getViewCache("file").showFileUpload();
            });

            $("body").on("refresh.protectedUpload", function () {
                api.getViewCache("file").getFiles();
            });

            //end docs


            //End of Add Deal Modal UI


            return this;
        },

        events: {
            "click #btn_editCommission": "addCommission",
            "click #btn_editDeal": "editDeal",
            "click #btn_deleteDeal": "deleteDeal",
            "click .btn-lead-detail": "navigateToDetail"
        },

        getDealData: function () {
            api.getDeal({ "idDeal": api.getViewCache("idDeal"), "forcerefresh": true }, function (result) {
                var agents = [];
                if (result.NameAgentList !== "") agents.push(result.NameAgentList);
                if (result.NameAgentBuy !== "") agents.push(result.NameAgentBuy);
                result.DisplayDealStatus = getKeyByValue(api.getDealStatus(), result.IdDealStatus);
                if (agents.length == 0) agents = "";
                else agents = agents.join(", ");

                result = $.extend({}, result, { Agents: agents, ContractPriceFormatted: formatMoney(result.ContractPrice, 0, "", ",", "$") });
                var dealhtml = UIManager.getTemplate({ path: "misc/", template: "deal", data: result });
                $("#dataDeal").html(dealhtml);
                var file = new protectedUpload({ IdSource: api.getViewCache("idDeal"), IdFileType: FileTypeEnum.DEAL, "displayFilesEle": $("#dataDeal").find("#Docs") });
                api.setViewCache("file", file);
                api.getViewCache("file").getFiles();
            });
        },

        updateSliderLabel: function (val) {
            var price = Number($(".deal-info[name=ContractPrice]").val().replace(/[^0-9\.]+/g, ""));
            var percentage = parseFloat($("#commissionDetails").find("input[name=Commission]").val());
            if (price && percentage) {
                var commissionRateList = (val / 100) * (percentage / 100) * 100;
                var listPrice = commissionRateList / 100 * price;
                var commissionRateBuy = percentage - commissionRateList;
                var buyPrice = commissionRateBuy / 100 * price;

                $(".list-side").find("input[name=CommissionRateList]").val(commissionRateList.toFixed(2));
                $(".list-side").find("input[name=listPrice]").val(listPrice.toFixed(2));
                $(".buy-side").find("input[name=CommissionRateBuy]").val(commissionRateBuy.toFixed(2));
                $(".buy-side").find("input[name=buyPrice]").val(buyPrice.toFixed(2));
            }
        },

        updateCommissionInput: function (name, val) {

            var calculatePer = $.proxy(this.calculatePer, this);
            var calculatePrice = $.proxy(this.calculatePrice, this);
            var inputs;
            var price = Number($(".deal-info[name=ContractPrice]").val().replace(/[^0-9\.]+/g, ""));
            var percentage = parseFloat($("#commissionDetails").find("input[name=Commission]").val());

            switch (name) {
                case "CommissionRateList":
                    inputs = calculatePer(name, val, price, percentage);
                    break;
                case "listPrice":
                    inputs = calculatePrice(name, val, price, percentage);
                    break;
                case "CommissionRateBuy":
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
            var round = function (value) {
                return (Math.round(value * 100) / 100).toFixed(2);
            };
            val = round(val);
            var sidePer = percentage - val;
            var sidePrice1 = val / 100 * price;
            var sidePrice2 = sidePer / 100 * price;
            var sliderVal1 = val / percentage * 100;
            var sliderVal2 = sidePer / percentage * 100;

            if (name == "CommissionRateList") {
                inputs["listPrice"] = round(sidePrice1);
                inputs["CommissionRateBuy"] = round(sidePer);
                inputs["buyPrice"] = round(sidePrice2);
                $(".ranged-slider-ui.commission-slide").slider("option", "value", Math.round(sliderVal1));
            } else if (name == "CommissionRateBuy") {
                inputs["buyPrice"] = round(sidePrice1);
                inputs["CommissionRateList"] = round(sidePer);
                inputs["listPrice"] = round(sidePrice2);
                $(".ranged-slider-ui.commission-slide").slider("option", "value", Math.round(sliderVal2));
            }
            inputs[name] = val;

            return inputs;
        },

        calculatePrice: function (name, val, price, percentage) {
            var inputs = {};
            var round = function (value) {
                return (Math.round(value * 100) / 100).toFixed(2);
            };
            val = round(val);
            var sidePrice = price * percentage / 100 - val;
            var sidePer1 = val / price * 100;
            var sidePer2 = percentage - sidePer1;
            var sliderVal1 = sidePer1 / percentage * 100;
            var sliderVal2 = sidePer2 / percentage * 100;

            if (name == "listPrice") {
                inputs["CommissionRateList"] = round(sidePer1);
                inputs["CommissionRateBuy"] = round(sidePer2);
                inputs["buyPrice"] = round(sidePrice);
                $(".ranged-slider-ui.commission-slide").slider("option", "value", Math.round(sliderVal1));
            } else if (name == "buyPrice") {
                inputs["CommissionRateBuy"] = round(sidePer1);
                inputs["CommissionRateList"] = round(sidePer2);
                inputs["listPrice"] = round(sidePrice);
                $(".ranged-slider-ui.commission-slide").slider("option", "value", Math.round(sliderVal2));
            }
            inputs[name] = val;

            return inputs;
        },

        checkType: function (val) {
            switch (val) {
                case "List":
                case null:
                    $(".agents").hide();
                    $(".buy-agent .uniform").val("");
                    $(".list-agent").show();
                    break;
                case "Buy":
                    $(".agents").hide();
                    $(".list-agent .uniform").val("");
                    $(".buy-agent").show();
                    break;
                case "Both":
                    $(".agents").show();
                    break;
            }
        },

        addCommission: function (e) {
            var getDealData = $.proxy(this.getDealData, this);
            var updateSliderLabel = $.proxy(this.updateSliderLabel, this);
            var updateCommissionInput = $.proxy(this.updateCommissionInput, this);
            var checkType = $.proxy(this.checkType, this);
            
            api.getAgents(function (result) {
                api.getDeal({ "idDeal": api.getViewCache("idDeal") }, function(dealInfo) {
                    var commission = dealInfo.CommissionRateBuy + dealInfo.CommissionRateList;
                    if (commission > 0)
                        dealInfo.Commission = commission;

                    var modal = UIManager.loadModal('modal-add-commission', { "agents": result }, dealInfo,
                        function(formData, modalComplete) {
                            formData["ContractPrice"] = formData["ContractPrice"].replace( /\D/g , '');
                            var params = $.extend({ IdDeal: dealInfo.IdDeal }, formData);
                            //console.log(params);
                            api.updateDeal(params, function(result) {
                                modalComplete(result);
                                if (result.Status) {
                                    getDealData();
                                }
                            });
                        }, true);

                        if (!modal.loaded) {
                            
                            modal.find(".ranged-slider-ui.commission-slide").slider({
                                range: "min",
                                min: 0,
                                max: 100,
                                step: 5,
                                value: 50,
                                slide: function (event, ui) {
                                    updateSliderLabel(ui.value);
                                },
                                stop: function (event, ui) {
                                    updateSliderLabel(ui.value);
                                }
                            });


                            modal.on("change", ".deal-type", function () {
                                checkType($(this).val());
                            });
                            modal.on("keyup", "input[name='Commission']", function () {
                                if (!$(this).validationEngine("validate")) {
                                    var value = $(this).val();
                                    if (value) {
                                        $(".overlay").removeClass("oncover");
                                    } else {
                                        $(".overlay").addClass("oncover");
                                    }
                                }
                                else {
                                    $(".overlay").addClass("oncover");
                                    $(".list-side, .buy-side").find("input").val("");
                                    $(".ranged-slider-ui.commission-slide").slider("option", "value", 0);
                                }
                            });
                            modal.on("change", ".deal-info", function () {
                                // validationEngine returns inversed for fields
                                if (!$(this).validationEngine("validate")) {
                                    var value = $(this).val();

                                    if (value) {
                                        value = parseFloat(value).toFixed(2);
                                        $(this).val(value);

                                        if ($(this).attr("name") == "Commission" && (parseFloat(value) < 0 || parseFloat(value) > 100)) {
                                            $(this).validationEngine("showPrompt", "Percentage must be between 0% - 100%", "load");
                                        }

                                        if ($(".deal-info").not(this).val()) {
                                            $(".overlay").removeClass("oncover");
                                            var sliderValue = $(".ranged-slider-ui.commission-slide").slider("option", "value");
                                            updateSliderLabel(sliderValue);
                                        }
                                    } else {
                                        $(".overlay").addClass("oncover");
                                        $(".list-side, .buy-side").find("input").val("");
                                        $(".ranged-slider-ui.commission-slide").slider("option", "value", 0);
                                    }
                                }
                            });

                            modal.on("change", ".percent-info", function () {
                                if (!$(this).validationEngine("validate")) {
                                    var value = $(this).val();
                                    var commission = parseFloat($(".deal-info[name=Commission]").val());

                                    if (value) {
                                        if (value < 0 || value > commission) {
                                            $(this).validationEngine("showPrompt", "Percentage must be between 0% - " + commission + "%", "load");
                                        } else {
                                            value = parseFloat(value);
                                            var name = $(this).attr("name");
                                            //console.log(value);
                                            updateCommissionInput(name, value);
                                        }
                                    } else {
                                        $(".list-side, .buy-side").find("input").val("");
                                        $(".ranged-slider-ui.commission-slide").slider("option", "value", 0);
                                    }
                                }
                            });

                            modal.on("focusin", ".formatMoney", function () {
                                $(this).val($(this).val().replace(/\D/g, ''));
                            });
                            modal.on("focusout", ".formatMoney", function () {
                                $(this).val(formatMoney($(this).val(), 0, ""));
                            });
                            
                            modal.on("change", ".price-info", function () {
                                if (!$(this).validationEngine("validate")) {
                                    var value = $(this).val();
                                    var commission = parseFloat($(".deal-info[name=Commission]").val());
                                    var price = Number($(".deal-info[name=ContractPrice]").val().replace(/[^0-9\.]+/g, ""));
                                    //console.log(price);
                                    price = price * commission / 100;

                                    if (value) {
                                        if (value < 0 || value > price) {
                                            $(this).validationEngine("showPrompt", "Price must be between 0 - " + price, "load");
                                        } else {
                                            value = parseFloat(value);
                                            var name = $(this).attr("name");
                                            //console.log(value);
                                            updateCommissionInput(name, value);
                                        }
                                    } else {
                                        $(".list-side, .buy-side").find("input").val("");
                                        $(".ranged-slider-ui.commission-slide").slider("option", "value", 0);
                                    }
                                }
                            });


                        }

                        checkType(dealInfo.DealSide);

                        if (commission > 0) {
                            updateCommissionInput("CommissionRateList", dealInfo.CommissionRateList);
                            $(".overlay").removeClass("oncover");
                        } else {
                            $(".overlay").addClass("oncover");
                        }

                        modal.find("input[name=ContractPrice]").val(formatMoney(modal.find("input[name=ContractPrice]").val(), 0, ""));
                        modal.modal("show");
                }
                );
                
               
            });
            // Add Commission Modal UI

            },

        deleteDeal: function () {
            api.deleteDeal({ iddeal: api.getViewCache("idDeal") }, function (result) {
                UIManager.promptResult(result, "Delete Deal", function () {
                    window.setTimeout(function () { UIManager.navigateTo("DealManager"); }, 2000);
                });

            });
        },

        editDeal: function () {
            var getDealData = $.proxy(this.getDealData, this);
            api.getDeal({ "idDeal": api.getViewCache("idDeal")}, function (dealInfo) {
                var settings = {
                    DisplayAddress: dealInfo.DisplayAddress,
                    IdListing: dealInfo.IdListing,
                    PropertyThumbnail: dealInfo.PropertyThumbnail,
                    ListingPrice: formatMoney(dealInfo.ListingPrice, 0, ""),
                    MLSId: dealInfo.MLSId,
                    idlead: dealInfo.IdLead,
                    ContractPrice: formatMoney(dealInfo.ContractPrice, 0, ""),
                    datecreated: dealInfo.DateCreated,
                    iddealstatus: dealInfo.IdDealStatus,
                    source:"dealdetailview"
                };
                dealManager.editDeal(api.getViewCache("idDeal"), settings, getDealData);
            });
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            UIManager.navigateTo("LeadDetail", { id: id }, config.enableGTS);
        }

    });
});