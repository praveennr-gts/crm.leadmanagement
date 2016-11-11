define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var dashboardview = {};

    dashboardview.init = function (callback) {
        initWidgets($("#widgets"));
    };
    function initWidgets(parentContainer, callback) {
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

                parentContainer.html(UIManager.getTemplate({ path: "renderwidget/", template: id, data: { widgetConfig: { bannerLeft: bannerLeft, bannerCenter: bannerCenter, bannerRight: bannerRight}} })).carousel({ interval: false });
                if (callback) callback();
            }
        });
    };

    var listingdetailview = {};
    listingdetailview.getPropertyWebsiteSettings = function (isAdmin, isListingAgent) {
        //for all the other clients  the rule is show property website button if admin or listing's agent
        console.log(isAdmin + " from custom addon getPropertyWebsiteSettings");
        return isAdmin && config.enablePropertyWebsite;

    };
    
    listingdetailview.overridePrintBrochureSettings = function (isAdmin) {
        console.log(isAdmin + " from custom addon overridePrintBrochureSettings");
        if (isAdmin) {
            $("#btn_generateBrochure").parent().show();
        } else {
            $("#btn_generateBrochure").parent().hide();
        }
        return true;
    };

    return {
        dashboardview: dashboardview,
        listingdetailview: listingdetailview
    };
});