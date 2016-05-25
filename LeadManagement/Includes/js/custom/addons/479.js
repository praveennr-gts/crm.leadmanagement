define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var dashboardview = {};
    var templatemanagerview = {};
    var contactmanagerview = {};
    var listingdetailview = {};
    var leadmanagerview = {};
    leadmanagerview.getLeadDetailLinkTarget = function() {
        return "_blank";
    };
    //LISTINGDETAIL
    listingdetailview.parseRawData = function () {
        var rawData = api.getViewCache("rawData");
        try {
            var taxRollNo = rawData["ArrayOfResidentialSaleListingDetail"]["ResidentialSaleListingDetail"]["Property"]["ResidentialProperty"]["TaxRollNo"];
            console.log(taxRollNo);
            return { "TaxRollNumber": taxRollNo };
        } catch (ex) {
            //console.log(ex);
            return null;
        }
    },
    //CONCTACTMANAGER
    contactmanagerview.setDefaultGroup = function () {
        $("#contactGroups a[data-statusdisplay='Default']").parent().click();
    };
    //END CONTACTMANAGER

    //TEMPLATE DETAILS 
    templatemanagerview.setDefaultTemplateGroup = function () {
        $(".js-filter-group a[data-statusdisplay='Greetings']").parent().click();
    };
    //END TEMPLATE DETAILS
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
        templatemanagerview: templatemanagerview,
        contactmanagerview: contactmanagerview,
        listingdetailview: listingdetailview,
        leadmanagerview: leadmanagerview
    };
});