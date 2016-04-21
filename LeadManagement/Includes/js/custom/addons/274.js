define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var listingdetailview = {};

    listingdetailview.addWebsiteUrlUnbrandedLink = function (url) {
        var html = "<label>Website URL (Unbranded):</label><a target='_blank' style='color:#3d94c0; text-decoration:underline' href='" + url + "'>" + url + "</a><br/> ";
        $("#unbranded").html(html);
    };

    return {
        listingdetailview: listingdetailview
    };
});