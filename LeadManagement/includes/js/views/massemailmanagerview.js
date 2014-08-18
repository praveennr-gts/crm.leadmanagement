define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "massemailmanager", data: options }));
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
                    //                    api.getCampaigns({ campaigntype: CampaignTypeEnum.LISTINGSEARCH }, function (result) {
                    //                        callback({ "data": result });
                    //                    });
                    //dummy data
                    callback({ "data": [{ Name: "test1", DateCreated: "6/10/2014", EmailSentPending: 7, EmailSentValidated: 5, EmailSentClicked: 3, Id: 74 }, { Name: "test2", DateCreated: "8/10/2014", EmailSentPending: 10, EmailSentValidated: 15, EmailSentClicked: 5, Id: 75}] });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": "DateCreated" },
                    { "data": "EmailSentPending", "width": "100px" },
                    { "data": "Id", "width": "65px" }

                ],
                "columnDefs": [
                    { "orderable": false, "targets": [1, 2, 3] },
                    { "className": "center", "targets": [2, 3] }

                ],
                "rowCallback": function (nRow, aData) {
                    var openedratio = ((aData.EmailSentValidated / (aData.EmailSentValidated + aData.EmailSentPending)) * 100).toFixed();
                    var clickedratio = ((aData.EmailSentClicked / (aData.EmailSentValidated + aData.EmailSentPending)) * 100).toFixed();
                    $('td:eq(2)', nRow).html('<div class="progress tip" title="' + aData.EmailSentValidated + ' Opened, ' + aData.EmailSentClicked + ' Clicked"><div class="progress-bar progress-blue" data-percent="' + openedratio + '" style="width: ' + openedratio + '%"></div><div class="progress-bar progress-orange" data-percent="' + clickedratio + '" style="width: ' + clickedratio + '%"></div></div><div class="stats-label">' + (aData.EmailSentValidated + aData.EmailSentPending) + ' Sent</div>');

                    var actionhtml = "<button class='tip btn-massemail-detail btn btn-blue' title='Details' data-id='" + aData.Id + "'><i class='icon-book'></i></button>";
                    $('td:eq(3)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            var massEmailTable = $("#myMassEmail table").DataTable(listTableConfig);
            $("#myMassEmail .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');

            $("#tableFilter").on('keyup change', 'input', function () {
                massEmailTable.column(0).search(this.value).draw();
            });


            return this;
        },

        events: {
            "click .btn-massemail-detail": "navigateToDetail"
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).closest("button").data("id");
            console.log(id);
            //UIManager.navigateTo("MassEmailDetail", { id: id });
        }

    });
});