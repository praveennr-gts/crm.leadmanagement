define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var leadmanagerview = {};
    leadmanagerview.getDefaultFlag = function () {
        
        if ((api.getUserType() == "Broker" && api.getPermissionGroup() == 1050))
            return  "International / Referral";
        else
            return null;
    };

    var leaddetailview = {};
    leaddetailview.getDefaultFlag = function () {
        if ((api.getUserType() == "Broker" && api.getPermissionGroup() == 1050))
            return "International / Referral";
        else
            return null;
    };

    return {
        leadmanagerview: leadmanagerview,
        leaddetailview:leaddetailview
    };
});