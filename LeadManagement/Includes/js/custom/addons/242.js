define(["config", "api", "uimanager"], function (config, api, UIManager) {    

    var listingdetailview = {};
    listingdetailview.getPropertyWebsiteSettings = function (isAdmin, isListingAgent) {
        //for all the other clients  the rule is show property website button if admin or listing's agent
        console.log(isAdmin + " from custom addon getPropertyWebsiteSettings");
        return isAdmin && config.enablePropertyWebsite;

    };
  
    return {       
        listingdetailview: listingdetailview
    };
});