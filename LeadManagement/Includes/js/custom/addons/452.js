define(["config", "api", "uimanager"], function (config, api, UIManager) {
    //kuper
    var listingdetailview = {};
    var leaddetailview = {};
    var dealdetailview = {};
    var dashboardview = {};
    var documentmanagerview = {};

    documentmanagerview.addDefaultFolders = function (result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName) {

        result.splice(0, 0, {
            "id": "0",
            "parent": "#",
            "text": rootName,
            "type": "folder",
            "IdFile": "0",
            "FileName": rootName,
            "Url": "",
            "DateCreated": "",
            "FileType": "folder",
            "state": { "opened": true }
        },

                        {
                            "id": "20",
                            "parent": "0",
                            "text": "Company",
                            "type": "folder",
                            "IdFile": "20",
                            "FileName": "Office",
                            "Url": "",
                            "DateCreated": "",
                            "FileType": "folder",
                            "state": { "opened": isOfficeAccount || isCorporateAccount }
                        });

        if (isAgentAccount) {
            result.splice(3, 0, {
                "id": "30",
                "parent": "0",
                "text": "My Storage",
                "type": "folder",
                "IdFile": "30",
                "FileName": "My Storage",
                "Url": "",
                "DateCreated": "",
                "FileType": "folder",
                "state": { "opened": true }
            });
        }
        return result;


    };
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
        dashboardview: dashboardview,
        documentmanagerview: documentmanagerview
    };
});