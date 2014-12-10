define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            }
            else {
                this.renderBrowser(options);
            }

            return this;
        },

        renderBrowser: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "dripmarketingmanager", data: options }));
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
                    api.getCampaigns({ campaigntype: CampaignTypeEnum.DRIPMARKETING }, function (result) {
                        callback({ "data": result });
                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": "DateCreated", "width": "120px" },
                    { "data": "StartDate", "width": "100px" },
                    { "data": null },
                    { "data": "Id", "width": "120px" }

                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2, 3] },
                    { "className": "center", "targets": [2, 3, 4] }

                ],
                "rowCallback": function (nRow, aData) {
                    $('td:eq(3)', nRow).html(aData.Sequence + " out of " + aData.MaxSequence);
                    var actionhtml = "<button class='tip btn-massemail-detail btn btn-blue' title='Details' data-id='" + aData.Id + "'><i class='icon-book'></i></button> <button class='tip btn btn-red delete' title='Archive' data-id='" + aData.Id + "'><i class='icon-remove'></i></button>";
                    $('td:eq(4)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            var dripMarketingTable = $("#myDripMarketing table").DataTable(listTableConfig);
            $("#myDripMarketing .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');

            $("#tableFilter").on('keyup change', 'input', function () {
                dripMarketingTable.column(0).search(this.value).draw();
            });
        },

        renderMobile: function (options) {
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
                    api.getCampaigns({ campaigntype: CampaignTypeEnum.DRIPMARKETING }, function (result) {
                        callback({ "data": result });
                    });
                },
                "columns": [
                   { "data": "Name" },
                   { "data": "StartDate", "width": "100px" },
                   { "data": null },
                   { "data": "Id", "width": "120px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2] },
                    { "className": "center", "targets": [2, 3] }

                ],
                "rowCallback": function (nRow, aData) {
                    $('td:eq(2', nRow).html(aData.Sequence + " out of " + aData.MaxSequence);
                    var actionhtml = "<button class='tip btn-massemail-detail btn btn-blue' title='Details' data-id='" + aData.Id + "'><i class='icon-book'></i></button><button class='tip btn btn-red delete' title='Archive' data-id='" + aData.Id + "'><i class='icon-remove'></i></button>";
                    $('td:eq(3)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            var dripMarketingTable = $("#myDripMarketing table").DataTable(listTableConfig);
            $("#myDripMarketing .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');

            $("#tableFilter").on('keyup change', 'input', function () {
                dripMarketingTable.column(0).search(this.value).draw();
            });
        },

        events: {
            //"click .btn-massemail-detail": "navigateToDetail",
            "click .btn-massemail-detail": "displayWorkflow",
            "click .delete": "inactivateMassEmailCampaign"
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).closest("button").data("id");
            UIManager.navigateTo("DripMarketingDetail", { id: id });
        },

        displayWorkflow: function () {
            // Initialize new window before ajax in order to fix the bug "window.open(...) is null" in firefox
//            var workflowWindow = window.open('', 'WorkflowChart', "width=550, height=750, scrollbars=yes");
//            var template = UIManager.getTemplate({ template: "misc/workflowchart" });
//            workflowWindow.document.write(template);

            //            api.previewTemplate({ "body": api.getViewCache("ckeditor").getData() }, function (result) {               
            //                workflowWindow.document.body.innerHTML = result;
            //            });
        },

        inactivateDripMarketingCampaign: function (e) {
            var id = $(e.currentTarget).closest("button").data("id");
            var params = $.extend({}, { idcampaign: id, status: false, campaigntype: CampaignTypeEnum.DRIPMARKETING });
            api.updateCampaignStatus(params, function (response) {
                if (response.Status) {
                    UIManager.promptResult({ Status: true }, "Success Archiving DripMarketing Campaign");
                    var oTable = $("#myDripMarketing table").DataTable();
                    oTable.ajax.reload();
                } else {
                    UIManager.promptResult({ Status: false }, "Error Archiving DripMarketing Campaign");
                }
            });
        }
    });
});