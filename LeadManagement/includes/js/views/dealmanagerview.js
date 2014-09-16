define(["uimanager", "api", "mobile", "config", "backbone"], function (UIManager, api, mobile, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            } else {
                this.renderBrowser(options);
            }
            return this;
        },

        events: {
            "click .commission": "addCommission",
            "click #btnAdd": "addDeal"
        },

        renderMobile: function (options) {
            //TODO
        },

        renderBrowser: function (options) {
            var updateSliderLabel = $.proxy(this.updateSliderLabel, this);
            var updateCommissionInput = $.proxy(this.updateCommissionInput, this);
            var checkType = $.proxy(this.checkType, this);
            var startDate = getTodayDate("yyyy-mm-dd");

            this.$el.html(UIManager.getTemplate({ template: "dealmanager", data: options }));
            UIManager.formatView(this);

            var oTable = this.$("#myDeals table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getDeals({}, function (result) {
                        api.setViewCache("dealsLookup", result);
                        callback({ "data": result });
                    });
                },
                "columns": [
                    { "data": "LeadName" },
                    { "data": "DisplayAddress" },
                    { "data": "DealSide", "width": "80px" },
                    { "data": null },
                    { "data": "DateCreated" },
                    { "data": "ContractPrice" },
                    { "data": "IdDeal", "width": "80px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [6] },
                    { "className": "center", "targets": [6] }
                ],
                "rowCallback": function (nRow, aData) {
                    var agents = [];
                    if (aData.NameAgentList !== "") agents.push(aData.NameAgentList);
                    if (aData.NameAgentBuy !== "") agents.push(aData.NameAgentBuy);
                    if (agents.length == 0) agents = "";
                    else agents = agents.join(", ");
                    $('td:eq(3)', nRow).html(agents);
                    $('td:eq(5)', nRow).html(formatMoney(aData.ContractPrice, 0, "", ",", "$")); //format with no decimal digits
                    var actionhtml = "<button class='tip btn btn-blue commission' title='Commission' data-id='" + aData.IdDeal + "'><i class='icon-edit'></i></button>";
                    $('td:eq(6)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myDeals .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');

            api.getAgents(function (result) {
                //console.log(result);
                var modal = UIManager.loadModal('modal-add-commission', { "agents": result });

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

            });

            api.getLeads({ "mode": 0 }, function (result) {
                var modal = UIManager.loadModal('modal-add-deal', { leads: result });

                modal.find(".form_datetime").datetimepicker({
                    format: "m/d/yyyy",
                    autoclose: true,
                    startView: "month",
                    minView: "month",
                    maxView: "month",
                    todayBtn: true,
                    minuteStep: 15,
                    startDate: startDate,
                    pickerPosition: "bottom-left"
                });
            });

            $("#tableFilter").on('keyup change', 'input', function () {
                oTable.column(1).search(this.value).draw();
            });

            // Add Commission Modal UI
            $("body").on("change", ".deal-type", function () {
                checkType($(this).val());
            });
            $("body").on("keyup", "input[name='Commission']", function () {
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
            $("body").on("change", ".deal-info", function () {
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

            $("body").on("change", ".percent-info", function () {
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

            $("body").on("focusin", ".formatMoney", function () {
                $(this).val($(this).val().replace(/\D/g, ''));
            });
            $("body").on("focusout", ".formatMoney", function () {
                $(this).val(formatMoney($(this).val(), 0, ""));
            });

            $("body").on("change", ".price-info", function () {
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
            //End of Add Commission Modal UI

            //Add Deal Modal UI
            $("body").on("click", ".btn-search", function () {
                var value = $(".address").val();

                if (value) {

                    api.getListings({ keyword: value }, function (listings) {
                        if (listings.length == 0) $(".search-listing").find(".form-group").html("<p>No matching listings found.</p>").end().show();
                        else {
                            var listingdata = "";
                            $.each(listings, function (ind, listing) {
                                listingdata += ("<li class='listing' data-idlisting='" + listing.IdListing + "' data-mlsid='" + listing.IdMLS + "' data-listingprice='" + listing.PriceUnformatted + "'><a>" + listing.AddressDisplay + "</a></li>");
                            });
                            if (listingdata.length > 0) {
                                $(".add-listing").find("input").val("").end().hide();
                                $(".search-listing").find(".form-group").html("<ul>" + listingdata + "</ul>").end().show();
                            }
                        }
                    });
                }
            });

            $("body").on("click", ".listing", function () {
                $(".address").val($(this).text());
                $(".search-listing").find(".form-group").empty().end().hide();

                $("input[name=IdListing]").val($(this).data("idlisting"));
                $("input[name=DisplayAddress]").val($(this).text());
                $("input[name=ListingPrice]").val($(this).data("listingprice"));
                $("input[name=MLSId]").val($(this).data("mlsid"));
            });

            $("body").on("click", ".btn-new", function () {
                $(".address").val("");
                $("input[name=IdListing]").val("");
                $("input[name=DisplayAddress]").val("");
                $("input[name=ListingPrice]").val("");
                $("input[name=MLSId]").val("");
                $(".search-listing").find(".form-group").empty().end().hide();
                $(".add-listing").show();
            });
            //End of Add Deal Modal UI
        },

        addCommission: function (e) {
            var checkType = $.proxy(this.checkType, this);
            var id = $(e.currentTarget).data("id");
            var dealInfo = $.grep(api.getViewCache("dealsLookup"), function (deal) {
                return deal.IdDeal == id;
            });
            console.log(dealInfo[0]);

            var modal = UIManager.getModal(
                'modal-add-commission',
                dealInfo[0],
                function (formData, modalComplete) {
                    formData["ContractPrice"] = formData["ContractPrice"].replace(/\D/g, '');
                    var params = $.extend({ IdDeal: dealInfo[0].IdDeal }, formData);
                    console.log(params);
                    api.updateDeal(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            var oTable = $("#myDeals table").DataTable();
                            oTable.ajax.reload();
                        }
                    });
                }
            );

            checkType(dealInfo[0].DealSide);
            modal.find(".overlay").addClass("oncover");
            modal.find("input[name=Commission]").val(dealInfo[0].CommissionRateBuy + dealInfo[0].CommissionRateList);

            $(".overlay").removeClass("oncover");

            //modal.find(".ranged-slider-ui.commission-slide").slider("option", "value", 0);
            //modal.find(".percent-info, .price-info").val("");

            this.updateCommissionInput("CommissionRateList", dealInfo[0].CommissionRateList);

            modal.find("input[name=ContractPrice]").val(formatMoney(modal.find("input[name=ContractPrice]").val(), 0, ""));
            modal.modal("show");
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

        addDeal: function () {
            var modal = UIManager.getModal(
                'modal-add-deal',
                { DisplayAddress: "", address: "", IdListing: "", ListingPrice: "", MLSId: "", idlead: "", ContractPrice: "", datecreated: "" },
                function (formData, modalComplete) {
                    //console.log(formData);
                    api.addDeal(formData, function (data) {
                        modalComplete(data);
                        if (data.Status) {
                            var oTable = $("#myDeals table").DataTable();
                            oTable.ajax.reload();
                        }

                    });
                }
            );

            modal.find(".search-listing").find(".form-group").empty().end().hide();
            modal.find(".add-listing").find("input").val("").end().hide();
            modal.modal("show");
        }

    });
});