define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {

            this.selectedListingIds = [];
            this.leads = [];
            this.listingsLookup = [];
            this.selectedFilters = {};
            this.filtersLookup = null;
            this.filterWizardDefaults = { "location": "", "propertytype": "", "beds": "", baths: "", "keyword": "", pricemin: "0", pricemax: "999000000", channel: "" };
            this.templates = [  { id: 0, name: "Default" },
                                { id: 1, name: "For Sale" },
                                { id: 2, name: "For Rent" },
                                { id: 3, name: "Just Listed" },
                                { id: 4, name: "Open House" },
                                { id: 5, name: "Price Reduced"}];
            
            this.priceLookup = [0, 500, 1000, 1500, 2000, 2500, 3000, 3500, 4000, 5000, 6000, 7000, 8000, 9000, 10000, 100000, 200000, 250000, 300000, 350000, 400000, 450000, 500000, 550000, 600000, 650000, 700000, 750000, 800000, 850000, 900000, 950000, 1000000, 2000000, 3000000, 4000000, 5000000, 6000000, 7000000, 8000000, 9000000, 10000000, 100000000, 999000000],
            
            
            this.render(options);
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
        events: {
            "click .icheck": "toggleCheck",
            "click .checkRow": "toggleCheckRow",
            "click #btn_drip": "dripEmailWizzard",
            "click #btn_checkAll": "toggleCheckAll",
            "click #btn_filter": "showFilterListingsWizard",
            "click .filter": "removeFilter"
        },
        renderBrowser: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "listingmanager", data: options }));

            UIManager.formatView(this);
            $('#myListings tr').click(function () {
                $(this).toggleClass('row_selected');
            });

            var loadRowData = $.proxy(this.loadRowData, this);
            var callback = $.proxy(function (result, fnCallback) {
                this.listingsLookup = result;
                fnCallback({ "aaData": result });
            }, this);

            var myListings = $("#myListings table").dataTable({
                "bJQueryUI": false,
                "bAutoWidth": false,
                "bLengthChange": false,
                "oLanguage": { "sLoadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "sEmptyTable": "<span> No records found ...</span>"
                },
                "sPaginationType": "full_numbers",
                "sDom": "<\"table-header\">t<\"table-footer\"ip>",
                "sAjaxSource": "",
                "fnServerData": function (sSource, aoData, fnCallback) {
                    var data = $("#filters").data("filters");
                    api.getListings(data, function (result) {
                        callback(result, fnCallback);
                    });
                },
                "aoColumns": [
                    { "mData": null, "sWidth": "40px" },
                    { "mData": "PropertyThumbnail", "sWidth": "84px" },
                    { "mData": "AddressDisplay" },
                    { "mData": "DecodePropertyType", "sWidth": "150px" },
                    { "mData": "Price", "sWidth": "150px" },
                    { "mData": "Bedroom", "sWidth": "70px" },
                    { "mData": "BathsFull", "sWidth": "80px" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [] },
                    { "bSortable": false, "aTargets": [] },
                    { "sClass": "center", "aTargets": [] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    loadRowData(nRow, aData, options.isMobile);
                }
            });

            $("#myListings .table-header").append("<button class='btn btn-gold'  style='margin:15px 0px;' id='btn_filter'><i class='icon-filter'></i> Filter Listings</button>");
            $("#myListings .table-header").append("<span id='filters'/>");
            var onResize = function () { UIManager.resizeTables(myListings, [1, 3, 4, 5, 6]); };
            $(window).bind("resize", onResize);
            onResize();

            this.initDripEmailWizard();
            UIManager.formatView(this);
        },

        renderMobile: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "listingmanager", data: options }));

            UIManager.formatView(this);
            $('#myListings tr').click(function () {
                $(this).toggleClass('row_selected');
            });

            var loadRowData = $.proxy(this.loadRowData, this);

            var callback = $.proxy(function (result, fnCallback) {
                this.listingsLookup = result;
                fnCallback({ "aaData": result });
            }, this);

            var myListings = $("#myListings table").dataTable({
                "bJQueryUI": false,
                "bAutoWidth": false,
                "bLengthChange": false,
                "oLanguage": { "sLoadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "sEmptyTable": "<span> No records found ...</span>"
                },
                "sPaginationType": "full_numbers",
                "sDom": "<\"table-header\"fl>t<\"table-footer\"ip>",
                "sAjaxSource": "",
                "fnServerData": function (sSource, aoData, fnCallback) {
                    var data = $("#filters").data("filters");
                    api.getListings(data, function (result) {
                        callback(result, fnCallback);
                    });
                },
                "aoColumns": [
                    { "mData": null, "sWidth": "40px" },
                    { "mData": "AddressDisplay" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [] },
                    { "bSortable": false, "aTargets": [] },
                    { "sClass": "center", "aTargets": [] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    loadRowData(nRow, aData, options.isMobile);
                }
            });

            this.initDripEmailWizard();
            UIManager.formatView(this);
        },
        
        loadRowData: function (nRow, aData, isMobile) {
            var checked = "";

            var found = $.grep(this.selectedListingIds, function (e) { return e == aData.IdListing; });
            if (found.length > 0) {
                checked = " checked ";
            }

            $('td:eq(0)', nRow).html('<input type="checkbox" ' + checked + ' class="icheck" id="' + aData.IdListing + '" data-address="' + aData.AddressDisplay
                + '"/>');

            if (isMobile) {
                $(nRow).addClass("checkRow");
                $('td:eq(1)', nRow).html(aData.AddressDisplay);
            } else {

                if ($('td', nRow).length == 2) {
                    $('td:eq(1)', nRow).html('<a style="text-decoration:underline" class="text-info" href="' + aData.SeoURL + '" target="_blank">' + aData.AddressDisplay + '</a>');
                }
                else {

                    if (aData.PropertyThumbnail == "") {
                        $('td:eq(1)', nRow).html('<div class="no-image"><i class="icon-picture icon-4x"></i></div>');
                    } else {
                        $('td:eq(1)', nRow).html('<img src="' + aData.PropertyThumbnail + '" class="thumb">');
                    }
                    $('td:eq(2)', nRow).html('<a style="text-decoration:underline" class="text-info" href="' + aData.SeoURL + '" target="_blank">' + aData.AddressDisplay + '</a>');
                    $('td:eq(3)', nRow).html(aData.DecodePropertyType);
                    $('td:eq(4)', nRow).html(aData.Price);
                    $('td:eq(5)', nRow).html(aData.Bedroom);
                    $('td:eq(6)', nRow).html(aData.BathsFull);
                }

            }
        },
        //FUNCTIONS RELATED TO FILTER WIZARD
        initFilterListingsWizard: function () {
            var options = { buttons: {
                submitText: "Apply",
                submittingText: "Applying..."
            }
            };

            var wizardModal = UIManager.loadWizard("wizard-filter-listings", this.filtersLookup, options);

            wizardModal.on("submit", $.proxy(function (wizard) {
                var form = wizardModal.el.find("form");
                var data = form.serializeObject();

                wizard.submitSuccess();
                wizard.hideButtons();
                wizard.updateProgressBar(0);

                wizard.reset();
                wizard.hide();

                this.filterDataCallback(data);
            }, this));

            return wizardModal;
        },
        showFilterListingsWizard: function (e) {
            if (this.filtersLookup) {
                var location = "";

                if (this.filtersLookup["location"])
                    location = this.getDisplayFilter("location", this.selectedFilters["location"]);

                var defaults = $.extend({}, this.filterWizardDefaults, this.selectedFilters);

                var wizard = UIManager.getWizard("wizard-filter-listings", defaults);
                wizard.show();

                if (location == "") $('#location').val(null);

                console.log($("#pricemin").val());
                console.log($("#pricemax").val());
                //set slider - in case the filter was removed we need to set the handle of the slider
                $("#display-price").html(this.nFormatter($("#pricemin").val()) + "-" + this.nFormatter($("#pricemax").val()));

                var min = 0;
                var max = this.priceLookup.length - 1;
                $.each(this.priceLookup, function (ind, value) {
                    if (value == $("#pricemin").val()) {
                        min = ind;
                    }
                    if (value == $("#pricemax").val()) {
                        max = ind;
                    }
                });
                $(".ranged-slider-ui.normal").slider('option', 'values', [min, max]);
            } else {
                api.getSearchFilters($.proxy(function (result) {
                    if (result.Status) {
                        this.filtersLookup = {};
                        for (key in result.Data)
                            this.filtersLookup[key.replace(" ", "").toLowerCase()] = result.Data[key];
                        this.initFilterListingsWizard().show();
                        this.setLocationAutocomplete();
                        this.setPriceSlider();
                    }
                }, this));
            }
        },
        setLocationAutocomplete: function () {

            var callback = $.proxy(function (e, ui) {
                var locationLookup = new Array();
                locationLookup.push({ Key: ui.item.label, Value: ui.item.id });
                this.filtersLookup["location"] = locationLookup;
                this.selectedFilters["location"] = ui.item.id;
            }, this);

            $("#location").autocomplete({
                source: function (request, response) {
                    api.getSuggest(request.term, function (data) {
                        response($.map(data, function (item) {
                            return {
                                label: item.Key,
                                value: item.Key,
                                id: item.Value
                            };
                        }));
                    });
                },
                minLength: 3,
                select: function (e, ui) {
                    callback(e, ui);
                }
            });

            $("#location").autocomplete("option", "appendTo", ".wizard-filter-listings");
        },
        setPriceSlider: function () {

            var slide = $.proxy(function (event, ui) {
                return $("#display-price").html(this.nFormatter(this.priceLookup[ui.values[0]]) + "-" + this.nFormatter(this.priceLookup[ui.values[1]]));
            }, this);

            var stop = $.proxy(function (event, ui) {
                $("#pricemin").val(this.priceLookup[ui.values[0]]);
                $("#pricemax").val(this.priceLookup[ui.values[1]]);
            }, this);

            var max = this.priceLookup.length - 1;

            $(".ranged-slider-ui.normal").slider({
                range: true,
                min: 0,
                max: max,
                step: 1,
                values: [0, max],
                slide: function (event, ui) {
                    slide(event, ui);
                },
                stop: function (event, ui) {
                    stop(event, ui);
                },
                change: function (event, ui) {
                }
            });

            $("#display-price").html(this.nFormatter($("#pricemin").val()) + "-" + this.nFormatter($("#pricemax").val()));
        },
        
        filterDataCallback: function (filters) {
            //remove defaults
            if (typeof this.selectedFilters["location"] != "undefined") {
                filters = $.extend(filters, { location: this.selectedFilters["location"] });
            }

            for (key in this.filterWizardDefaults) {
                if (filters[key] == this.filterWizardDefaults[key]) {
                    delete filters[key];
                }
            }

            this.selectedFilters = filters;
            this.showSelectedFilters();
            var oTable = $("#myListings table").dataTable();
            oTable.fnReloadAjax();
        },

        showSelectedFilters: function () {
            $("#filters").data("filters", this.selectedFilters);
            $("#filters").html("");

            for (key in this.selectedFilters) {
                if (this.selectedFilters[key] != "") {
                    var ele = $("<a />").data("filter", key + ":" + this.selectedFilters[key]).addClass("filter").attr("href", "javascript:void(0)").html("<i class='icon-remove'></i>");
                    $("#filters").append(ele);

                    var displayName = "";

                    switch (key) {
                        case "keyword":
                        case "beds":
                        case "baths":
                            displayName = key.toUpperCase() + " : " + this.selectedFilters[key];
                            break;
                        case "pricemin":
                        case "pricemax":
                            displayName = key.toUpperCase() + " : " + this.nFormatter(this.selectedFilters[key]);
                            break;
                        default: //property types so far are coming from endeca
                            displayName = key.toUpperCase() + " : " + this.getDisplayFilter(key, this.selectedFilters[key]);
                            break;
                    }

                    $("#filters").append($('<span>' + displayName + '</span>'));
                }

            }
        },
        getDisplayFilter: function (key, value) {
            var displayName = [];

            $.each(this.filtersLookup[key], function (ind, filter) {

                if (typeof value == "object") {
                    $.each(value, function (i, ele) {
                        if (filter.Value == ele)
                            displayName.push(filter.Key);

                    });
                } else {
                    if (filter.Value == value)
                        displayName.push(filter.Key);
                }
            });
            return displayName.join(", ");
            //return key + " : " + displayName.join(", ");
        },
        removeFilter: function (e) {

            var filter = $(e.target).closest(".filter").data("filter");
            var kv = filter.split(":");
            var filterkey = kv[0];

            for (key in this.selectedFilters) {
                if (key == filterkey) {
                    delete this.selectedFilters[key];
                }
            }

            this.filterDataCallback(this.selectedFilters);
            //and refresh the table
        },
        nFormatter: function (num) {

            if (Number(num) == NaN) return num;
            if (num == 0) return "$" + num;
            if (num == 999000000) {
                return "Max";
            }
            if (num >= 1000000) {
                return "$" + (num / 1000000).toFixed(1) + 'M';
            }
            if (num >= 1000) {
                return "$" + (num / 1000).toFixed(1) + 'K';
            }
            return "$" + num;

        },
        //FUNCTIONS RELATED TO DRIP EMAIL WIZARD
        initDripEmailWizard: function () {
            var options = {};

            //we are using proxy to be able to set the view's properties in the 
            //callback wich otherwise will run in window's context and will have 
            //no reference to the context of the view ('this' will no longer refer to 
            //view but to the window object

            api.getLeads({ "mode": 0 }, $.proxy(function (result) {
                this.leads = result;
                var context = { "leads": this.leads, templates: this.templates };
                var wizardModal = UIManager.loadWizard("wizard-drip-email", context);
                wizardModal.on("submit", function (wizard) {
                    var form = $(".wizard-modal form");
                    var data = form.serializeObject();

                    $.each(data, function (key, value) {
                        if (typeof (value) == "object")
                            value = value.join(",");
                    });

                    data = $.extend(data, { "idlistings": wizardModal.selectedListingIds.join(",") });
                    api.emailLeads(data, function (oResult) {
                        if (oResult.Status) {
                            wizard.submitSuccess();
                            wizard.hideButtons();
                            wizard.updateProgressBar(0);
                        } else {
                            wizard.submitFailure();
                            wizard.hideButtons();
                        }
                        UIManager.promptResult(oResult, "drip email");

                        wizard.reset();
                        wizard.hide();
                    });
                });


                $.each(wizardModal.cards, function (ind, card) {
                    var errorlabel = card.el.find(".error");

                    card.on("validate", function (elecard) {
                        var result = true;
                        var select = elecard.el.find("select");

                        //for cards that will not require validation
                        if (select.length == 0 && errorlabel.length == 0) return true;

                        var values = select.val();
                        if (!values) {
                            elecard.wizard.errorPopover($(errorlabel), $(errorlabel).data("prompt"))
                            result = false;
                        }

                        return result;
                    });

                    card.el.find("select").on("change", function () {
                        errorlabel.popover("destroy");
                    });
                });

                wizardModal.on("reset", function (wizard) {
                    $.each(wizard.cards, function (ind, card) {
                        card.el.find(".error").popover("destroy");
                    });

                    $("#confirm").html();
                    wizard.el.deserializeJSON({ idleads: "", idtemplate: 0 });
                    wizard.el.find(".chzn-select").trigger("change");
                    $.uniform.update();
                    $("textarea[name='comments']").val("");

                });

                wizardModal.cards["confirm"].on("selected", function (card) {
                    var selectedLeadIds = $("select[name='idleads']").val();
                    //TODO: uncomment for multiselect and coment the following after that line
                    //var selectedLeads = $.grep(wizardModal.leads, function (lead) { return ($.inArray(lead.IdLead.toString(), selectedLeadIds) > -1); });
                    var selectedLeads = $.grep(wizardModal.leads, function (lead) { return (lead.IdLead.toString() == selectedLeadIds); });
                    var selectedTemplate = $.grep(wizardModal.templates, function (item) { return item.id == $("select[name='idtemplate']").val(); });
                    var selectedListings = $.grep(wizardModal.listingsLookup, function (listing) { return ($.inArray(listing.IdListing, wizardModal.selectedListingIds) > -1); });
                    var message = $.trim($("textarea[name='comments']").val());
                    $("#confirm").html(UIManager.getTemplate({ path: "misc/", template: "confirmselected", data: { "listings": selectedListings, "leads": selectedLeads, "templates": selectedTemplate, "message": message} }));
                });

            }, this));
        },

        dripEmailWizzard: function (e) {
            if (this.selectedListingIds.length == 0) return;
            var wizard = UIManager.getWizard("wizard-drip-email");
            //pass all settings to the wizard
            wizard.leads = this.leads;
            wizard.templates = this.templates;
            wizard.listingsLookup = this.listingsLookup;
            wizard.selectedListingIds = this.selectedListingIds;
            wizard.show();
        },

        toggleCheckAll: function (e) {
            var eleCheck = e.target;
            this.selectedListingIds = [];
            var me = this;
            if (eleCheck.checked) {
                $.each(me.listingsLookup, function (ind, ele) {
                    me.selectedListingIds.push(ele.IdListing);
                });
                $(".icheck").prop('checked', true);
            }
            else
                $(".icheck").prop('checked', false);

            $(".icheck").iCheck('update');

            this.updateCount();
        },

        toggleCheck: function (e) {
            var eleCheck = e.target;
            var id = eleCheck.id;

            (eleCheck.checked) ? this.selectedListingIds.push(id) :
                this.selectedListingIds = $.grep(this.selectedListingIds, function (value) {
                    return value != id;
                });

            this.updateCount();
            e.stopPropagation();
        },
        toggleCheckRow: function (e) {
            var nRow = $(e.target).closest("tr")[0];
            var eleCheck = $(nRow).find(".icheck");
            eleCheck.trigger("click");
        },
        updateCount: function () {
            $(".sel-counter").html(this.selectedListingIds.length);
            if (this.selectedListingIds.length > 0) {
                $(".action-nav-button").removeClass("btn-disabled");
                $(".sel-counter").removeClass("label-default").addClass("label-success");
            } else {
                $(".action-nav-button").addClass("btn-disabled");
                $(".sel-counter").addClass("label-default").removeClass("label-success");
            }
        }
    });


});