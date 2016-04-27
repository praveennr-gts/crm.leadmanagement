define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var listingdetailview = {};

    listingdetailview.addWebsiteUrlUnbrandedLink = function (url) {
        var unbrandedUrl = "";
        unbrandedUrl = "http://" + url + "/?unbranded";
        var html = "<label>Website URL (Unbranded):</label><a target='_blank' style='color:#3d94c0; text-decoration:underline' href='" + unbrandedUrl + "'>" + unbrandedUrl + "</a><br/> ";
        $("#unbranded").html(html);
    };

    return {
        listingdetailview: listingdetailview
    };
});