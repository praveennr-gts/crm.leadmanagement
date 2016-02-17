define(["config", "api", "uimanager"], function (config, api, UIManager) {
    //LISTINGMANAGER
    var listingmanagerview = {};
    var listingdetailview = {};
    var pocketlistingdetailview = {};
    var templatemanagerview = {};


    templatemanagerview.setDefaultSharedFilter = function () {
        $(".js-filter-shared a[data-statusdisplay='Shared']").parent().click();
    };

    templatemanagerview.showAddTemplateButton = function (isAdminMode) {
        return isAdminMode;
    };


    pocketlistingdetailview.init = function () {
        api.setViewCache("enableMapLookup", false);
    };
    pocketlistingdetailview.getContactInfo = function (contactInfo) {
        return contactInfo;
    };
    listingmanagerview.loadDefaultFilter = function () {

        var recentFilters = api.loadSessionData("selectedFilters");
        console.log($.isEmptyObject(recentFilters));
        if (recentFilters == null || $.isEmptyObject(recentFilters)) {
            api.saveSessionData("selectedFilters", { "lifestyle": "",
                "propertytype": "",
                "petpolicy": "",
                "beds": "0|0+",
                "baths": "0|0+",
                "keyword": "",
                "si": "",
                "channel": "119603|Sales",
                "location": "",
                "pricemin": "0|$0",
                "pricemax": "999000000|$Max",
                "sizemin": "0|0 sq.ft.",
                "sizemax": "999000000|Max sq.ft.",
                "openhouse": "",
                "datasourcetype": "",
                "customfilters": "",
                "tcounty": "121091:200006006041|MARIN COUNTY:200006006041",
                "agent": ""
            });

        }
    };
    //END LISTINGMANAGER
    //OFFLINELISTINGS - PRE-MARKET
    var offlinelistingmanagerview = {};

    offlinelistingmanagerview.getListingsByFlag = function (filters, callback) {
        //filterListings(flag);
        //myprivate - agentlistings that are filtered by idmls - DB Private or Pre-Market
        var flag = api.getViewCache("offlinetype");
        if (flag == "myoffline") { //limit by agent
            api.getMyListings($.extend({}, { type: ListingTypeEnum.OFFLINE }, filters), function (response) {
                if (response.Status) {
                    response.Data.listings = response.Data.listings.filter(function (listing) {
                        return listing.IdMLS.toLowerCase() == "db private" ||
                            listing.IdMLS.toLowerCase() == "pre-market";
                    });
                    ///WARNING - assumption that we dont have more than 500 records in offline pipeline
                    response.Data.totalListingCount = response.Data.listings.length;
                    console.log(response.Data.totalListingCount);
                }
                callback(response);
            });
        } else if (flag == "dboffline") {
            api.getOfflineListings(filters, function (response) {
                if (response.Status) {
                    response.Data.listings = response.Data.listings.filter(function (listing) {
                        return listing.IdMLS.toLowerCase() == "db private";
                    });
                    ///WARNING - assumption that we dont have more than 500 records in offline pipeline
                    response.Data.totalListingCount = response.Data.listings.length;
                    console.log(response.Data.totalListingCount);
                }
                callback(response);
            });
        }
    };
    offlinelistingmanagerview.init = function (id) {
        var offlinetype = "offline";
        if (id) {
            if (id == "MyPrivate") {
                offlinetype = "myoffline";

            } else if (id == "DBPrivate") {
                offlinetype = "dboffline";
            }
        }
        api.setViewCache("offlinetype", offlinetype);
    };


    var leaddetailview = {};
    leaddetailview.init = function () {
        initListingFilter();
    };
    leaddetailview.displayReferralPercentage = function (boolDisplayFlag, referralPercentage) {
        if (!boolDisplayFlag || referralPercentage == "" || referralPercentage == 0) return;
        $("#DisplayFlag").append(" <label class='label label-red'>" + referralPercentage + "% </label>");
    };


    function initListingFilter() {
        api.setViewCache("filterDefaults", {
            "lifestyle": "",
            "propertytype": "",
            "petpolicy": "",
            "beds": "0|0+",
            "baths": "0|0+",
            "keyword": "",
            "si": "",
            "channel": "119603|Sales",
            "location": "",
            "pricemin": "0|$0",
            "pricemax": "999000000|$Max",
            "sizemin": "0|0 sq.ft.",
            "sizemax": "999000000|Max sq.ft.",
            "openhouse": "",
            "datasourcetype": "",
            "customfilters": "",
            "tcounty": "121091:200006006041|MARIN COUNTY:200006006041",
            "agent": ""
        });
    };
    return {
        offlinelistingmanagerview: offlinelistingmanagerview,
        listingdetailview: listingdetailview,
        listingmanagerview: listingmanagerview,
        leaddetailview: leaddetailview,
        pocketlistingdetailview: pocketlistingdetailview,
        templatemanagerview: templatemanagerview

    };
});