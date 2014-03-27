define(["uimanager", "api", "modals/filter-listings", "backbone"], function (UIManager, api, filter) {
    return Backbone.View.extend({
        el: "#mainContentView",
        initialize: function (options) {
            this.render(options);
        },
        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "campaignmanager", data: options }));
            UIManager.formatView(this);
            
            var oSTable = this.$("#mySearches table").dataTable({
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
                    api.getCampaigns({ campaigntype: CampaignTypeEnum.LISTINGSEARCH }, function (result) {
                        fnCallback({ "aaData": result });
                    });
                },
                "aoColumns": [
                    { "mData": null },
                    { "mData": null },
                    { "mData": null, "sWidth": "125px" },
                    { "mData": null, "sWidth": "78px" },
                    { "mData": "DateCreated" },
                    { "mData": null },
                    { "mData": null },
                    { "mData": null, "sWidth": "40px" },
                    { "mData": "Active" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [1, 2, 3, 4, 5, 6, 7, 8] },
                    { "bSortable": false, "aTargets": [1, 2, 3, 4, 7, 8] },
                    { "sClass": "center", "aTargets": [7] },
                    { "bVisible": false, "aTargets": [8] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    //TODO: Refactor Into NavigateManager
                    $(nRow).data("filters", JSON.parse(aData.SerializedFilters));
                    $(nRow).data("id", aData.Id);
                    $(nRow).data("idlead", aData.IdLead);
                    $(nRow).data("active", aData.Active);
                    $('td:eq(0)', nRow).html('<a class="btn-lead-detail" >' + aData.LeadName + '</a>');
                    $('td:eq(1)', nRow).html('<a class="btn-campaign-name" data-original-title="Change Campaign Name" >' + aData.Name + '</a>');
                    $('td:eq(2)', nRow).html('<button id="btn_filter" class="btn btn-gold btn-campaign-filters"><i class="icon-filter"></i>Filters</button><span id="spinner_' + aData.Id + '"/>');
                    $('td:eq(3)', nRow).html('<a class="btn-campaign-freequency" data-original-title="Change Frequency">' + getValueByKey([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], aData.Freequency) + '</a>');
                    $('td:eq(5)', nRow).html(aData.EmailSentValidated + " / " + (aData.EmailSentValidated + aData.EmailSentPending));
                    var status = aData.Active ? "Active" : "Inactive";
                    $('td:eq(6)', nRow).html(status);
                    var color = aData.Active ? "green" : "default";
                    var actionhtml = "<button class='btn-campaign-toggle btn btn-" + color + "' data-original-title='Change Status'><i class='icon-off'></i></button>";
                    $('td:eq(7)', nRow).html(actionhtml);
                    $(nRow).find(".btn-campaign-name").editable(
                        {
                            url: api.getEditableURL("campaigns", "UpdateCampaignName"),
                            emptytext: "",
                            type: "text",
                            name: CampaignTypeEnum.LISTINGSEARCH,
                            pk: aData.Id,
                            send: 'always',
                            validate: function (value) {
                                if ($.trim(value) == '')
                                    return 'This field is required';
                            },
                            success: function () {
                                // you got tolove this control :( - not even passing the response back from server
                                UIManager.promptResult({ Status: true }, "Success Updating Campaign Name");
                            },
                            error: function () {
                                UIManager.promptResult({ Status: false }, "Error Updating Campaign Name");
                            }
                        });

                    $(nRow).find(".btn-campaign-freequency").editable(
                        {
                            url: api.getEditableURL("campaigns", "UpdateCampaignFreequency"),
                            emptytext: "",
                            name: "UpdateCampaignFreequency",
                            type: "select",
                            source: { 0: "Daily", 1: "Weekly", 2: "Monthly" },
                            value: aData.Freequency,
                            pk: aData.Id,
                            send: 'always',
                            success: function () {
                                UIManager.promptResult({ Status: true }, "Success Updating Campaign Freequency");
                            },
                            error: function () {
                                UIManager.promptResult({ Status: false }, "Error Updating Campaign Freequency");
                            }
                        });
                },

                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_search_count").html(aiDisplay.length);

                }
            });

            oSTable.fnFilter("true", 8);

            $("#mySearches table").on("click.toggleStatus", ".btn-campaign-toggle", function (e) {
                var ele = e.target;
                var id = $(ele).closest("tr").data("id");
                var active = $(ele).closest("tr").data("active");
                var params = $.extend({}, { idcampaign: id, status: (!active), campaigntype: CampaignTypeEnum.LISTINGSEARCH });
                var compaignBtn = $(ele).closest(".btn-campaign-toggle");
                var status = active ? "Inactive" : "Active";
                var cell = $(ele).closest("tr").find('td:eq(6)');
                var nRow = $(ele).closest("tr")[0];

                api.updateCampaignStatus(params, function (response) {
                    if (response.Status) {
                        UIManager.promptResult({ Status: true }, "Success Updating Campaign Status");
                        oSTable.fnUpdate(!active, nRow, 8);
                        $(ele).closest("tr").data("active", !active);
                        compaignBtn.hasClass("btn-green") ? compaignBtn.removeClass("btn-green").addClass("btn-default") : compaignBtn.removeClass("btn-default").addClass("btn-green");
                        cell.html(status);
                    } else {
                        UIManager.promptResult({ Status: false }, "Error Updating Campaign Status");
                    }
                });
            });

            $("#mySearches .table-header").addClass("clearfix").append("<div id='activeStatus' class='clearfix'><label>Show All:</label><input class='iButton-icons' type='checkbox' /></div>");

            this.$("#mySearches .iButton-icons").iButton({
                labelOn: "<i class='icon-ok'></i>",
                labelOff: "<i class='icon-remove'></i>",
                handleWidth: 30,
                change: function ($input) {
                    var checked = $input.is(":checked") ? "" : "true";
                    oSTable.fnFilter(checked, 8);
                }
            });

            //my Workflows

            var oWTable = this.$("#myWorkflows table").dataTable({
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
                    api.getCampaigns({ campaigntype: CampaignTypeEnum.WORKFLOW }, function (result) {
                        fnCallback({ "aaData": result });
                    });
                },
                "aoColumns": [
                    { "mData": null },
                    { "mData": null },
                    { "mData": null, "sWidth": "78px" },
                    { "mData": "DateCreated" },
                    { "mData": null },
                    { "mData": null },
                    { "mData": null, "sWidth": "40px" },
                    { "mData": "Active" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [1, 2, 3, 4, 5, 6, 7] },
                    { "bSortable": false, "aTargets": [1, 2, 3, 7] },
                    { "sClass": "center", "aTargets": [6] },
                    { "bVisible": false, "aTargets": [7] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    //TODO: Refactor Into NavigateManager
                    $(nRow).data("id", aData.Id);
                    $(nRow).data("idlead", aData.IdLead);
                    $(nRow).data("active", aData.Active);
                    $('td:eq(0)', nRow).html('<a class="btn-lead-detail" >' + aData.LeadName + '</a>');
                    $('td:eq(1)', nRow).html('<a class="btn-workflow-name" data-original-title="Change Workflow Name" >' + aData.Name + '</a>');
                    $('td:eq(2)', nRow).html(getValueByKey([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], aData.Freequency));
                    $('td:eq(4)', nRow).html(aData.EmailSentValidated + " / " + (aData.EmailSentValidated + aData.EmailSentPending));
                    var status = aData.Active ? "Active" : "Inactive";
                    $('td:eq(5)', nRow).html(status);
                    var color = aData.Active ? "green" : "default";
                    var actionhtml = "<button class='btn-workflow-toggle btn btn-" + color + "' data-original-title='Change Status'><i class='icon-off'></i></button>";
                    $('td:eq(6)', nRow).html(actionhtml);
                    $(nRow).find(".btn-workflow-name").editable(
                        {
                            url: api.getEditableURL("campaigns", "UpdateCampaignName"),
                            emptytext: "",
                            type: "text",
                            name: CampaignTypeEnum.WORKFLOW ,
                            pk: aData.Id,
                            send: 'always',
                            validate: function (value) {
                                if ($.trim(value) == '')
                                    return 'This field is required';
                            },
                            success: function () {
                                // you got tolove this control :( - not even passing the response back from server
                                UIManager.promptResult({ Status: true }, "Success Updating Workflow Name");
                            },
                            error: function () {
                                UIManager.promptResult({ Status: false }, "Error Updating Workflow Name");
                            }
                        });

                },

                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_workflow_count").html(aiDisplay.length);

                }
            });
            oWTable.fnFilter("true", 7);

            $("#myWorkflows table").on("click.toggleStatus", ".btn-workflow-toggle", function (e) {
                var ele = e.target;
                var id = $(ele).closest("tr").data("id");
                var active = $(ele).closest("tr").data("active");
                var params = $.extend({}, { idcampaign: id, status: (!active), campaigntype: CampaignTypeEnum.WORKFLOW });
                var compaignBtn = $(ele).closest(".btn-workflow-toggle");
                var status = active ? "Inactive" : "Active";
                var cell = $(ele).closest("tr").find('td:eq(5)');
                var nRow = $(ele).closest("tr")[0];

                api.updateCampaignStatus(params, function (response) {
                    if (response.Status) {
                        UIManager.promptResult({ Status: true }, "Success Updating Campaign Status");
                        oWTable.fnUpdate(!active, nRow, 7);
                        $(ele).closest("tr").data("active", !active);
                        compaignBtn.hasClass("btn-green") ? compaignBtn.removeClass("btn-green").addClass("btn-default") : compaignBtn.removeClass("btn-default").addClass("btn-green");
                        cell.html(status);
                    } else {
                        UIManager.promptResult({ Status: false }, "Error Updating Campaign Status");
                    }
                });
            });

            $("#myWorkflows .table-header").addClass("clearfix").append("<div id='activeStatus' class='clearfix'><label>Show All:</label><input class='iButton-icons' type='checkbox' /></div>");

            this.$("#myWorkflows .iButton-icons").iButton({
                labelOn: "<i class='icon-ok'></i>",
                labelOff: "<i class='icon-remove'></i>",
                handleWidth: 30,
                change: function ($input) {
                    var checked = $input.is(":checked") ? "" : "true";
                    oWTable.fnFilter(checked, 7);
                }
            });


            UIManager.formatView(this);
        },

        events: {
            "click .btn-lead-detail": "navigateToDetail",
            "click .btn-campaign-filters": "editCampaignFilters"
        },

        navigateToDetail: function (e) {
            var idlead = $(e.target).closest("tr").data("idlead");
            UIManager.navigateTo("LeadDetail", { idLead: idlead });
        },

        editCampaignFilters: function (e) {
            var nRow = $(e.target).closest("tr");
            var id = nRow.data("id");
            var idlead = nRow.data("idlead");
            var defaults = nRow.data("filters");
            console.log($("#spinner_" + id));
            (new filter("Campaign Filters", defaults, $("#spinner_" + id), $("<i class='icon-spinner icon-spin'></i>"))).showModal(function (selectedFilters) {

                var formDataFilters = {};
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

                    } else {

                        if (selectedFilters[key].indexOf("|") > 0) {
                            formDataFilters[key] = selectedFilters[key].split("|")[0];

                        }
                        else {
                            //keyword  doesnt have the value|display value 
                            formDataFilters[key] = selectedFilters[key];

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
            });

        }

    });
});