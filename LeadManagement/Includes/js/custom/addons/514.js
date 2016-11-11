define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var dashboardview = {};
    var contactmanagerview = {};
    var listingdetailview = {};
    var leadmanagerview = {};
    var documentmanagerview = {};
    documentmanagerview.getManagerFolder = function () {
        if (api.getUserRecordType() == "Agent") {
            return null;
        }else {//only corporate or manager can see the managers folder
            return {
                "id": "15",
                "parent": "10",
                "text": "Managers",
                "type": "folder",
                "IdFile": "15",
                "FileName": "Managers",
                "Url": "",
                "DateCreated": "",
                "FileType": "folder",
                "state": { "opened": true }
            };
        }
    };

    leadmanagerview.filterLeadByFlag = function (leads) {
        if (api.getUserRecordType() != "Virtual") return leads;
        return leads.filter(function (lead) {
            return lead["Flag"] == ",Company Lead,";
        });
    };
    listingdetailview.getPropertyWebsiteSettings = function () {

        console.log(api.getUserRecordType());
        return (api.getUserRecordType() == "Virtual");
    };
    listingdetailview.getPropertyDomainSettings = function (isAdmin, isListingAgent) {
        return (isAdmin || isListingAgent) && config.enablePropertyDomain;

    };
    contactmanagerview.BHHSContact = function () {
        return true;
    };

    dashboardview.init = function (callback) {
        initWidgets($("#widgets"), callback);
    };
    function initWidgets(parentContainer) {
        var id = parentContainer.data("idwidgettemplate");

        console.log(id);

        //we should add here page? 
        api.getCustomWidgetConfigurationById({ idcustomwidgettemplate: id }, function (result) {
            if (result.Status) {
                //TODO: later discuss with Brian custom template overloads and widget path...
                var templatepath = result.Data.widget.IdCustomTemplate;
                var widgetConfig = [];
                try {
                    widgetConfig = JSON.parse(result.Data.widget.WidgetConfiguration).sections || [];
                } catch (ex) {
                    //console.log(ex);
                }
                console.log(widgetConfig);
                $.each(widgetConfig, function (ind, section) {
                    //remove empty links 
                    if (section.type == "banner" && section.links.length > 0) {
                        section.links = section.links.filter(function (link) {
                            return link.imageUrl != "";
                        });
                        $.each(section.links, function (i, ele) {
                            ele["index"] = i;
                            ele["displayindex"] = i + 1;
                        });
                    }
                });
                var bannerLeft = widgetConfig.filter(function (ele) {
                    return ele.position == "left";
                })[0];

                var bannerCenter = widgetConfig.filter(function (ele) {
                    return ele.position == "center";
                })[0];
                var bannerRight = widgetConfig.filter(function (ele) {
                    return ele.position == "right";
                })[0];

                console.log({ bannerLeft: bannerLeft, bannerCenter: bannerCenter, bannerRight: bannerRight });

                parentContainer.html(UIManager.getTemplate({ path: "renderwidget/", template: id, data: { widgetConfig: { bannerLeft: bannerLeft, bannerCenter: bannerCenter, bannerRight: bannerRight}} })).carousel({ interval: 1000 * 3 });
                if (callback) callback();
            }
        });
    };


    return {
        dashboardview: dashboardview,
        contactmanagerview: contactmanagerview,
        listingdetailview: listingdetailview,
        leadmanagerview: leadmanagerview,
        documentmanagerview:documentmanagerview
    };
});