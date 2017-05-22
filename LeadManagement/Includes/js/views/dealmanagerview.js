define(["uimanager", "addonmanager", "api", "mobile", "config", "modals/deal-manager", "backbone"], function (UIManager, AddonManager, api, mobile, config, dealManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {

            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                me.render(options);
            });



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
            "click #btnAdd": "addDeal",
            "click .btn-lead-detail": "navigateToCustomerDetail"
        },
        navigateToCustomerDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            if (e.ctrlKey && !config.isMobile) return false;
            UIManager.navigateTo("CustomerDetail", { id: id }, e.ctrlKey);
        },
        renderMobile: function (options) {
            //we will not have mobile section for deal manager 
        },
        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            UIManager.navigateTo("DealDetail", { id: id });
        },
        renderBrowser: function (options) {

            var startDate = getTodayDate("yyyy-mm-dd");
            api.getViewCache("addon").init();
            var columns = api.getViewCache("dealDisplayColumns") || [
                { "data": "DisplayAddress" },
                { "data": "DealSide", "width": "80px" },
                { "data": null },
                { "data": "ClosingDate" },
                { "data": "ContractPrice" },
                { "data": "IdDealStatus" },
                { "data": "IdDeal", "width": "70px" }
            ];
            var columnsDefs = api.getViewCache("dealDisplayColumnsDefs") || [
                 { "orderable": false, "targets": [6] },
                 { "className": "center", "targets": [6] },
                 { "searchable": false, "targets": [1, 2, 3, 4, 5, 6] }
            ];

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
                        if (result.Status) {
                            api.setViewCache("dealsLookup", result.Data.deals);
                            callback({ "data": result.Data.deals });
                        }

                    });
                },
                "columns": columns,
                "columnDefs": columnsDefs,
                "rowCallback": function (nRow, aData) {
                    $('td:eq(1)', nRow).html(api.getViewCache("addon").getCustomContent(aData));
                    var agents = [];
                    if (aData.NameAgentList !== "") agents.push(aData.NameAgentList);
                    if (aData.NameAgentBuy !== "") agents.push(aData.NameAgentBuy);
                    if (agents.length == 0) agents = "";
                    else agents = agents.join(", ");
                    $('td:eq(2)', nRow).html(agents);
                    $('td:eq(3)', nRow).html(getShortDateString(new Date(aData.ClosingDate)));
                    $('td:eq(4)', nRow).html(formatMoney(aData.ContractPrice, 0, "", ",", "$")); //format with no decimal digits
                    $('td:eq(5)', nRow).html(getKeyByValue(api.getDealStatus(), aData.IdDealStatus));
                    var actionhtml = "<button class='tip btn btn-blue commission' title='Edit' data-id='" + aData.IdDeal + "'><i class='icon-book'></i></button>";
                    $('td:eq(6)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myDeals .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            oTable.order([3, 'desc']).draw();


            $("#tableFilter").on('keyup', 'input', function () {
                oTable.search(this.value).draw();
            });

            /*console.log(api.getUserType());
            if (api.getUserType() == "Agent") {

            //hide action column
            oTable.column(6).visible(false);
            }*/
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