define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var dealmanagerview = {};
    dealmanagerview.init = function () {
        initDealDisplay();
    };
    
    dealmanagerview.getCustomContent = function (aData) {
        return "<a href='/CustomerDetail/" + aData.IdLead + "' class='btn-lead-detail' data-id='" + aData.IdLead + "'>" + aData.LeadName + "</a>";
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
        api.setViewCache("dealDisplayColumnsDefs", [
            { "orderable": false, "targets": [5] },
            { "className": "center", "targets": [5] },
            { "searchable": false, "targets": [2, 3, 4, 5, 6] }
        ]);
    }


    return {
        dealmanagerview: dealmanagerview
    };
});