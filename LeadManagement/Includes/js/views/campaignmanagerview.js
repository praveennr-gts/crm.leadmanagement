define(["uimanager", "addonmanager", "api", "modals/filter-listings", "backbone"], function (UIManager, AddonManager, api, filter) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;
            AddonManager.getAddon(options.view, options, function(addon) {
                api.setViewCache("addon", addon);
                me.render(options);
            });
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
            this.$el.html(UIManager.getTemplate({ template: "campaignmanager", data: options }));
            UIManager.formatView(this);

            var tableDefaults = {
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>"
            };

            var listTableConfig = $.extend(tableDefaults, {
                "ajax": function (data, callback) {
                    api.getCampaigns({ campaigntype: CampaignTypeEnum.LISTINGSEARCH }, function (response) {
                        if (response.Status) {
                            var result = response.Data.campaigns;
                            callback({ "data": result });
                        }
                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": "LeadName" },
                    { "data": null, "width": "105px" },
                    { "data": "Active", "width": "65px" },
                    { "data": null, "width": "145px" }

                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2, 3, 4] },
                    { "className": "center", "targets": [4] }

                ],
                "rowCallback": function (nRow, aData) {
                    //TODO: Refactor Into NavigateManager
                    $(nRow).data("filters", JSON.parse(aData.SerializedFilters));
                    $(nRow).data("id", aData.Id);
                    $(nRow).data("idlead", aData.IdLead);
                    $(nRow).data("active", aData.Active == "Y" ? true : false);
                    $(nRow).data("dateunsubscribed", aData.DateUnsubscribed);

                    $('td:eq(0)', nRow).html('<a class="btn-campaign-detail" data-type="campaign">' + aData.Name + '</a>');

                    var openedratio = ((aData.EmailOpened / aData.EmailSent) * 100).toFixed();
                    var clickedratio = ((aData.EmailClicked / aData.EmailSent) * 100).toFixed();
                    $('td:eq(2)', nRow).html('<div class="progress tip" title="' + aData.EmailOpened + ' Opened, ' + aData.EmailClicked + ' Clicked"><div class="progress-bar progress-blue" data-percent="' + openedratio + '" style="width: ' + openedratio + '%"></div><div class="progress-bar progress-orange" data-percent="' + clickedratio + '" style="width: ' + clickedratio + '%"></div></div><div class="stats-label">' + aData.EmailSent + ' Sent</div>');



                    var status = aData.Active == "Y" ? "Active" : "Inactive";
                    $('td:eq(3)', nRow).html(status);

                    var color = aData.Active == "Y" ? "green" : "default";
                    var actionhtml = (aData.DateUnsubscribed !== null) ?
                        "<button class='" + "tip btn-campaign-reset-toggle btn btn-default' title='Reset'><i class='icon-off'></i><i class='icon-warning-sign'></i></button>" :
                        "<button class='" + "tip btn-campaign-toggle btn btn-" + color + "' title='Change Status'><i class='icon-off'></i></button>";

                    actionhtml += "<button class='tip btn btn-gold btn-campaign-filters' title='Change Campaign'><i class='icon-filter'></i></button><span id='spinner_" + aData.Id + "'/>";
                    actionhtml += "<button class='tip btn-campaign-detail btn btn-blue' data-type='campaign' title='Details'><i class='icon-book'></i></button>";
                    $('td:eq(4)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },

                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            var listingTable = $("#myListingSearch table").DataTable(listTableConfig);
            $("#myListingSearch .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            $(".campaign .table-header").append("<div id='activeStatus' class='clearfix'><label>Show Active Only:</label><input class='iButton-icons' type='checkbox' /></div>").addClass("clearfix");

            UIManager.formatView(this);

            //            var setupEditable = this.setupEditable;
            //            var setupiButton = this.setupiButton;
            //            $(".campaign table").each(function (index, ele) {
            //                setupEditable($(ele));
            //                setupiButton($(ele));
            //            });

            $("#tableFilter").on('keyup change', 'input', function () {
                listingTable.column(0).search(this.value).draw();
            });

            $(".iButton-icons").iButton({
                labelOn: "<i class='icon-ok'></i>",
                labelOff: "<i class='icon-remove'></i>",
                handleWidth: 30,
                change: function ($input) {
                    var checked = $input.is(":checked") ? "Y" : "";
                    listingTable.columns(3).search(checked).draw();
                }
            });

            var campaigntype = $("#myListingSearch table").data("campaigntype");
            $("body").on("click.toggleStatus", ".btn-campaign-toggle", function () {
                var ele = $(this);
                var data = listingTable.row(ele.closest("tr")).data();
                var id = data.Id;
                var active = (data.Active == "Y") ? true : false;
                var params = $.extend({}, { idcampaign: id, status: (!active), campaigntype: campaigntype });

                api.updateCampaignStatus(params, function (response) {
                    if (response.Status) {
                        UIManager.promptResult({ Status: true }, "Success Updating Campaign Status");
                        data["Active"] = (data["Active"] == "Y") ? "N" : "Y";
                        listingTable.row(ele.closest("tr")).data(data).draw();
                    } else {
                        UIManager.promptResult({ Status: false }, "Error Updating Campaign Status");
                    }
                });
            });

            $("body").on("click.toggleStatus", ".btn-campaign-reset-toggle", function () {
                var ele = $(this);
                var data = listingTable.row(ele.closest("tr")).data();
                var id = data.Id;
                var active = (data.Active == "Y") ? true : false;
                var dateUnsubscribed = ele.closest("tr").data("dateunsubscribed");
                var params = $.extend({}, { idcampaign: id, status: (!active), campaigntype: campaigntype, reset: true });

                var modal = UIManager.loadModal(
                'modal-confirm-reset',
                { 'DateUnsubscribed': dateUnsubscribed },
                {},
                function (formData, modalComplete) {
                    formData = $.extend(formData, params);
                    api.updateCampaignStatus(formData, function (response) {
                        if (response.Status) {
                            modalComplete(response);
                            data["DateUnsubscribed"] = null;
                            data["EmailSent"] = 0;
                            data["EmailOpened"] = 0;
                            listingTable.row(ele.closest("tr")).data(data).draw();

                        }
                    });
                });
                modal.modal("show");
            });
        },

        renderMobile: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "campaignmanager", data: options }));
            UIManager.formatView(this);

            var tableDefaults = {
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>"
            };

            var listTableConfig = $.extend(tableDefaults, {
                "ajax": function (data, callback) {
                    api.getCampaigns({ campaigntype: CampaignTypeEnum.LISTINGSEARCH }, function (response) {
                        if (response.Status) {
                            var result = response.Data.campaigns;
                            callback({ "data": result });
                        }
                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": "LeadName" },
                    { "data": null, "width": "70px" }

                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2] },
                    { "className": "center", "targets": [2] }

                ],
                "rowCallback": function (nRow, aData) {
                    //TODO: Refactor Into NavigateManager
                    try {
                        $(nRow).data("filters", JSON.parse(aData.SerializedFilters));
                        $(nRow).data("id", aData.Id);
                        $(nRow).data("idlead", aData.IdLead);
                        $(nRow).data("active", aData.Active == "Y" ? true : false);
                        $(nRow).data("dateunsubscribed", aData.DateUnsubscribed);

                        $('td:eq(0)', nRow).html('<a class="btn-campaign-detail" data-type="campaign">' + aData.Name + '</a>');

                        var color = aData.Active == "Y" ? "green" : "default";
                        var actionhtml = (aData.DateUnsubscribed !== null) ?
                            "<button class='" + "tip btn-campaign-reset-toggle btn btn-default' title='Reset'><i class='icon-off'></i><i class='icon-warning-sign'></i></button>" :
                            "<button class='" + "tip btn-campaign-toggle btn btn-" + color + "' title='Change Status'><i class='icon-off'></i></button>";

                        actionhtml += "<button class='tip btn-campaign-detail btn btn-blue' data-type='campaign' title='Details'><i class='icon-book'></i></button>";
                        $('td:eq(2)', nRow).html(actionhtml);
                        $(nRow).find(".tip").tooltip("destroy").tooltip();
                    } catch (ex) {
                        console.log("error parsing: " + aData.Id);
                    }
                },

                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            var listingTable = $("#myListingSearch table").DataTable(listTableConfig);
            $("#myListingSearch .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            $(".campaign .table-header").append("<div id='activeStatus' class='clearfix'><label>Show Active Only:</label><input class='iButton-icons' type='checkbox' /></div>").addClass("clearfix");

            UIManager.formatView(this);

            //            var setupEditable = this.setupEditable;
            //            var setupiButton = this.setupiButton;
            //            $(".campaign table").each(function (index, ele) {
            //                setupEditable($(ele));
            //                setupiButton($(ele));
            //            });

            $("#tableFilter").on('keyup change', 'input', function () {
                listingTable.column(0).search(this.value).draw();
            });

            $(".iButton-icons").iButton({
                labelOn: "<i class='icon-ok'></i>",
                labelOff: "<i class='icon-remove'></i>",
                handleWidth: 30,
                change: function ($input) {
                    var checked = $input.is(":checked") ? "Y" : "";
                    listingTable.columns(3).search(checked).draw();
                }
            });

            var campaigntype = $("#myListingSearch table").data("campaigntype");
            $("body").on("click.toggleStatus", ".btn-campaign-toggle", function () {
                var ele = $(this);
                var data = listingTable.row(ele.closest("tr")).data();
                var id = data.Id;
                var active = (data.Active == "Y") ? true : false;
                var params = $.extend({}, { idcampaign: id, status: (!active), campaigntype: campaigntype });

                api.updateCampaignStatus(params, function (response) {
                    if (response.Status) {
                        UIManager.promptResult({ Status: true }, "Success Updating Campaign Status");
                        data["Active"] = (data["Active"] == "Y") ? "N" : "Y";
                        listingTable.row(ele.closest("tr")).data(data).draw();
                    } else {
                        UIManager.promptResult({ Status: false }, "Error Updating Campaign Status");
                    }
                });
            });

            $("body").on("click.toggleStatus", ".btn-campaign-reset-toggle", function () {
                var ele = $(this);
                var data = listingTable.row(ele.closest("tr")).data();
                var id = data.Id;
                var active = (data.Active == "Y") ? true : false;
                var dateUnsubscribed = ele.closest("tr").data("dateunsubscribed");
                var params = $.extend({}, { idcampaign: id, status: (!active), campaigntype: campaigntype, reset: true });

                var modal = UIManager.loadModal(
                'modal-confirm-reset',
                { 'DateUnsubscribed': dateUnsubscribed },
                {},
                function (formData, modalComplete) {
                    formData = $.extend(formData, params);
                    api.updateCampaignStatus(formData, function (response) {
                        if (response.Status) {
                            modalComplete(response);
                            data["DateUnsubscribed"] = null;
                            data["EmailSent"] = 0;
                            data["EmailOpened"] = 0;
                            listingTable.row(ele.closest("tr")).data(data).draw();

                        }
                    });
                });
                modal.modal("show");
            });
        },

        events: {
            //"click .btn-lead-detail": "navigateToDetail",
            "click .btn-campaign-detail": "navigateToDetail",
            //"click .btn-campaign-name": "editCompaignName",
            "click .btn-campaign-filters": "editCampaignFilters",
            "click #btn_addCampaign": "addCampaign"
        },

        //        setupiButton: function (table) {
        //            $(".iButton-icons").iButton({
        //                labelOn: "<i class='icon-ok'></i>",
        //                labelOff: "<i class='icon-remove'></i>",
        //                handleWidth: 30,
        //                change: function ($input) {
        //                    var checked = $input.is(":checked") ? "true" : "false";
        //                    table.DataTable().column(3).search(checked).draw();
        //                }
        //            });
        //        },

        //        setupEditable: function (table) {
        //            var campaigntype = table.data("campaigntype");

        //            table.editable({
        //                selector: "a.btn-campaign-name",
        //                url: api.getEditableURL("campaigns", "UpdateCampaignName"),
        //                params: { "campaigntype": campaigntype },
        //                type: "text",
        //                name: "UpdateCampaignName",
        //                pk: function () {
        //                    return $(this).closest("tr").data("id");
        //                },
        //                send: 'always',
        //                validate: function (value) {
        //                    if ($.trim(value) === '')
        //                        return 'This field is required';
        //                },
        //                success: function () {
        //                    UIManager.promptResult({ Status: true }, "Success Updating  Name");
        //                    if (campaigntype == CampaignTypeEnum.LISTINGSEARCH) {
        //                        //table.dataTable().fnReloadAjax();
        //                        table.DataTable().ajax.reload();
        //                    }
        //                },
        //                error: function () {
        //                    UIManager.promptResult({ Status: false }, "Error Updating  Name");
        //                }
        //            });

        //            table.editable(
        //                    {
        //                        selector: "a.btn-campaign-frequency",
        //                        url: api.getEditableURL("campaigns", "UpdateCampaignFrequency"),
        //                        params: { "campaigntype": campaigntype },
        //                        name: "UpdateCampaignFrequency",
        //                        type: "select",
        //                        source: { 0: "Daily", 1: "Weekly", 2: "Monthly" },
        //                        value: function () {
        //                            return $(this).closest("tr").data("frequency");
        //                        },
        //                        pk: function () {
        //                            return $(this).closest("tr").data("id");
        //                        },
        //                        send: 'always',
        //                        success: function () {
        //                            UIManager.promptResult({ Status: true }, "Success Updating Campaign Frequency");
        //                            //table.dataTable().fnReloadAjax();
        //                            table.DataTable().ajax.reload();
        //                        },
        //                        error: function () {
        //                            UIManager.promptResult({ Status: false }, "Error Updating Campaign Frequency");
        //                        }
        //                    });

        //            table.on("click.toggleStatus", ".btn-campaign-toggle", function () {
        //                var ele = $(this);
        //                var id = ele.closest("tr").data("id");
        //                var active = ele.closest("tr").data("active");
        //                var params = $.extend({}, { idcampaign: id, status: (!active), campaigntype: campaigntype });

        //                api.updateCampaignStatus(params, function (response) {
        //                    if (response.Status) {
        //                        UIManager.promptResult({ Status: true }, "Success Updating Campaign Status");
        //                        if (ele.hasClass("btn-green")) {
        //                            ele.removeClass("btn-green").addClass("btn-default");
        //                        } else {
        //                            ele.removeClass("btn-default").addClass("btn-green");
        //                        }
        //                        ele.closest("tr").data("active", !active);
        //                        var statusText = (active) ? "Inactive" : "Active";
        //                        ele.closest("tr").find("td:nth-last-child(2)").text(statusText);
        //                        ele.tooltip("destroy").tooltip();
        //                    } else {
        //                        UIManager.promptResult({ Status: false }, "Error Updating Campaign Status");
        //                    }
        //                });
        //            });

        //            table.on("click.toggleStatus", ".btn-campaign-reset-toggle", function () {
        //                var ele = $(this);
        //                var id = ele.closest("tr").data("id");
        //                var active = ele.closest("tr").data("active");
        //                var dateUnsubscribed = ele.closest("tr").data("dateunsubscribed");
        //                var params = $.extend({}, { idcampaign: id, status: (!active), campaigntype: campaigntype, reset: true });

        //                var modal = UIManager.loadModal(
        //                'modal-confirm-reset',
        //                { 'DateUnsubscribed': dateUnsubscribed },
        //                {},
        //                function (formData, modalComplete) {
        //                    formData = $.extend(formData, params);
        //                    api.updateCampaignStatus(formData, function (response) {
        //                        if (response.Status) {
        //                            modalComplete(response);
        //                            ele.closest("tr").data("dateunsubscribed", null);
        //                            ele.find(".icon-warning-sign").remove();
        //                            ele.removeClass("btn-campaign-reset-toggle btn-default").addClass("btn-campaign-toggle btn-green");
        //                            ele.attr('title', 'Change Status');
        //                            ele.closest("tr").data("active", true);
        //                            ele.closest("tr").find("td:nth-last-child(2)").text("Active");
        //                            ele.closest("tr").find("td:nth-last-child(3)").html('<div class="progress tip" title="0 Checked"><div class="progress-bar progress-blue" data-percent="0" style="width: 0%"></div></div><div class="stats-label">0 Total</div>');
        //                            ele.tooltip("destroy").tooltip();
        //                        }
        //                    });
        //                });
        //                modal.modal("show");

        //            });
        //        },

        navigateToDetail: function (e) {
            var id, view;
            if ($(e.currentTarget).data("type") == "lead") {
                id = $(e.currentTarget).closest("tr").data("idlead");
                view = "LeadDetail";
            }
            else if ($(e.currentTarget).data("type") == "campaign") {
                id = $(e.currentTarget).closest("tr").data("id");
                view = "CampaignDetail";
            }
            UIManager.navigateTo(view, { id: id });
        },

        editCampaignFilters: function (e) {
            var nRow = $(e.currentTarget).closest("tr");
            var id = nRow.data("id");
            var defaults = nRow.data("filters");


            (new filter("Campaign Filters", {}, $("#spinner_" + id), $("<i class='icon-spinner icon-spin'></i>"))).showModal(function (selectedFilters) {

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
                        if (typeof selectedFilters[key] == "object") {
                            //for multiselect 
                            $.each(selectedFilters[key], function (ind, o) {
                                arrKeyValues.push(o.split("|")[0]);
                                if (key == "tcounty") {
                                    arrKeyNames.push(o.split("|")[1].split(":")[0]);
                                } else {
                                    arrKeyNames.push(o.split("|")[1]);
                                }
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
                        nRow.data("filters", selectedFilters);

                    } else {
                        UIManager.promptResult({ Status: false }, "Error Updating Campaign Filters");
                    }

                });
            }, defaults);
        },

        addCampaign: function () {
            api.getLeads({ "mode": 0 }, function (response) {

                var modal = UIManager.loadModal(
                    'modal-save-campaign',
                     { "leads": response.Data.leads, "title": "Add Campaign", showFilters: false },
                    { "idlead": "", "mode": "", "name": "" },
                    function (formData, modalComplete) {
                        api.addLeadCampaign($.extend({}, formData), function (result) {
                            modalComplete(result);

                            this.$("#myListingSearch table").DataTable().ajax.reload();

                        });
                    }
                );
                modal.modal("show");
            });
        }
    });
});