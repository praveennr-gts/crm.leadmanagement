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
                    { "mData": null, "sWidth": "115px" },
                    { "mData": null, "sWidth": "78px" },
                    { "mData": "DateCreated" },
                    { "mData": "NumberOfSentEmails" },
                    { "mData": null, "sWidth": "86px" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [1, 2] },
                    { "bSortable": false, "aTargets": [1, 2, 3, 4, 6] },
                    { "sClass": "center", "aTargets": [] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    //TODO: Refactor Into NavigateManager
                    $(nRow).data("filters", JSON.parse(aData.SerializedFilters));
                    $(nRow).data("id", aData.Id);
                    $(nRow).data("idlead", aData.IdLead);
                    $('td:eq(0)', nRow).html('<a class="btn-lead-detail" >' + aData.LeadName + '</a>');
                    $('td:eq(1)', nRow).html('<a class="btn-campaign-name" data-original-title="change campaign name" >' + aData.CampaignName + '</a>');
                    $('td:eq(2)', nRow).html('<button id="btn_filter" class="btn btn-gold btn-campaign-filters"><i class="icon-filter"></i>Filters</button>');
                    $('td:eq(3)', nRow).html('<a class="btn-campaign-freequency" data-original-title="change freequency">' + aData.Freequency + '</a>');
                    var actionhtml = "<input type='checkbox' class='btn-campaign-toggle' checked='" + aData.Active + "'/>";
                    $('td:eq(6)', nRow).html(actionhtml);


                    //http://www.givainc.com/labs/ibutton_jquery_plugin.cfm
                    $(nRow).find(".btn-campaign-toggle").iButton({
                        change: function (e) {
                            //we should call an update from api i guess
                            console.log(e);
                            var id = e.closest("tr").data("id");
                            console.log(id);
                            //we need campaign id, and what field we are changing

                        }
                    });

                    $(nRow).find(".btn-campaign-name").editable(
                        {
                            url: api.getEditableURL("campaigns", "Update"),
                            emptytext: "",
                            type: "text",
                            name: "name",
                            pk: aData.Id,
                            send: 'always',
                            validate: function (value) {
                                if ($.trim(value) == '')
                                    return 'This field is required';
                            },
                            success: function () {
                                //we should prompt that Campaign name  was changed?
                            },
                            error: function () {
                                //what do we do here?
                            }
                        });

                    $(nRow).find(".btn-campaign-freequency").editable(
                        {
                            url: api.getEditableURL("campaigns", "Update"),
                            emptytext: "",
                            name: "mode",
                            type: "select",
                            source: { 0: "Daily", 1: "Weekly", 2: "Monthly" },
                            value: aData.Freequency,
                            pk: aData.Id,
                            send: 'always',
                            success: function () {
                                //we should prompt that Campaign name  was changed?
                            },
                            error: function () {
                                //what do we do here?
                            }
                        });
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);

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
            /*var id = $(e.target).closest("tr").data("filters");
            console.log($(e.target).data("filters"));*/
            var id = $(e.target).closest("tr").data("id");
            var idlead = $(e.target).closest("tr").data("idlead");
            var defaults = $(e.target).closest("tr").data("filters");

            (new filter("Campaign Filters", defaults)).showModal(this.Callback);

        },
        Callback: function (selectedFilters) {

            console.log(selectedFilters);
            //call update procedure 
            //reload the row 
        }
    });
});