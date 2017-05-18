define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var dashboardview = {};
    var templatemanagerview = {};
    
    var listingdetailview = {};
    var leadmanagerview = {};
    var contactmanagerview = {};

    contactmanagerview.allowUploadContactOverwrite = function () { return true;}
    leadmanagerview.getLeadDetailLinkTarget = function () {
        return "_blank";
    };
    //LISTINGDETAIL
    listingdetailview.enablePropertySettings = function () {
        return true;
    };
    listingdetailview.allowEditOpenHouseShowing = function () {
        return true;
    };
    listingdetailview.showSiteSettingsModal = function (idlisting) {
        //query here or change loadModal on listingdetail? so here...
        var getSiteSettings = function (modal) {
            var settings = [];
            var controls = modal.find(".js-setting");
            $.each(controls, function (ind, ele) {
                settings.push({ "key": $(ele).find(".js-propname").val().toUpperCase(), "value": $(ele).find(".js-propvalue").val().toUpperCase() });
            });
            settings = settings.filter(function (obj) {
                return obj.key != "";
            });
            console.log(settings);
            return JSON.stringify(settings);
        };
        var setSiteSettings = function (siteSettings) {
            var settings = [];                      
            for (var i = 0; i < 5; i++) {               
                settings.push({ "key": "", "value": "" });                       
            };
            if (siteSettings.length > 0) {
                for (var j = 0; j < siteSettings.length; j++) {
                    settings[j] = siteSettings[j];
                }
            }
            return settings;
        }
        api.getPropertyWebsite({ idlisting: idlisting }, function (response) {
            var siteData = response.Data.propertyWebsite;
            var siteSettings = [];
            try{
                siteSettings = JSON.parse(siteData.SiteSettings);
            } catch (ex) {
                console.log(ex);
            }
            console.log(setSiteSettings(siteSettings));
            //return;
            var modal = UIManager.loadModal("modal-propertywebsite-settings",
                { SiteSettings: setSiteSettings(siteSettings) },
                {},
                function (formData, modalComplete) {                    
                    api.updatePropertyWebsiteSettings($.extend({}, siteData, { SiteSettings: getSiteSettings(modal) }), function (result) {
                        modalComplete(result);
                    });
                }, true).modal("show");
           
        });
    };
    
    listingdetailview.parseRawData = function() {
        var rawData = api.getViewCache("rawData");
        try {
            var taxRollNo = rawData["ArrayOfResidentialSaleListingDetail"]["ResidentialSaleListingDetail"]["Property"]["ResidentialProperty"]["TaxRollNo"];
            console.log(taxRollNo);
            return { "TaxRollNumber": taxRollNo };
        } catch(ex) {
            //console.log(ex);
            return null;
        }
    };
   

    //TEMPLATE DETAILS 
    templatemanagerview.setDefaultTemplateGroup = function () {
        $(".js-filter-group a[data-statusdisplay='Greetings']").parent().click();
    };
    //END TEMPLATE DETAILS
    //DASHBOARD
    dashboardview.init = function (callback) {
        $("#tagsummary [data-toggle=crm-buttons]").data("action", getTagCount);

        $("body").on("click", ".tagcontact", function (e) {
            var tag = $(e.currentTarget).closest("li").data("tag");
            UIManager.navigateTo("contactmanager", { tag: tag });
        });
        if (callback) callback();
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
        contactmanagerview:contactmanagerview, 
        listingdetailview: listingdetailview,
        leadmanagerview: leadmanagerview
    };
});