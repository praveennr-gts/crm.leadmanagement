define(["config", "api", "uimanager"], function (config, api, UIManager) {
    //LISTINGMANAGER
    var listingmanagerview = {};
    listingmanagerview.init = function () {
        initListingFilter();
    };
    var leaddetailview = {};
    leaddetailview.init = function () {
        initListingFilter();
    };
    var campaigndetailview = {};
    campaigndetailview.init = function () {
        initListingFilter();
    };
    var campaignmanagerview = {};
    campaignmanagerview.init = function () {
        initListingFilter();
    };
    function initListingFilter() {
        api.setViewCache("curSymbol", "€");
        api.setViewCache("filterDefaults", {
            "lifestyle": "",
            "propertytype": "",
            "petpolicy": "",
            "beds": "0|0+",
            "baths": "0|0+",
            "keyword": "",
            "si": "other",
            "channel": "",
            "location": "",
            "pricemin": "0|€0",
            "pricemax": "999000000|€Max",
            "sizemin": "0|0 sq.ft.",
            "sizemax": "999000000|Max sq.ft.",
            "openhouse": "",
            "datasourcetype": "",
            "customfilters": "",
            "tcounty": "",
            "dateavailable": "",
            "owner": "",
            "rentalterms": ""
        });

    };
    //END LISTINGMANAGER
    return {
        listingmanagerview: listingmanagerview,
        leaddetailview: leaddetailview,
        campaigndetailview: campaigndetailview,
        campaignmanagerview: campaignmanagerview
    };
});