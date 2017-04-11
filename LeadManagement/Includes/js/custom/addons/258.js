define(["config", "api", "uimanager"], function (config, api, UIManager) {
    //atlanta
    
    var dashboardview = {};
    

   
    dashboardview.getRssFeedUrls = function () {
        var urls = [];
        urls.push({ "iconclass": "dark", "icon": "includes/icon/inman.png", url: "http://feeds.feedburner.com/inmannews" });
        urls.push({ "iconclass": "", "icon": "includes/icon/sothebys.png", url: "http://www.sothebysrealty.com/extraordinary-living-blog/feed/" });
        return urls;
    };
    
    return {        
        dashboardview: dashboardview
    };
});