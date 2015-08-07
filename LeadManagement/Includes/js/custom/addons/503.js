define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var leadmanagerview = {};

    //LEADMANAGER
    leadmanagerview.init = function (options) {
        api.setViewCache("isTransaction", (options["id"] == "Transaction"));
    };
    leadmanagerview.setDefaultFilterByLeadType = function () {
        var val;
        if (api.getViewCache("isTransaction")) {
            
            val = api.getLeadType().filter(function (t) { return t.Key.indexOf("Transaction") > -1; })[0].Value;
            $("#leadType").find("select").val(val);
            $("#myLeads table").DataTable().column(8).search(paddingWithZeros(val)).draw();
            $.uniform.update();
            
        }else {
            val = api.getLeadType().filter(function (t) { return t.Key.indexOf("Transaction") == -1; })[0].Value;
            $("#leadType").find("select").val(val);
            $("#myLeads table").DataTable().column(8).search(paddingWithZeros(val)).draw();
            $.uniform.update();
        }
    };
    //END LEADMANAGER


    return {
        leadmanagerview: leadmanagerview
    };
});