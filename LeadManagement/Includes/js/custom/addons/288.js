define(["config", "api", "uimanager"], function (config, api, UIManager) {
    //LISTINGMANAGER
    var listingmanagerview = {};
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
    offlinelistingmanagerview.customTitle = function () {
        $.each($(".customtitle"), function (ind, ele) {
            $(ele).text("Pre-Market Listings");
        });
    };
    var leaddetailview = {};
    leaddetailview.init = function () {
        initListingFilter();
    };
    var listingdetailview = {};
    listingdetailview.customTitle = function () {
        $.each($(".customtitle"), function (ind, ele) {
            $(ele).text("Pre-Market Listings");
        });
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
        leaddetailview: leaddetailview
    };
});