define(["uimanager", "addonmanager", "api", "modals/filter-listings", "backbone"], function (UIManager, AddonManager, api, filter) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("campaignContext", null);
                api.setViewCache("idCampaign", options.id);
                me.render(options);
            });
        },

        events: {
            "click #btn-leadDetail": "navigateToDetail",
            "click #edit_campaign": "editCampaign",
            "click #edit_filter": "editFilter"
        },

        navigateToDetail: function () {
            UIManager.navigateTo("LeadDetail", { id: api.getViewCache("campaignContext").IdLead });
        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            }
            else {
                this.renderBrowser(options);
            }
            api.getViewCache("addon").init();
            return this;
        },

        renderBrowser: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "campaigndetail", data: options }));
            UIManager.formatView(this);
            this.loadCampaignData();
            this.initTools();

            $("#campaignEmails table").dataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "t<\"table-footer\"ip>",
                "ajax": function (data, callback, settings) {
                    api.getCampaignEmails({ "idcampaign": api.getViewCache("idCampaign") }, function (response) {
                        if (response.Status) {
                            var result = response.Data.campaignEmails;
                            callback({ "data": result });
                        }
                    });
                },
                "columns": [
                    { "data": "DateCreated" },
                    { "data": null },
                    { "data": "Status" },
                    { "data": "DateValidated" }
                ],
                "columnsDefs": [
                    { "orderable": false, "targets": [0, 1, 2, 3] }
                ],
                "rowCallback": function (nRow, aData) {
                    $(nRow).data("ValidationGuid", aData.ValidationGuid);
                    var html = "";
                    $.each(aData.Listings, function (ind, ele) {
                        var dateLogged = "";
                        if (ele.DateLogged) {
                            for (var i = 0; i < ele.DateLogged.length; i++) {
                                dateLogged += "<span class='label label-green'>CLICK</span> " + ele.DateLogged[i] + "<br/>";
                            }
                        }
                        html += "<div class='clearfix' style='padding:2px' >" +
                                    "<img class='thumb' style='float:left' src='http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&Option=O&ImageUrl=" + ele.Thumbnail + "'/>" +
                                    "<p style='float:left;margin-left:5px;'><a href='" + ele.SEOUrl + "' target='_blank' class='text-info'> " + ele.Title + "</a><br/>" +
                                    (dateLogged ? dateLogged : "") +
                                    "</p>" +
                                 "</div>";
                    });
                    $('td:eq(1)', nRow).html(html);

                },
                "footerCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });
        },

        renderMobile: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "campaigndetail", data: options }));
            UIManager.formatView(this);
            this.loadCampaignData();
            this.initTools();

            $("#campaignEmails table").dataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "t<\"table-footer\"ip>",
                "ajax": function (data, callback, settings) {
                    api.getCampaignEmails({ "idcampaign": api.getViewCache("idCampaign") }, function (response) {
                        if (response.Status) {
                            var result = response.Data.campaignEmails;
                            callback({ "data": result });
                        }
                    });
                },
                "columns": [
                    { "data": "DateCreated" },
                    { "data": "Status" },
                    { "data": "DateValidated" }
                ],
                "columnsDefs": [
                    { "orderable": false, "targets": [0, 1, 2] }
                ],
                "rowCallback": function (nRow, aData) {
                    $(nRow).data("ValidationGuid", aData.ValidationGuid);
                },
                "footerCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });
        },

        loadCampaignData: function () {
            var filterCallback = $.proxy(this.filterCallback, this);
            api.getCampaign({ idcampaign: api.getViewCache("idCampaign") }, function (response) {
                //we keep the original data for lookup
                if (response.Status) {

                    var result = response.Data.campaign;
                    result.SerializedFilters = JSON.parse(result.SerializedFilters);
                    api.setViewCache("campaignContext", result);
                    result.Frequency = getValueByKey([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], result.Frequency);
                    result = $.extend({}, result, {
                        wrapped: function () {
                            return function (text, render) {
                                var text = render(text);
                                if (text == "Y") return "checked";
                            }
                        }
                    });
                    var html = UIManager.getTemplate({ path: "misc/", template: "campaign", data: result });
                    $("#dataCampaign").html(html);
                    filterCallback();

                    $(".iButton-icons").iButton({
                        labelOn: "<i class='icon-ok'></i>",
                        labelOff: "<i class='icon-remove'></i>",
                        handleWidth: 30,
                        change: function ($input) {
                            var checked = $input.is(":checked") ? true : false;
                            var params = $.extend({}, { idcampaign: result.Id, status: checked, campaigntype: CampaignTypeEnum.LISTINGSEARCH });
                            api.updateCampaignStatus(params, function (response) {
                                if (response.Status) {
                                    UIManager.promptResult({ Status: true }, "Success Updating Campaign Status");
                                } else {
                                    UIManager.promptResult({ Status: false }, "Error Updating Campaign Status");
                                }
                            });
                        }
                    });


                }
            });
        },

        initTools: function () {
            api.getLeads({ "mode": 0 }, function (result) {
                UIManager.loadModal('modal-save-campaign', { "leads": result.Data.leads, "title": "Edit Listing Alert", showFilters: false });
            });
        },

        editCampaign: function () {
            var loadCampaignData = $.proxy(this.loadCampaignData, this);
            var frequency = getKeyByValue([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], api.getViewCache("campaignContext").Frequency);
            var modal = UIManager.getModal(
                    'modal-save-campaign',
                    { "idlead": api.getViewCache("campaignContext").IdLead, "frequency": frequency, "name": api.getViewCache("campaignContext").Name },
                    function (formData, modalComplete) {
                        formData = $.extend(formData, { "idcampaign": api.getViewCache("idCampaign"), "campaigntype": CampaignTypeEnum.LISTINGSEARCH });
                        api.UpdateLeadCampaign($.extend({}, formData), function (response) {
                            modalComplete(response);
                            loadCampaignData();
                        });
                    }
            );
            modal.modal("show");
        },

        editFilter: function (e) {
            var filterCallback = $.proxy(this.filterCallback, this);
            var id = api.getViewCache("campaignContext").Id;
            var defaults = api.getViewCache("campaignContext").SerializedFilters;

            (new filter("Campaign Filters", {}, $("#spinner"), $("<i class='icon-spinner icon-spin'></i>"))).showModal(function (selectedFilters) {

                var formDataFilters = {};
                for (var key in selectedFilters) {
                    if (selectedFilters.hasOwnProperty(key)) {
                        var arrKeyValues = [];
                        var arrKeyNames = [];
                        if (key == "location") {
                            try {
                                selectedFilters["location"] = JSON.parse(selectedFilters["location"]);
                            } catch (ex) {
                                selectedFilters["location"] = [];
                            }
                        }
                        console.log(typeof selectedFilters[key] + " " + key + " " + selectedFilters[key]);
                        if (typeof selectedFilters[key] == "object") {
                            //for multiselect 
                            $.each(selectedFilters[key], function (ind, o) {
                                arrKeyValues.push(o.split("|")[0]);
                                arrKeyNames.push(o.split("|")[1]);
                            });
                            formDataFilters[key] = arrKeyValues.join(",");

                        } else {

                            if (selectedFilters[key].indexOf("|") > 0) {
                                formDataFilters[key] = selectedFilters[key].split("|")[0];

                            } else {
                                //keyword  doesnt have the value|display value 
                                formDataFilters[key] = selectedFilters[key];

                            }
                        }
                    }
                }

                var params = $.extend({}, { idcampaign: id }, formDataFilters, { filters: JSON.stringify(selectedFilters) });

                api.updateCampaignFilters(params, function (response) {
                    if (response.Status) {
                        //TODO: we can include the name in response to suggest for update 
                        UIManager.promptResult({ Status: true }, "Success Updating Campaign Filters");

                        api.getViewCache("campaignContext").SerializedFilters = selectedFilters;
                        filterCallback();
                    } else {
                        UIManager.promptResult({ Status: false, Message: '' }, "Error Updating Campaign Filters");
                    }

                });
            }, defaults);
        },

        filterCallback: function () {
            var defaults = api.getViewCache("campaignContext").SerializedFilters;

            var displayFilters = {};

            for (var key in defaults) {
                var arrKeyNames = [];

                if (typeof defaults[key] == "object") {
                    $.each(defaults[key], function (ind, o) {
                        if (key == "tcounty") {
                            arrKeyNames.push(o.split("|")[1].split(":")[0]);
                        } else {
                            arrKeyNames.push(o.split("|")[1]);
                        }
                    });
                    displayFilters[key] = arrKeyNames.join(",");
                } else {
                    if (defaults[key].indexOf("|") > 0) {

                        if (key == "tcounty") {
                            displayFilters[key] = defaults[key].split("|")[1].split(":")[0];
                        }
                        else {
                            displayFilters[key] = defaults[key].split("|")[1];
                        }

                    } else {
                        if (key != "si") {
                            displayFilters[key] = defaults[key];
                        }

                    }
                }
            }

            $("#campaignFilters").html("");
            var ele = "";
            console.log(displayFilters);
            for (key in displayFilters) {
                if ((displayFilters[key] !== "" &&
                    displayFilters[key] !== (api.getViewCache("curSymbol") + "0") &&
                    displayFilters[key] !== (api.getViewCache("curSymbol") + "Max") &&
                    displayFilters[key] !== "0+" &&
                    displayFilters[key] !== "0 sq.ft." &&
                    displayFilters[key] !== "Max sq.ft." &&
                    displayFilters[key] !== "0 sq.m." &&
                    displayFilters[key] !== "Max sq.m.") || (displayFilters[key] == (api.getViewCache("curSymbol") + "0") && key.toUpperCase() == "PRICEMAX")) {
                    var dKey = key.toUpperCase();
                    if (dKey == "DATASOURCETYPE") {
                        dKey = "LISTINGS";
                    } else if (dKey == "TCOUNTY") {
                        dKey = "COUNTY";
                    }
                    ele += "<span class='label label-blue'>" + dKey + ":" + displayFilters[key] + "</span>";
                }
            }
            $("#campaignFilters").append(ele);
        }

    });
});