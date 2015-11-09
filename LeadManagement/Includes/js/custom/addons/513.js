define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var dealmanagerview = {};
    dealmanagerview.init = function () {
        initDealDisplay();
    };
    function initDealDisplay() {
        api.setViewCache("dealDisplayColumns", [
            { "data": "DisplayAddress" },
            { "data": "LeadName", "width": "180px" },
            { "data": null },
            { "data": "ClosingDate" },
            { "data": "ContractPrice" },
            { "data": "IdDealStatus" },
            { "data": "IdDeal", "width": "70px" }
        ]);
    }

    dealmanagerview.getDataTableOptions = function() {
        return {
            "autoWidth": false,
            "lengthChange": false,
            "language": {
                "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                "emptyTable": "<span> No records found ...</span>"
            },
            "pagingType": "full_numbers",
            "dom": "<\"table-header\">t<\"table-footer\"ip>",
            "ajax": function(data, callback) {
                api.getDeals({ }, function(result) {
                    if (result.Status) {
                        api.setViewCache("dealsLookup", result.Data.deals);
                        callback({ "data": result.Data.deals });
                    }

                });
            },
            "columns": [
                { "data": "DisplayAddress" },
                { "data": null, "width": "250px" },
                { "data": "ClosingDate" },
                { "data": "ContractPrice" },
                { "data": "IdDealStatus" },
                { "data": "IdDeal", "width": "80px" }
            ],
            "columnDefs": [
                { "orderable": false, "targets": [5] },
                { "className": "center", "targets": [5] }
            ],
            "rowCallback": function(nRow, aData) {
                var agents = [];
                if (aData.NameAgentList !== "") agents.push(aData.NameAgentList);
                if (aData.NameAgentBuy !== "") agents.push(aData.NameAgentBuy);
                if (agents.length == 0) agents = "";
                else agents = agents.join(", ");
                $('td:eq(1)', nRow).html(agents);
                $('td:eq(2)', nRow).html(getShortDateString(new Date(aData.ClosingDate)));
                $('td:eq(3)', nRow).html(formatMoney(aData.ContractPrice, 0, "", ",", "$")); //format with no decimal digits
                $('td:eq(4)', nRow).html(getKeyByValue(api.getDealStatus(), aData.IdDealStatus));
                var actionhtml = "<button class='tip btn btn-blue commission' title='Edit' data-id='" + aData.IdDeal + "'><i class='icon-book'></i></button>";
                $('td:eq(5)', nRow).html(actionhtml);
                $(nRow).find(".tip").tooltip("destroy").tooltip();
            },
            "footerCallback": function(thead, data, start, end, display) {
                $("#lbl_count").html(display.length);
            }
        };
    };

    return {
        dealmanagerview: dealmanagerview
    };
});