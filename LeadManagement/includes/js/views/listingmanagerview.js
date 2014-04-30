define(["uimanager", "api", "modals/filter-listings", "config", "backbone"], function (UIManager, api, filter, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {

            this.selectedListingIds = [];
            this.leads = [];
            this.groups = [];
            this.statusgroups = [];
            this.listingsLookup = [];

            this.filter = null;

            this.templates = [{ id: 0, name: "Default" },
                                { id: 1, name: "For Sale" },
                                { id: 2, name: "For Rent" },
                                { id: 3, name: "Just Listed" },
                                { id: 4, name: "Open House" },
                                { id: 5, name: "Price Reduced"}];

            this.render(options);
        },

        render: function (options) {
            ///TODO: Brian this is easy test in browswer for select settings - remove after done
            //config.isMobile = false;
            if (options.isMobile) {
                this.renderMobile(options);
            }
            else {
                this.renderBrowser(options);
            }
            $("#btn_saveCampaign").hide();
            return this;
        },

        events: {
            "click .icheck": "toggleCheck",
            "click .checkRow": "toggleCheckRow",
            "click #btn_drip": "dripEmailWizzard",
            "click #btn_saveCampaign": "addLeadCampaign",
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

            $("#myListings .table-header").addClass("clearfix").append("<button class='btn btn-gold' id='btn_filter'><i class='icon-filter'></i> Filter Listings</button>");
            $("#myListings .table-header").append("<span id='filters'/>");
            var onResize = function () { UIManager.resizeTables(myListings, [1, 3, 4, 5, 6]); };
            $(window).bind("resize", onResize);
            onResize();

            this.initTools();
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

            $("#myListings .table-header").addClass("clearfix");

            this.initTools();
            UIManager.formatView(this);
        },

        loadRowData: function (nRow, aData, isMobile) {
            var checked = "";

            var match = $.grep(this.selectedListingIds, function (e) { return e == aData.IdListing; });
            if (match.length > 0) {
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
                        $('td:eq(1)', nRow).html('<img src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&Option=O&ImageUrl=' + aData.PropertyThumbnail + '" class="thumb">');
                    }
                    $('td:eq(2)', nRow).html('<a style="text-decoration:underline" class="text-info" href="' + aData.SeoURL + '" target="_blank">' + aData.AddressDisplay + '</a>');
                    $('td:eq(3)', nRow).html(aData.DecodePropertyType);
                    $('td:eq(4)', nRow).html(aData.Price);
                    $('td:eq(5)', nRow).html(aData.Bedroom);
                    $('td:eq(6)', nRow).html(aData.BathsFull);
                }

            }
        },

        filterCallback: function (selectedFilters) {
            var formDataFilters = {};
            var displayFilters = {};

            for (key in selectedFilters) {

                var arrKeyValues = [];
                var arrKeyNames = [];

                if (typeof selectedFilters[key] == "object") {
                    //for multiselect 
                    $.each(selectedFilters[key], function (ind, o) {
                        arrKeyValues.push(o.split("|")[0]);
                        arrKeyNames.push(o.split("|")[1]);
                    });
                    formDataFilters[key] = arrKeyValues.join(",");
                    displayFilters[key] = arrKeyNames.join(",");
                } else {

                    if (selectedFilters[key].indexOf("|") > 0) {
                        formDataFilters[key] = selectedFilters[key].split("|")[0];
                        displayFilters[key] = selectedFilters[key].split("|")[1];
                    }
                    else {
                        //keyword  doesnt have the value|display value 
                        formDataFilters[key] = selectedFilters[key];
                        displayFilters[key] = selectedFilters[key];
                    }
                }
            }
            $("#filters").data("filters", formDataFilters); //preserve in span
            $("#filters").html("");

            $("#saveCampaignFilters").data("filters", selectedFilters);
            $("#saveCampaignFilters").html("");

            for (key in displayFilters) {
                if (displayFilters[key] != "" && displayFilters[key] != "$0" && displayFilters[key] != "$Max") {

                    var ele = $("<a />").data("filter", key).addClass("filter label label-blue").attr("href", "javascript:void(0)").html("<i class='icon-remove'></i> ");
                    ele.append($('<span>' + (key.toUpperCase() == "DATASOURCETYPE" ? "LISTINGS" : key.toUpperCase()) + ":" + displayFilters[key] + '</span>'));
                    $("#filters").append(ele);

                    $("#saveCampaignFilters").append($('<span>' + (key.toUpperCase() == "DATASOURCETYPE" ? "LISTINGS" : key.toUpperCase()) + ":" + displayFilters[key] + '</span>').addClass("filter label label-blue"));
                }
            }

            //show save campaign and pass the filters to the hidden on the 
            //modal-save-campaign
            var arrCampaignNameParts = [];
            if (displayFilters["keyword"] != "")
                arrCampaignNameParts.push("Keyword:" + displayFilters["keyword"].toUpperCase());
            if (displayFilters["location"] != "")
                arrCampaignNameParts.push(displayFilters["location"]);
            if (displayFilters["pricemin"] != "$0" || displayFilters["pricemax"] != "$Max")
                arrCampaignNameParts.push(displayFilters["pricemin"] + "-" + displayFilters["pricemax"]);
            if (displayFilters["channel"] != "")
                arrCampaignNameParts.push(displayFilters["channel"]);
            if (displayFilters["openhouse"] != "")
                arrCampaignNameParts.push("Open House");
            if (displayFilters["datasourcetype"] != "")
                arrCampaignNameParts.push(displayFilters["datasourcetype"]);

            $("#frm_saveCampaign input[name='name']").attr("value", arrCampaignNameParts.join(" / "));
            if ($("#saveCampaignFilters").html() != "") {
                //show the saveCampaign button
                $("#btn_saveCampaign").show();
            }
            else {
                $("#btn_saveCampaign").hide();
            }

            var oTable = $("#myListings table").dataTable();
            oTable.fnReloadAjax();
        },

        showFilterListingsWizard: function (e) {
            if (!this.filter) this.filter = new filter("Filter Listings", {}, $("#filters"), $("<div/>").append("<i class='icon-spinner icon-spin'></i><span> Loading Filters...</span>"));
            this.filter.showModal(this.filterCallback);
        },

        removeFilter: function (e) {
            var filterkey = $(e.target).closest(".filter").data("filter");
            this.filter.remove(filterkey, this.filterCallback);
        },

        initTools: function () {
            //we are using proxy to be able to set the view's properties in the 
            //callback wich otherwise will run in window's context and will have 
            //no reference to the context of the view ('this' will no longer refer to 
            //view but to the window object

            api.getLeadsGroupsContacts({ "mode": 0 }, $.proxy(function (result) {
                if (result.Status) {
                    this.leads = result.Data.leads;
                    this.groups = result.Data.groups;
                    this.statusgroups = result.Data.statusgroups;
                    this.initSaveCampaignModal({ "leads": this.leads, "title": "Save Campaign", showFilters: true });
                    this.initDripEmailWizard({ "leads": this.leads, "groups": this.groups, statusgroups: this.statusgroups, templates: this.templates });
                }
            }, this));

        },
        //FUNCTIONS RELATED TO SAVE CAMPAIGN

        initSaveCampaignModal: function (context) {
            UIManager.loadModal('modal-save-campaign', context);
        },

        addLeadCampaign: function (e) {
            var filters = $("#saveCampaignFilters").data("filters");
            var params = $("#filters").data("filters");
            var modal = UIManager.getModal(
                    'modal-save-campaign',
                    { "idlead": "", "mode": "" },
                    function (formData, modalComplete) {
                        api.addLeadCampaign($.extend({}, formData, params, { "filters": JSON.stringify(filters) }), function (result) {
                            modalComplete(result);
                        });
                    }
            );
            modal.modal("show");
        },

        //FUNCTIONS RELATED TO DRIP EMAIL WIZARD
        initDripEmailWizard: function (context) {

            var wizardModal = UIManager.loadWizard("wizard-drip-email", context);
            var recipientType = "lead";
            var arrTitle = { "statusgroup": "Status Groups", "lead": "Leads", "group": "Contact Groups" };

            wizardModal.on("submit", function (wizard) {
                var form = $(".wizard-modal form");
                var data = form.serializeObject();
                var temp = data;
                $.each(temp, function (key, value) {
                    if (typeof (value) == "object")
                        data[key] = value.join(",");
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
                //return;
                var errorlabel = card.el.find(".error");

                card.on("validate", function (elecard) {
                    //ok validation is here

                    var result = true;
                    var select;

                    if (elecard.name == "recipients") {
                        select = elecard.el.find("#" + recipientType).find("select");
                    } else {
                        select = elecard.el.find("select");
                    }
                    //for elements of the card that will not require validation
                    if (select.length == 0 && errorlabel.length == 0) return true;

                    var values = select.val();
                    if (!values) {
                        elecard.wizard.errorPopover($(errorlabel), $(errorlabel).data("prompt"));
                        result = false;
                    }

                    return result;
                });

                card.el.find("select").on("change", function () {
                    errorlabel.popover("destroy");
                });


            });

            wizardModal.cards["type"].on("loaded", function (card) {
                var cb = function (e) {
                    $.each(card.wizard.el.find(".select-recipient"), function () {
                        if (config.isMobile) {
                            $(this).val("");
                            $(this).uniform.update();
                        } else
                            $(this).select2("val", "");
                    });

                    var input = $(this).find("input");

                    if (e.type != "ifChanged") {
                        console.log("in condition");
                        card.el.find("input").iCheck('uncheck');
                        input.iCheck('check');
                    }

                    recipientType = input.val();
                };

                card.el.on("click", ".reci-type", cb);
                card.el.on("ifChanged", ".reci-type", cb);
            });

            wizardModal.cards["recipients"].on("loaded", function (card) {
                $.each(card.el.find(".select-recipient"), function (ind, ele) {
                    $(ele).attr("multiple", (config.isMobile) ? false : true);
                    if (config.isMobile) {
                        $(ele).addClass("uniform").uniform();
                        $(ele).prepend($("<option value=''>" + $(ele).data("placeholder") + "</option>"));
                        $(ele).data("placeholder", "");
                        $(ele).val("");
                        $(this).uniform.update();
                    } else {
                        $(ele).select2({ placeholder: $(ele).data("placeholder") }).select2("val", "");
                    }

                });
            });

            wizardModal.cards["recipients"].on("selected", function (card) {
                card.el.find('.recipient').hide();
                card.el.find('h3.nav').text(arrTitle[recipientType]);
                card.el.find('div[id="' + recipientType + '"]').show();
            });

            wizardModal.on("reset", function (wizard) {
                $.each(wizard.cards, function (ind, card) {
                    card.el.find(".error").popover("destroy");
                });

                $("#confirm").html("");
                //this is to check the first radio button - why attr("checked", true); is not working ???
                $('input[name=recipients]:first-child').trigger('click');
                wizard.el.deserializeJSON({ idleads: "", idgroups: "", idstatusgroups: "", idtemplate: 0 });
                if (config.isMobile) {
                    $.uniform.update();
                } else
                    $(this).select2("val", "");

                $("textarea[name='Comments']").val("");

            });

            wizardModal.cards["confirm"].on("selected", function (card) {

                var selectedLeadIds = $("select[name='idleads']").val();

                var selectedLeads = $.grep(wizardModal.leads, function (lead) {
                    return (config.isMobile) ? (lead.IdLead.toString() == selectedLeadIds) :
                    ($.inArray(lead.IdLead.toString(), selectedLeadIds) > -1);
                });

                var selectedGroupIds = $("select[name='idgroups']").val();
                var selectedGroups = $.grep(wizardModal.groups, function (group) {
                    return (config.isMobile) ? (group.IdGroup.toString() == selectedGroupIds) :
                         ($.inArray(group.IdGroup.toString(), selectedGroupIds) > -1);
                });

                var selectedStatusIds = $("select[name='idstatusgroups']").val();
                var selectedStatusGroups = $.grep(wizardModal.statusgroups, function (group) {
                    return (config.isMobile) ? (group.IdStatusGroup.toString() == selectedStatusIds) :
                         ($.inArray(group.IdStatusGroup.toString(), selectedStatusIds) > -1);
                });

                //                var selectedLeadIds = $("select[name='idleads']").val();
                //                //TODO: uncomment for multiselect and coment the following after that line
                //                //var selectedLeads = $.grep(wizardModal.leads, function (lead) { return ($.inArray(lead.IdLead.toString(), selectedLeadIds) > -1); });
                //                var selectedLeads = $.grep(wizardModal.leads, function (lead) { return (lead.IdLead.toString() == selectedLeadIds); });

                var selectedTemplate = $.grep(wizardModal.templates, function (item) { return item.id == $("select[name='idtemplate']").val(); });
                var selectedListings = $.grep(wizardModal.listingsLookup, function (listing) { return ($.inArray(listing.IdListing, wizardModal.selectedListingIds) > -1); });
                var message = $.trim($("textarea[name='comments']").val());


                $("#confirm").html(UIManager.getTemplate({ path: "misc/", template: "confirmselected",
                    data: { "listings": selectedListings,
                        "leads": selectedLeads,
                        "groups": selectedGroups,
                        "statusgroups": selectedStatusGroups,
                        "title": arrTitle[recipientType],
                        "templates": selectedTemplate,
                        "message": message
                    }
                }));
            });
        },

        dripEmailWizzard: function (e) {
            if (this.selectedListingIds.length == 0) return;
            var wizard = UIManager.getWizard("wizard-drip-email");
            //pass all settings to the wizard
            wizard.leads = this.leads;
            wizard.groups = this.groups;
            wizard.statusgroups = this.statusgroups;
            wizard.templates = this.templates;
            wizard.listingsLookup = this.listingsLookup;
            wizard.selectedListingIds = this.selectedListingIds;
            wizard.recipientType = 'lead';
            wizard.show();
        },

        toggleCheckAll: function (e) {
            var eleCheck = e.target;
            this.selectedListingIds = [];
            var that = this;
            if (eleCheck.checked) {
                $.each(this.listingsLookup, function (ind, ele) {
                    that.selectedListingIds.push(ele.IdListing);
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