define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var dashboardview = {};
    var leaddetailview = {};

    //LEADDETAIL
    leaddetailview.toggleActivityButton = function () {
        console.log("toggleActivityButton");
       
        $(".iButton-icons").iButton("toggle");
        $("#activityHistory").show();
        $("#leadChart").hide();
    };
    //END LEADDETAIL
    //DASHBOARD
    dashboardview.init = function () {
        $("#tagsummary [data-toggle=crm-buttons]").data("action", getTagCount);

        $("body").on("click", ".tagcontact", function (e) {
            var tag = $(e.currentTarget).closest("li").data("tag");
            UIManager.navigateTo("contactmanager", { tag: tag });
        });
    };

    dashboardview.loadTab = function (tab) {
        if (tab == "#tagsummary") {
            getTagCount();
        }
    };

    function getTagCount() {
        console.log("in getTagCount");
        var data = {};
        api.getTagCount(data, function (response) {
            if (response.Status) {
                var result = response.Data.tagSummaryCount;
                var context = { records: result };
                $("#tagCount").html(UIManager.getTemplate({ path: "misc/", template: "tagcount", data: context }));
            }
        });
    }

    //END DASHBOARD


    return {
        dashboardview: dashboardview,
        leaddetailview: leaddetailview
    };
});