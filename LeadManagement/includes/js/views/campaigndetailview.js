define(["uimanager", "api", "modals/filter-listings", "backbone"], function (UIManager, api, filter) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.campaignContext = null;
            this.idCampaign = options.id;
            this.render(options);
        },

        events: {
            "click #btn-leadDetail": "navigateToDetail",
            "click #edit_campaign": "editCampaign",
            "click #edit_filter": "editFilter"
        },

        navigateToDetail: function () {
            UIManager.navigateTo("LeadDetail", { id: this.campaignContext.IdLead });
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "campaigndetail", data: options }));
            UIManager.formatView(this);
            this.loadCampaignData();
            this.initTools();


            var Id = this.idCampaign;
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
                    api.getCampaignEmails({ "idcampaign": Id }, function (result) {
                        callback({ "data": result });
                    });
                },
                "columns": [
                    { "data": "DateCreated" },
                    { "data": null },
                    { "data": "Status" },
                    { "data": "DateValidated" }
                ],
                "columnsDefs": [
                    { "orderable": false, "aTargets": [0, 1, 2, 3] },
                    { "sClass": "center", "aTargets": [] }
                ],
                "rowCallback": function (nRow, aData) {
                    $(nRow).data("ValidationGuid", aData.ValidationGuid);
                    var html = "";
                    $.each(aData.Listings, function (ind, ele) {
                        html += "<div style='padding:2px'><img class='thumb' src='http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&Option=O&ImageUrl=" + ele.Thumbnail + "'/><a href='" + ele.SEOUrl + "' target='_blank'>" + ele.Title + "<a></div>";
                    });
                    $('td:eq(1)', nRow).html(html);

                },
                "footerCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            return this;
        },

        loadCampaignData: function () {
            api.getCampaign({ idcampaign: this.idCampaign }, $.proxy(function (result) {
                //we keep the original data for lookup
                this.campaignContext = result;
                //result.Status = (result.Status) ? "Active" : "Inactive";
                result.Frequency = getValueByKey([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], result.Frequency);
                var html = UIManager.getTemplate({ path: "misc/", template: "campaign", data: result });
                $("#dataCampaign").html(html);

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

                if (result.Active == "Y") $(".iButton-icons").iButton("toggle");

            }, this));
        },

        initTools: function () {
            api.getLeads({ "mode": 0 }, function (result) {
                UIManager.loadModal('modal-save-campaign', { "leads": result, "title": "Edit Campaign", showFilters: false });
            });
        },

        editCampaign: function () {
            var view = this;
            var frequency = getKeyByValue([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], this.campaignContext.Frequency);
            var modal = UIManager.getModal(
                    'modal-save-campaign',
                    { "idlead": this.campaignContext.IdLead, "mode": frequency, "name": this.campaignContext.Name },
                    function (formData, modalComplete) {
                        formData = $.extend(formData, { "idcampaign": view.idCampaign, "campaigntype": CampaignTypeEnum.LISTINGSEARCH });
                        api.UpdateLeadCampaign($.extend({}, formData), function (result) {
                            modalComplete(result);
                            view.loadCampaignData();
                        });
                    }
            );
            modal.modal("show");
        },

        editFilter: function (e) {
            //var nRow = $(e.currentTarget).closest("tr");
            //var id = nRow.data("id");
            //var defaults = nRow.data("filters");
            //console.log($("#spinner_" + id));
            var view = this;
            var id = this.campaignContext.Id;
            var defaults = this.campaignContext.SerializedFilters;
            (new filter("Campaign Filters", defaults)).showModal(function (selectedFilters) {

                var formDataFilters = {};
                for (var key in selectedFilters) {
                    if (selectedFilters.hasOwnProperty(key)) {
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
                        view.campaignContext.SerializedFilters = selectedFilters;
                    } else {
                        UIManager.promptResult({ Status: false }, "Error Updating Campaign Filters");
                    }

                });
            });
        }

    });
});