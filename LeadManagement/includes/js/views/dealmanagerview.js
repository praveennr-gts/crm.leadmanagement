define(["uimanager", "api", "mobile", "config", "modals/deal-manager", "backbone"], function (UIManager, api, mobile, config, dealManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            } else {
                this.renderBrowser(options);
            }
            return this;
        },

        events: {
            "click .commission": "navigateToDetail",
            "click #btnAdd": "addDeal"
        },

        renderMobile: function (options) {
            var startDate = getTodayDate("yyyy-mm-dd");

            this.$el.html(UIManager.getTemplate({ template: "dealmanager", data: options }));
            UIManager.formatView(this);

            var oTable = this.$("#myDeals table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getDeals({}, function (result) {
                        api.setViewCache("dealsLookup", result);
                        callback({ "data": result });
                    });
                },
                "columns": [
                    { "data": "LeadName" },
                    { "data": "DisplayAddress" },
                    { "data": "IdDeal", "width": "80px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2] },
                    { "className": "center", "targets": [2] }
                ],
                "rowCallback": function (nRow, aData) {
                    var actionhtml = "<button class='tip btn btn-blue commission' title='Edit' data-id='" + aData.IdDeal + "'><i class='icon-edit'></i></button>";
                    $('td:eq(2)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myDeals .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');

            $("#tableFilter").on('keyup change', 'input', function () {
                oTable.column(1).search(this.value).draw();
            });
            if (api.getUserType() == "Agent") {
                //hide action column
                oTable.column(2).visible(false);
            }
        },
        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            UIManager.navigateTo("DealDetail", { id: id });
        },
        renderBrowser: function (options) {

            var startDate = getTodayDate("yyyy-mm-dd");

            this.$el.html(UIManager.getTemplate({ template: "dealmanager", data: options }));
            UIManager.formatView(this);

            var oTable = this.$("#myDeals table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getDeals({}, function (result) {
                        api.setViewCache("dealsLookup", result);
                        callback({ "data": result });
                    });
                },
                "columns": [
                    { "data": "LeadName" },
                    { "data": "DisplayAddress" },
                    { "data": "DealSide", "width": "80px" },
                    { "data": null },
                    { "data": "DateCreated" },
                    { "data": "ContractPrice" },
                    { "data": "IdDeal", "width": "70px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [6] },
                    { "className": "center", "targets": [6] }
                ],
                "rowCallback": function (nRow, aData) {
                    var agents = [];
                    if (aData.NameAgentList !== "") agents.push(aData.NameAgentList);
                    if (aData.NameAgentBuy !== "") agents.push(aData.NameAgentBuy);
                    if (agents.length == 0) agents = "";
                    else agents = agents.join(", ");
                    $('td:eq(3)', nRow).html(agents);
                    $('td:eq(5)', nRow).html(formatMoney(aData.ContractPrice, 0, "", ",", "$")); //format with no decimal digits
                    var actionhtml = "<button class='tip btn btn-blue commission' title='Edit' data-id='" + aData.IdDeal + "'><i class='icon-edit'></i></button>";
                    $('td:eq(6)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myDeals .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');


            $("#tableFilter").on('keyup change', 'input', function () {
                oTable.column(1).search(this.value).draw();
            });

            console.log(api.getUserType());
            if (api.getUserType() == "Agent") {

                //hide action column
                oTable.column(6).visible(false);
            }
        },
        addDeal: function () {
            dealManager.addDeal({}, function (data) {
                if (data.Status) {
                    var oTable = this.$("#myDeals table").DataTable();
                    oTable.ajax.reload();
                }
            });
        }


    });
});