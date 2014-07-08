define(["mustache", "uimanager", "api", "mobile", "config", "modals/calendar-manager", "backbone"], function (Mustache, UIManager, api, mobile, config, calendarManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("idListing", options["id"]);
            this.render(options);
            console.log(api.getViewCache("idListing"));
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "listingdetail", data: options }));
            UIManager.formatView(this);
            UIManager.loadModal('modal-showing', { "title": "Add Showing" });

            var loadRowData = $.proxy(this.loadRowData, this);

            api.getListing({ "idlisting": api.getViewCache("idListing") }, function (listingResult) {
                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: listingResult });
                $("#dataListing").html(listinghtml);

                var myListings = $("#showingList table").DataTable({
                    "autoWidth": false,
                    "lengthChange": false,
                    "language": {
                        "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                        "emptyTable": "<span> No records found ...</span>"
                    },
                    "pagingType": "full_numbers",
                    "dom": "t<\"table-footer\"ip>",
                    "pageLength": 5,
                    //                "ajax": function (data, callback) {
                    //                    api.getLeads({}, function (result) {
                    //                        callback({ "data": result });
                    //                    });
                    //                },
                    "data": [{ "DateTime": "Jan 23, 2014, 3-4", "ShowingAgent": "Susan Smith", "Status": "Scheduled - Owner/Tenant Approved", "ShowingId": 111 }, { "DateTime": "Jan 11, 2014, 1-3", "ShowingAgent": "Jackie Kilkenny", "Status": "Scheduled - Owner/Tenant Approved", "ShowingId": 222 }, { "DateTime": "Jan 23, 2014, 3-4", "ShowingAgent": "Susan Smith", "Status": "Scheduled - Owner/Tenant Approved", "ShowingId": 111 }, { "DateTime": "Jan 11, 2014, 1-3", "ShowingAgent": "Jackie Kilkenny", "Status": "Scheduled - Owner/Tenant Approved", "ShowingId": 222 }, { "DateTime": "Jan 23, 2014, 3-4", "ShowingAgent": "Susan Smith", "Status": "Scheduled - Owner/Tenant Approved", "ShowingId": 111 }, { "DateTime": "Jan 11, 2014, 1-3", "ShowingAgent": "Jackie Kilkenny", "Status": "Scheduled - Owner/Tenant Approved", "ShowingId": 222}],
                    "columns": [
                    { "data": "DateTime", "width": "120px" },
                    { "data": "ShowingAgent" },
                    { "data": "Status" },
                    { "data": "ShowingId", "width": "60px" }
                ],
                    "columnDefs": [
                    { "orderable": false, "targets": [3] },
                    { "className": "center", "targets": [3] }
                ],
                    "rowCallback": function (nRow, aData) {
                        loadRowData(nRow, aData, options.isMobile);
                    },
                    "footerCallback": function (thead, data, start, end, display) {
                        $("#lbl_count").html(display.length);
                    }
                });
            });

            return this;
        },

        events: {
            "click #btn_addShowing": "processShowing"
        },

        loadRowData: function (nRow, aData, isMobile) {
            $('td:eq(3)', nRow).html('<button class="btn btn-xs btn-blue btn-detail" data-id="' + aData.ShowingId + '">Detail</button>');
        },

        processShowing: function () {
            var modal = UIManager.getModal(
                    'modal-showing',
                    {},
                    function (formData, modalComplete) {
                        console.log(formData);
                        
                    });

            modal.modal("show");
        }

    });
});