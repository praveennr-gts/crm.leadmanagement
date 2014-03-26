define(["uimanager", "api", "modals/filter-listings", "backbone"], function (UIManager, api, filter) {
    return Backbone.View.extend({
        el: "#mainContentView",
        initialize: function (options) {
            this.render(options);
        },
        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "campaignmanager", data: options }));
            UIManager.formatView(this);

            var oTable = this.$("#myCampaigns table").dataTable({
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
                    api.getCampaigns({}, function (result) {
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
                    { "mData": null, "sWidth": "40px" },
                    { "mData": "Active" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [1, 2, 3, 4, 5, 6] },
                    { "bSortable": false, "aTargets": [1, 2, 3, 4, 6] },
                    { "sClass": "center", "aTargets": [] },
                    { "bVisible": false, "aTargets": [7] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    //TODO: Refactor Into NavigateManager
                    $(nRow).data("filters", JSON.parse(aData.SerializedFilters));
                    $(nRow).data("id", aData.Id);
                    $(nRow).data("idlead", aData.IdLead);
                    $(nRow).data("active", aData.Active);
                    $('td:eq(0)', nRow).html('<a class="btn-lead-detail" >' + aData.LeadName + '</a>');
                    $('td:eq(1)', nRow).html('<a class="btn-campaign-name" data-original-title="change campaign name" >' + aData.CampaignName + '</a>');
                    $('td:eq(2)', nRow).html('<button id="btn_filter" class="btn btn-gold btn-campaign-filters"><i class="icon-filter"></i>Filters</button><span id="spinner_' + aData.Id + '"/>');
                    $('td:eq(3)', nRow).html('<a class="btn-campaign-freequency" data-original-title="change frequency">' + getValueByKey([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], aData.Freequency) + '</a>');
                    var activecolor = aData.Active ? "green" : "default";
                    var actionhtml = "<button class='btn-campaign-toggle btn btn-" + activecolor + "'><i class='icon-off'></i></button>";
                    $('td:eq(5)', nRow).html(aData.EmailSentValidated + " / " + (aData.EmailSentValidated + aData.EmailSentPending));
                    $('td:eq(6)', nRow).html(actionhtml);

                    $(nRow).on("click", ".btn-campaign-toggle", function (e) {
                        var id = $(e.target).closest("tr").data("id");
                        var active = $(e.target).closest("tr").data("active");
                        var params = $.extend({}, { idcampaign: id, status: (!active) });
                        var compaignBtn = $(e.target).closest(".btn-campaign-toggle");

                        api.updateCampaignStatus(params, function (response) {
                            if (response.Status) {
                                UIManager.promptResult({ Status: true }, "Success Updating Campaign Status");
                                $(e.target).closest("tr").data("active", !active);
                                compaignBtn.hasClass("btn-green") ? compaignBtn.removeClass("btn-green").addClass("btn-default") : compaignBtn.removeClass("btn-default").addClass("btn-green");
                            } else {
                                UIManager.promptResult({ Status: false }, "Error Updating Campaign Status");
                            }
                        });
                    });


                    $(nRow).find(".btn-campaign-name").editable(
                        {
                            url: api.getEditableURL("campaigns", "UpdateCampaignName"),
                            emptytext: "",
                            type: "text",
                            name: "UpdateCampaignName",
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
                    $("#lbl_count").html(aiDisplay.length);

                }
            });
            oTable.fnFilter("true", 7);

            $("#myCampaigns .table-header").addClass("clearfix").append("<div id='activeStatus' class='clearfix'><label>Show All:</label><input class='iButton-icons' type='checkbox' /></div>");
            UIManager.formatView(this);

            this.$(".iButton-icons").iButton({
                labelOn: "<i class='icon-ok'></i>",
                labelOff: "<i class='icon-remove'></i>",
                handleWidth: 30,
                change: function ($input) {
                    var checked = $input.is(":checked") ? "" : "true";
                    oTable.fnFilter(checked, 7);
                }
            });

        },

        events: {
            "click .btn-lead-detail": "navigateToDetail",
            "click .btn-campaign-name": "editCompaignName",
            "click .btn-campaign-filters": "editCampaignFilters",
            "click .btn-campaign-freequency": "editCampaignFreequency"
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