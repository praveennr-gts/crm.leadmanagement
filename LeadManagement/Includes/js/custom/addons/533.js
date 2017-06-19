define(["config", "api", "uimanager"], function (config, api, UIManager) {
    //warburg
    var listingdetailview = {};
    var thememanagerview = {};
    var dashboardview = {};
    dashboardview.enableReplaceExclusiveWithAgentListings = function () {
        return true;
    };
    dashboardview.sameHeightExclusiveAnnouncementAndRecentInquiries = function () {
        $("#latestMessages").css({
            'height': $("#DataTables_Table_2_wrapper").height(),
            'overflow-y': 'auto'
        });
    };
    thememanagerview.setDefaultThemeGroup = function (page) {
        if (page == "company")
            $(".js-filter-group  a[data-statusdisplay='Culturally Inclined']").parent().trigger("click.filterGroup");
        else if (page=="xcelerate")
            $(".js-filter-group  a[data-statusdisplay='All']").parent().trigger("click.filterGroup");
    };
    listingdetailview.requestPrintApprovalButton = function (IdAppUser, IdDocument) {
        if (IdAppUser == api.getIdAppUser() && api.getUserType() == "Agent") {
            return '<button class="tip btn btn-gold js-approve-print" title="Submit to marketing for approval" data-id="' + IdDocument + '"><i class="icon-print"></i></button>';
        } else {
            return "";
        }
    }
    listingdetailview.getColorArr = function () {
        return [{ Key: "Agent Marketing/Spending", Value: "#898CFF" },
                { Key: "Broker Direct Mail", Value: "#FF89B5" },
                { Key: "Corporate Just Listed", Value: "#FFDC89" },
                { Key: "Floorplans", Value: "#90D4F7" },
                { Key: "Homes Magazine", Value: "#71E096" },
                { Key: "New Development Costs", Value: "#F5A26F" },
                { Key: "New York Observer", Value: "#668DE5" },
                { Key: "NYT DIGITAL", Value: "#ED6D79" },
                { Key: "NYT House and Home", Value: "#5AD0E5" },
                { Key: "Photography Expense", Value: "#DA97E0" },
                { Key: "Property Brochures", Value: "#CFF381" },
                { Key: "Signage Costs", Value: "#FF96E3" },
                { Key: "Wall Street Journal - Media", Value: "#BB96FF" },
                { Key: "Wall Street Journal Digital", Value: "#67EEBD" }
        ];
    };
    listingdetailview.init = function() {
        api.setViewCache("curSymbol", "$");
        api.setViewCache("enableListingSupport", true);
    };
    listingdetailview.getListingReportUrl = function (listingId) {
        return " http://warburg-listingreport.crm.gabriels.net/?IdListing=" + listingId;
    };
    listingdetailview.enableListingReport = function () {

        return true;
    };
    return {
        listingdetailview: listingdetailview,
        thememanagerview: thememanagerview,
        dashboardview:dashboardview
    };
});