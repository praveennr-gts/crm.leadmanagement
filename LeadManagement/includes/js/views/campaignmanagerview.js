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
                    { "mData": null, "sWidth": "146px" },
                    { "mData": null, "sWidth": "78px" },
                    { "mData": null, "sWidth": "78px" },
                    { "mData": "DateCreated", "sWidth": "103px" },
                    { "mData": "NumberOfSentEmails", "sWidth": "188px" },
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
                    $(nRow).data("idcampaign", aData.IdCampaign);
                    $(nRow).data("idlead", aData.IdLead);
                    $('td:eq(0)', nRow).html('<a class="btn-lead-detail"  >' + aData.LeadName + '</a>');
                    $('td:eq(1)', nRow).html('<a class="btn-campaign-name"  data-type="text">' + aData.CampaignName + '</a>');
                    $('td:eq(2)', nRow).html('<a class="btn-campaign-filters">Filters</a>');
                    $('td:eq(3)', nRow).html('<a class="btn-campaign-freequency">' + aData.Freequency + '</a>');
                    var actionhtml = "button to change active status";
                    $('td:eq(6)', nRow).html(actionhtml);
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
            var id = $(e.target).data("id");
            UIManager.navigateTo("LeadDetail", { idLead: id });
        },
        editCompaignName: function (e) {
            var id = $(e.target).data("id");
            //call the little modal

            //call update procedure
            //reload the row

        },
        editCampaignFreequency: function (e) {
            var id = $(e.target).data("id");
            //call the little modal

            //call update procedure 
            //reload the row

        },
        editCampaignFilters: function (e) {
            /*var id = $(e.target).closest("tr").data("filters");
            console.log($(e.target).data("filters"));*/
            var id = $(e.target).closest("tr").data("id");
            var idlead = $(e.target).closest("tr").data("idlead");
            var defaults = $(e.target).closest("tr").data("filters");
            (new filter(defaults)).showModal(this.Callback);

        },
        Callback: function (selectedFilters) {

            console.log(selectedFilters);
            //call update procedure 
            //reload the row 
        }
    });
});