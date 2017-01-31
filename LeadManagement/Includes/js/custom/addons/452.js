define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var listingdetailview = {};
    var leaddetailview = {};
    var dealdetailview = {};
    var dashboardview = {};
    dashboardview.getRssFeedUrls = function () {
        var urls = [];
        urls.push({ "iconclass":"dark", "icon": "includes/icon/inman.png", url: "http://feeds.feedburner.com/inmannews" });
        urls.push({ "iconclass": "", "icon": "includes/icon/sothebys.png", url: "http://www.sothebysrealty.com/extraordinary-living-blog/feed/" });
        return urls;
    };
    dealdetailview.showSendTestimonialsButton = function () {
        return true;
    };
    listingdetailview.addWebsiteUrlUnbrandedLink = function (url) {
        var unbrandedUrl = "";
        unbrandedUrl = "http://" + url + "/?unbranded";
        var html = "<label>Website URL (Unbranded):</label><a target='_blank' style='color:#3d94c0; text-decoration:underline' href='" + unbrandedUrl + "'>" + unbrandedUrl + "</a><br/> ";
        $("#unbranded").html(html);
    };
    listingdetailview.getListingReportUrl = function (listingId) {
        return "http://listingreport.kuperrealty.com/?IdListing=" + listingId;
    };
    listingdetailview.enableListingReport = function () {
        return true;
    };
    leaddetailview.getLeadListingAlertSettings = function (adminMode) {
        return config.enableLeadListingAlert; //CLM-2448
    };

    return {
        listingdetailview: listingdetailview,
        leaddetailview: leaddetailview,
        dealdetailview: dealdetailview,
        dashboardview:dashboardview
    };
});