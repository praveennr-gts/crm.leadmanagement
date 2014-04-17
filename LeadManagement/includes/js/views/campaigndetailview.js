define(["mustache", "uimanager", "api", "mobile", "backbone"], function (Mustache, UIManager, api, mobile) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.campaignContext = null;
            this.idCampaign = options.id;
            this.render(options);
        },
        events: {

            "click #btn-leadDetail": "navigateToDetail"
        },
        navigateToDetail: function (e) {
            UIManager.navigateTo("LeadDetail", { id: this.campaignContext.IdLead });
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "campaigndetail", data: options }));
            UIManager.formatView(this);
            this.loadCampaignData();

            var Id = this.idCampaign;
            var campaignEmails = $("#campaignEmails table").dataTable({
                "bJQueryUI": false,
                "bAutoWidth": false,
                "bLengthChange": false,
                "oLanguage": { "sLoadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "sEmptyTable": "<span> No records found ...</span>"
                },
                "sPaginationType": "full_numbers",
                "sDom": "t<\"table-footer\"ip>",
                "sAjaxSource": "",
                "fnServerData": function (sSource, aoData, fnCallback) {
                    api.getCampaignEmails({ "idcampaign": Id }, function (result) {
                        fnCallback({ "aaData": result });
                    });
                },
                "aoColumns": [
                    { "mData": "DateCreated" },
                    { "mData": null },
                    { "mData": "Status" },
                    { "mData": "DateValidated" }
                ],
                "aoColumnDefs": [
                    { "bSearchable": false, "aTargets": [0,2,3] },
                    { "bSortable": false, "aTargets": [0,1,2,3] },
                    { "sClass": "center", "aTargets": [] }
                ],
                "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                    $(nRow).data("ValidationGuid", aData.ValidationGuid);
                    var html = "";
                    $.each(aData.Listings, function (ind, ele) {
                        html += "<div style='padding:2px'><img class='thumb' src='http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&Option=O&ImageUrl=" + ele.Thumbnail + "'/><a href='" + ele.SEOUrl + "' target='_blank'>" + ele.Address + "<a></div>";
                    });
                    $('td:eq(1)', nRow).html(html);

                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });
            //$("#campaignEmails .table-header").addClass("clearfix");
            return this;
        },

        loadCampaignData: function () {
            api.getCampaign({ idcampaign: this.idCampaign }, $.proxy(function (result) {
                //we keep the original data for lookup
                this.campaignContext = result;
                result.Status = (result.Status) ? "Active" : "Inactive";
                result.Frequency = getValueByKey([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], result.Frequency);
                var html = UIManager.getTemplate({ path: "misc/", template: "campaign", data: result });
                $("#dataCampaign").html(html);
            }, this));
        }

    });
});