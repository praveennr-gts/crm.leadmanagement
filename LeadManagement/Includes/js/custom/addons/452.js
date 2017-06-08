define(["config", "api", "uimanager"], function (config, api, UIManager) {
    //kuper
    var listingdetailview = {};
    var leaddetailview = {};
    var dealdetailview = {};
    var dashboardview = {};
    var templatedetailview = {};
    var documentmanagerview = {};
    var projectmanagerview = {};
    var thememanagerview = {};
    var templatemanagerview = {};

    var addDefaultFolders = function(result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName){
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

    projectmanagerview.initWidgets = function () {
        initWidgets($("#widgets"));
    };

    documentmanagerview.addDefaultFolders = function (result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName) {
        return(addDefaultFolders(result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName));
    };

    thememanagerview.addDefaultFolders = function (result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName) {
        return(addDefaultFolders(result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName));
    };

    templatemanagerview.addDefaultFolders = function (result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName) {
        return(addDefaultFolders(result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName));
    };

    leaddetailview.addDefaultFolders = function (result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName) {
        return(addDefaultFolders(result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName));
    };

    templatedetailview.addDefaultFolders = function (result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName) {
        return(addDefaultFolders(result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName));
    };

    dashboardview.getRssFeedData = function () {
        var data = [];
        data.push({ url: "http://feeds.feedburner.com/inmannews", 
                    type:"rss", 
                    cb:function (response)  {
                        return $.map(response, function (item) {
                                    var thumbnail = {};
                                    if (item["media:content"]) {
                                        thumbnail["title"] = item["media:content"][0]["media:title"][0];
                                        thumbnail["url"] = item["media:thumbnail"][0]["$"]["url"];
                                    } else {
                                        thumbnail = null;
                                    }
                                    return {
                                        iconclass: "dark",
                                        icon: "includes/icon/inman.png",
                                        author: item["dc:creator"],
                                        description: item.description,
                                        link: item.link,
                                        publishedDate: item.pubDate,
                                        title: item.title,
                                        thumbnail: thumbnail
                                    };
                                });
                    } 
        });
        data.push({ url: "http://www.sothebysrealty.com/extraordinary-living-blog/feed/", 
            type:"rss", 
            cb:function (response)  {
                return $.map(response, function (item) {
                    var thumbnail = {};
                    if (item["media:content"]) {
                        thumbnail["title"] = item["media:content"][0]["media:title"][0];
                        thumbnail["url"] = item["media:thumbnail"][0]["$"]["url"];
                    } else {
                        thumbnail = null;
                    }
                    return {
                        iconclass: "",
                        icon: "includes/icon/sothebys.png",
                        author: item["dc:creator"],
                        description: item.description,
                        link: item.link,
                        publishedDate: item.pubDate,
                        title: item.title,
                        thumbnail: thumbnail
                    };
                });
            } 
        });        
        return data;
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
    leaddetailview.addCustomLeadData = function (result) {
        var boolDisplayFlag = (result.DisplayFlag.length > 0);
        var referralPercentage = 0;

        try {
            result.ReferralPercentage = result.ExtraInfoOther.filter(function (ele) {
                return ele.othername == "referralpercentage";
            });

            if (result.ReferralPercentage.length > 0) {
                referralPercentage = result.ReferralPercentage[0].othervalue;
            }
        } catch (ex) {
            console.log(ex);
        }
        if (!boolDisplayFlag || referralPercentage == "" || referralPercentage == 0) return;
        $("#DisplayFlag").append(" <label class='label label-red'>" + referralPercentage + "% </label>");

    };
    leaddetailview.getLeadListingAlertSettings = function (adminMode) {
        return config.enableLeadListingAlert; //CLM-2448
    };

    function initWidgets(parentContainer) {
        api.getWidgetsConfigurations({}, function (response) {
            if (response.Status) {
                var widgetConfigs = response.Data.widgetConfigs;
                if (widgetConfigs.length) {
                    $.each(widgetConfigs, function (ind, configOptions) {
                        //doing it here will allow us to see widget even if toolbars are not available
                        require(["modals/chartwidget-manager"], function (chartWidget) {
                            var widget = new chartWidget($.extend({}, { "parentContainer": parentContainer }, configOptions));
                            widget.init();
                        });
                    });
                }
            }
        });
    }
    return {
        listingdetailview: listingdetailview,
        leaddetailview: leaddetailview,
        dealdetailview: dealdetailview,
        templatedetailview: templatedetailview,
        dashboardview: dashboardview,
        documentmanagerview: documentmanagerview,
        projectmanagerview:projectmanagerview,
        thememanagerview: thememanagerview,
        templatemanagerview: templatemanagerview
    };
});