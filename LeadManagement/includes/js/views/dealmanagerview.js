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
                    //dummy data
                    //                    var result = [{ DisplayAddress: "706 Dixie Avenue, MACON, GA, 31206",
                    //                        DealSide: "List",
                    //                        IdAgentList: "1",
                    //                        NameAgentList: "Benjamin Welch",
                    //                        IdAgentBuy: "",
                    //                        NameAgentBuy: "",
                    //                        DateCreated: "9/22/2014",
                    //                        ContractPrice: "13,900.00",
                    //                        IdListing: "258-l-1788-5321371"
                    //                    },
                    //                        { DisplayAddress: "371 Sarah Lane, LAWRENCEVILLE, GA, 30046", DealSide: "Buy", ListAgent: "", NameAgentList: "", IdAgentBuy: "2", NameAgentBuy: "Maisie Thompson", DateCreated: "1/18/2015", ContractPrice: "224,950.00", IdListing: "258-l-1788-5253300" }, { DisplayAddress: "3835 Plumcrest RD SE, SMYRNA, GA, 30082", DealSide: "Both", IdAgentList: "1", NameAgentList: "Erin Yocom", IdAgentBuy: "3", NameAgentBuy: "Gordon Obarski", DateCreated: "12/20/2014", ContractPrice: "264,750.00", IdListing: "258-l-1788-5321372"}];
                    //                  
                    api.getDeals({ }, function(result) {
                        api.setViewCache("dealsLookup", result);
                        callback({ "data": result });
                    });
                    
                },
                "columns": [
                    { "data": "DisplayAddress" },
                    { "data": "DealSide", "width": "80px" },
                    { "data": null },
                    { "data": "DateCreated", "width": "220px" },
                    { "data": "ContractPrice" },
                    { "data": "IdListing", "width": "80px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [1, 2, 3, 4, 5] },
                    { "className": "center", "targets": [5] }
                ],
                "rowCallback": function (nRow, aData) {
                    var agents = [];
                    if (aData.NameAgentList !== "") agents.push(aData.NameAgentList);
                    if (aData.NameAgentBuy !== "") agents.push(aData.NameAgentBuy);
                    if (agents.length == 0) agents = "";
                    else agents = agents.join(", ");
                    $('td:eq(2)', nRow).html(agents);

                    var actionhtml = "<button class='tip btn btn-blue commission' title='Commission' data-id='" + aData.IdListing + "'><i class='icon-edit'></i></button>";
                    $('td:eq(5)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myDeals .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');

            // lead will be returned from api call, these two functions could be grouped together
            api.getAgents(function (result) {
                //console.log(result);
                UIManager.loadModal('modal-add-commission', { "agents": result });
            });

            api.getLeads({ "mode": 0 }, function (result) {
                UIManager.loadModal('modal-add-deal', { leads: result });
            });


            $(".ranged-slider-ui.commission-slide").slider({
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

            $(".form_datetime").datetimepicker({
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

            $("#tableFilter").on('keyup change', 'input', function () {
                oTable.column(0).search(this.value).draw();
            });

            // Add Commission Modal UI
            $("body").on("change", ".deal-type", function () {
                checkType($(this).val());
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

                        var listingdata = "";
                        $.each(listings, function (ind, listing) {
                            listingdata += ("<li class='listing' data-idlisting='" + listing.IdListing + "' data-mlsid='" + listing.IdMLS + "' data-listingprice='" + listing.PriceUnformatted + "'><a>" + listing.AddressDisplay + "</a></li>");
                        });
                        if (listingdata.length > 0) {
                            $(".add-listing").find("input").val("").end().hide();
                            $(".search-listing").find(".form-group").html("<ul>" + listingdata + "</ul>").end().show();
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
                return deal.IdListing == id;
            });
            //console.log(dealInfo[0]);
            var modal = UIManager.getModal(
                'modal-add-commission',
                dealInfo[0],
                function (formData, modalComplete) {
                    console.log(formData);
                }
            );

            if (dealInfo[0].DealSide !== "") {
                checkType(dealInfo[0].DealSide);
            }
            modal.find(".overlay").addClass("oncover");
            modal.find("input[name=Commission]").val("");
            modal.find(".ranged-slider-ui.commission-slide").slider("option", "value", 0);
            modal.find(".percent-info, .price-info").val("");
            modal.modal("show");
        },

        updateSliderLabel: function (val) {
            var price = Number($(".deal-info[name=ContractPrice]").val().replace(/[^0-9\.]+/g, ""));
            var percentage = parseFloat($("#commissionDetails").find("input[name=Commission]").val());
            if (price && percentage) {
                var listPer = (val / 100) * (percentage / 100) * 100;
                var listPrice = listPer / 100 * price;
                var buyPer = percentage - listPer;
                var buyPrice = buyPer / 100 * price;

                $(".list-side").find("input[name=listPer]").val(listPer.toFixed(2));
                $(".list-side").find("input[name=listPrice]").val(listPrice.toFixed(2));
                $(".buy-side").find("input[name=buyPer]").val(buyPer.toFixed(2));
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
            var round = function (value) {
                return (Math.round(value * 100) / 100).toFixed(2);
            };
            val = round(val);
            var sidePer = percentage - val;
            var sidePrice1 = val / 100 * price;
            var sidePrice2 = sidePer / 100 * price;
            var sliderVal1 = val / percentage * 100;
            var sliderVal2 = sidePer / percentage * 100;

            if (name == "listPer") {
                inputs["listPrice"] = round(sidePrice1);
                inputs["buyPer"] = round(sidePer);
                inputs["buyPrice"] = round(sidePrice2);
                $(".ranged-slider-ui.commission-slide").slider("option", "value", Math.round(sliderVal1));
            } else if (name == "buyPer") {
                inputs["buyPrice"] = round(sidePrice1);
                inputs["listPer"] = round(sidePer);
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
                inputs["listPer"] = round(sidePer1);
                inputs["buyPer"] = round(sidePer2);
                inputs["buyPrice"] = round(sidePrice);
                $(".ranged-slider-ui.commission-slide").slider("option", "value", Math.round(sliderVal1));
            } else if (name == "buyPrice") {
                inputs["buyPer"] = round(sidePer1);
                inputs["listPer"] = round(sidePer2);
                inputs["listPrice"] = round(sidePrice);
                $(".ranged-slider-ui.commission-slide").slider("option", "value", Math.round(sliderVal2));
            }
            inputs[name] = val;

            return inputs;
        },

        checkType: function (val) {
            switch (val) {
                case "List":
                    $(".agents").hide();
                    $(".list-agent").show();
                    break;
                case "Buy":
                    $(".agents").hide();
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
                { displayaddress: "", idlead: "", contractprice: "", datecreated: "" },
                function (formData, modalComplete) {
                    console.log(formData);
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