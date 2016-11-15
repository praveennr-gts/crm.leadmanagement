define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var listingdetailview = {};
    var leaddetailview = {};
    var dealdetailview = {};
    dealdetailview.showSendTestimonialsButton = function () {
        return true;
    };
    listingdetailview.addWebsiteUrlUnbrandedLink = function (url) {
        var unbrandedUrl = "";
        unbrandedUrl = "http://" + url + "/?unbranded";
        var html = "<label>Website URL (Unbranded):</label><a target='_blank' style='color:#3d94c0; text-decoration:underline' href='" + unbrandedUrl + "'>" + unbrandedUrl + "</a><br/> ";
        $("#unbranded").html(html);
    };

    leaddetailview.getLeadListingAlertSettings = function (adminMode) {
        return config.enableLeadListingAlert; //CLM-2448
    };

    return {
        listingdetailview: listingdetailview,
        leaddetailview: leaddetailview,
        dealdetailview: dealdetailview
    };
});