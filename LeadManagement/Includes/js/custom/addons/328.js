//warren lewis
define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var listingdetailview = {};

    listingdetailview.isBrokerListing = function (brokerlisting, agentlisting) {
        return brokerlisting || agentlisting;
    };

    return {
        listingdetailview: listingdetailview
    };
});