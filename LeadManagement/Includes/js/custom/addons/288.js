define(["config", "api", "uimanager"], function (config, api, UIManager) {
    //LISTINGMANAGER
    var listingmanagerview = {};
    var listingdetailview = {};
    var pocketlistingdetailview = {};
    var templatemanagerview = {};
    var templatedetailview = {};
    var dashboardview = {};
    var calendarmanagerview = {};
    var pocketlistingmanagerview = {};
    var documentmanagerview = {};
    var thememanagerview = {};
    var leaddetailview = {};

    listingdetailview.removeAllActionButtons = function (adminOrListingAgent) {
        return !adminOrListingAgent;
    };
    listingdetailview.allowListingAgentCreatePropertyWebsite = function (adminOrListingAgent) {
        return adminOrListingAgent;       
    };

    documentmanagerview.addDefaultFolders = function (result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName) {
        var result = result;
        var idwebsite = api.getIdWebsite();
        rootName = "GoldenGateSIR Documents";
        //CLM-3128 - customizing office folder text for 288 and 398        
        var office_text = "Office"; //region folder
        console.log(idwebsite);
        if (idwebsite == 288) {
            office_text = "Marin Documents";
        } else if (idwebsite == 398) {
            office_text = "Silicon Valley Agents";
        }
        //for 561 we should not display region folder, we only display "company" which is the office for them...
        if (idwebsite == 561) {
            //result = result.filter(function (file) { return file.parent == "20" }).length == 0 ? [] : result;
            //result = [];
            result.splice(0, 0, {
                "id": "0",
                "parent": "#",
                "text": rootName,
                "type": "folder",
                "IdFile": "0",
                "FileName": rootName,
                "Url": "",
                "DateCreated": "",
                "FileType": "folder",
                "state": { "opened": true }
            },
            {
                "id": "20",
                "parent": "0",
                "text": "Company",
                "type": "folder",
                "IdFile": "20",
                "FileName": "Company",
                "Url": "",
                "DateCreated": "",
                "FileType": "folder",
                "state": { "opened": isOfficeAccount }
            });

        } else {
            result.splice(0, 0, {
                "id": "0",
                "parent": "#",
                "text": rootName,
                "type": "folder",
                "IdFile": "0",
                "FileName": rootName,
                "Url": "",
                "DateCreated": "",
                "FileType": "folder",
                "state": { "opened": true }
            },
            {
                "id": "10",
                "parent": "0",
                "text": "Company",
                "type": "folder",
                "IdFile": "10",
                "FileName": "Company",
                "Url": "",
                "DateCreated": "",
                "FileType": "folder",
                "state": { "opened": isOfficeAccount }
            },
            {
                "id": "20",
                "parent": "0",
                "text": office_text,
                "type": "folder",
                "IdFile": "20",
                "FileName": office_text,
                "Url": "",
                "DateCreated": "",
                "FileType": "folder",
                "state": { "opened": isOfficeAccount || isCorporateAccount }
            });
        };

        if (isAgentAccount) {
            result.splice(3, 0, {
                "id": "30",
                "parent": "0",
                "text": "My Documents",
                "type": "folder",
                "IdFile": "30",
                "FileName": "My Storage",
                "Url": "",
                "DateCreated": "",
                "FileType": "folder",
                "state": { "opened": true }
            });
        };
        return result;
    };

    pocketlistingmanagerview.enableMarketingButton = function () {
        $(".btn-listing-marketing").hide();
    };

    dashboardview.init = function (callback) {
        initWidgets($("#widgets"), callback);
    };

    listingdetailview.showCreatePropertyWebsitePrompt = function (ele) {
        ele.show();
        ele.html('Clicking the "Create" button will incur a <span style="font-weight:900">$25 charge</span> for the use of this website for 6 months starting today');
    };

    listingdetailview.customizePropertyWebsiteModal = function (modal) {
        modal.find(".icheck").iCheck('check');
        modal.find(".icheck").iCheck('update');
        modal.find("#chkDedicatedDomain").hide();
    };

    listingdetailview.showUserNameAndPassword = function () {
        return (api.getPermissionGroup() == 800 || api.getPermissionGroup() == 1000);
    };

    dashboardview.enableShowings = function () {
        return config.enableShowings && api.getUserType() == "Agent";
    };

    dashboardview.filterShowings = function (showingsResult) {
        return showingsResult.filter(function (ele) {
            return ele.IdListingAgent == api.getIdUser();
        });
    };
    calendarmanagerview.enableShowings = function () {
        return config.enableShowings && api.getUserType() == "Agent";
    };
    calendarmanagerview.filterShowings = function (showingsResult) {
        return showingsResult.filter(function (ele) {
            return ele.IdListingAgent == api.getIdUser();
        });
    };
    function initWidgets(parentContainer, callback) {
        var id = parentContainer.data("idwidgettemplate");
        api.getCustomWidgetConfigurationById({ idcustomwidgettemplate: id }, function (result) {
            if (result.Status) {
                //TODO: later discuss with Brian custom template overloads and widget path...
                try {
                    var templatepath = result.Data.widget.IdCustomTemplate;
                    var widgetConfig = [];
                    widgetConfig = JSON.parse(result.Data.widget.WidgetConfiguration).sections || [];
                } catch (ex) {
                    console.log(ex);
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
                var companyMessage = widgetConfig.filter(function (ele) {
                    return ele.type == "html";
                })[0];

                var bannerCenter = widgetConfig.filter(function (ele) {
                    return ele.type == "banner" && ele.position == "center";
                })[0];
                var bannerRight = widgetConfig.filter(function (ele) {
                    return ele.type == "banner" && ele.position == "right";
                })[0];

                var tabs = widgetConfig.filter(function (ele) {
                    return ele.type == "tabs";
                })[0];

                var widgetConfigData = { companyMessage: companyMessage, bannerCenter: bannerCenter, bannerRight: bannerRight, tabs: tabs.tabs };
                console.log(widgetConfigData);
                parentContainer.html(UIManager.getTemplate({ path: "renderwidget/", template: id, data: { widgetConfig: widgetConfigData } })).carousel({ interval: false });
                callback();
            }
        });
    };
    templatemanagerview.setDefaultSharedFilter = function () {
        $(".js-filter-shared a[data-statusdisplay='All']").parent().click();
    };

    templatemanagerview.showAddTemplateButton = function (isAdminMode) {
        return isAdminMode;
    };

    listingmanagerview.disableGenerateTemplateButton = function (listingType) {
        //listingType is null for All Listings -> MLS+SIR 
        return listingType && listingType != "AgentListings";
    };
    listingmanagerview.hideActionColumn = function (listingType, n, oTable) {
        if (listingType != "AgentListings") {
            oTable.column(n).visible(false);
        }

    };


    pocketlistingdetailview.init = function () {
        api.setViewCache("enableMapLookup", false);

    };
    pocketlistingdetailview.getContactInfo = function (contactInfo) {
        return contactInfo;
    };

    listingmanagerview.loadDefaultFilter = function () {
        //var defaultArea = api.getUserIdAccount()==?
        var recentFilters = api.loadSessionData("selectedFilters");
        console.log($.isEmptyObject(recentFilters));
        var idwebsite = api.getIdWebsite();
        var defaultarea = "";
        if (idwebsite == 288) {
            defaultarea = "114869:200006006041|Marin County:200006006041";
        } else if (idwebsite == 398) {
            defaultarea = "508680:200006006127|Silicon Valley:200006006127";
        } else if (idwebsite == 395) {
            defaultarea = ["114849:200006006001|Alameda County:200006006001", "114855:200006006013|Contra Costa County:200006006013"]
        }
        console.log("defaultarea" + defaultarea);
        if (recentFilters == null) {
            api.saveSessionData("selectedFilters", {
                "lifestyle": "",
                "propertytype": "",
                "petpolicy": "",
                "beds": "0|0+",
                "baths": "0|0+",
                "keyword": "",
                "si": "",
                "channel": "119603|Sales",
                "location": "",
                "pricemin": "0|$0",
                "pricemax": "999000000|$Max",
                "sizemin": "0|0 sq.ft.",
                "sizemax": "999000000|Max sq.ft.",
                "openhouse": "",
                "datasourcetype": "",
                "parking": "",
                "lotacreage": "",
                "customfilters": "",
                "areas": defaultarea,
                "agent": ""
            });

        }
    };
    //END LISTINGMANAGER
    //OFFLINELISTINGS - PRE-MARKET
    var offlinelistingmanagerview = {};

    offlinelistingmanagerview.getListingsByFlag = function (filters, callback) {
        //filterListings(flag);
        //myprivate - agentlistings that are filtered by idmls - DB Private or Pre-Market
        var flag = api.getViewCache("offlinetype");
        if (flag == "myoffline") { //limit by agent
            api.getMyListings($.extend({}, { type: ListingTypeEnum.OFFLINE }, filters), function (response) {
                if (response.Status) {
                    response.Data.listings = response.Data.listings.filter(function (listing) {
                        return listing.IdMLS.toLowerCase() == "db private" || listing.IdMLS.toLowerCase() == "pre-market";
                    });
                    ///WARNING - assumption that we dont have more than 500 records in offline pipeline
                    response.Data.totalListingCount = response.Data.listings.length;
                    //console.log(response.Data.totalListingCount);
                }
                callback(response);
            });
        } else if (flag == "dboffline") {
            api.getOfflineListings(filters, function (response) {
                if (response.Status) { //Broker will have the same as my offline listings, agent will have dboffline and agent's offline listings (with filters)
                    response.Data.listings = response.Data.listings.filter(function (listing) {
                        return listing.IdMLS.toLowerCase() == "db private" || listing.IdMLS.toLowerCase() == "gg private";
                    });

                    response.Data.totalListingCount = response.Data.listings.length;

                    callback(response);
                    /*
                    if (api.getUserType() == "Broker") {
                        response.Data.listings = response.Data.listings.filter(function (listing) {
                            return listing.IdMLS.toLowerCase() == "db private" || listing.IdMLS.toLowerCase() == "pre-market" || listing.IdMLS.toLowerCase() == "gg private";
                        });
                        response.Data.totalListingCount = response.Data.listings.length;
                        callback(response);
                    } else { //for agent
                        //console.log(response.Data.listings);
                        response.Data.listings = response.Data.listings.filter(function (listing) {
                            return listing.IdMLS.toLowerCase() == "db private" || listing.IdMLS.toLowerCase() == "gg private";
                        });
                        //console.log(response.Data.listings);
                        api.getMyListings($.extend({}, { type: ListingTypeEnum.OFFLINE }, filters), function (resp) {
                            if (resp.Status) {
                                var agentOfflineListings = resp.Data.listings.filter(function (listing) {
                                    return listing.IdMLS.toLowerCase() == "db private" || listing.IdMLS.toLowerCase() == "pre-market" || listing.IdMLS.toLowerCase() == "gg private";
                                });
                                //console.log(agentOfflineListings.length);
                                ///WARNING - assumption that we dont have more than 500 records in offline pipeline
                                                             
                                response.Data.listings = response.Data.listings.concat(agentOfflineListings);

                                for (var i = 0; i < response.Data.listings.length; ++i) {
                                    for (var j = i + 1; j < response.Data.listings.length; ++j) {
                                        if (response.Data.listings[i].IdListing === response.Data.listings[j].IdListing)
                                            response.Data.listings.splice(j--, 1);
                                    }
                                }

                                //console.log(response.Data.listings.length);
                                response.Data.totalListingCount = response.Data.listings.length;
                                //console.log(response.Data.totalListingCount);
                                callback(response);
                            }
                            
                        });
                    }*/
                }

            });
        }
    };
    offlinelistingmanagerview.init = function (id) {
        var offlinetype = "offline";
        if (id) {
            if (id == "MyPrivate") {
                offlinetype = "myoffline";

            } else if (id == "DBPrivate") {
                offlinetype = "dboffline";
            }
        }
        api.setViewCache("offlinetype", offlinetype);
    };
    offlinelistingmanagerview.hideActionColumn = function (n, oTable) {
        console.log(api.getViewCache("offlinetype"));
        if (api.getViewCache("offlinetype") == "dboffline") {
            oTable.column(n).visible(false);
        }
    };

    leaddetailview.init = function () {
        initListingFilter();
    };
    leaddetailview.addCustomLeadData = function (result) {
        var boolDisplayFlag = (result.DisplayFlag.length > 0);
        var referralPercentage = 0;

        try {
            result.ReferralPercentage = result.ExtraInfoOther.filter(function (ele) {
                return ele.othername == "referralpercentage";
            });

            if (result.ReferralPercentage.length > 0) {
                referralPercentage = result.ReferralPercentage[0].othervalue;
            }
        } catch (ex) {
            console.log(ex);
        }
        if (!boolDisplayFlag || referralPercentage == "" || referralPercentage == 0) return;
        $("#DisplayFlag").append(" <label class='label label-red'>" + referralPercentage + "% </label>");

    };

    function initListingFilter() {
        api.setViewCache("filterDefaults", {
            "lifestyle": "",
            "propertytype": "",
            "petpolicy": "",
            "beds": "0|0+",
            "baths": "0|0+",
            "keyword": "",
            "si": "",
            "channel": "119603|Sales",
            "location": "",
            "pricemin": "0|$0",
            "pricemax": "999000000|$Max",
            "sizemin": "0|0 sq.ft.",
            "sizemax": "999000000|Max sq.ft.",
            "openhouse": "",
            "datasourcetype": "",
            "parking": "",
            "lotacreage": "",
            "customfilters": "",
            "areas": "114869:200006006041|Marin County:200006006041",
            "agent": "",
            "office":"",
            "neighborhood": ""
        });
    };
    var masterview = {};

    masterview.formatNavbar = function () {
        
        var idwebsite = api.getIdWebsite();
        //bay sir - 395
        var links = [];
        if (idwebsite == 398) {

            //silicon valley overrides
            links.push({ href: "https://solo.realogyfg.com/SSO/SIR/Account/LogOn/Access", target: "_blank", text: "Access/DASH" });
            links.push({ href: "http://pro.mlslistings.com/Account/Login.aspx", target: "_blank", text: "MLS Listings" });
            links.push({ href: "https://pr.transactiondesk.com/", target: "_blank", text: "SVAR - PRDS Forms" });
            links.push({ href: "https://www.zipformplus.com/", target: "_blank", text: "CAR - Zipforms" });
            links.push({ href: "https://www.docusign.com/", target: "_blank", text: "Docusign" });
            links.push({ href: "http://www.trpoint.com/App2/Login.aspx", target: "_blank", text: "Transaction Point" });

            links.push({ href: "https://docs.google.com/forms/d/e/1FAIpQLScBQ0VxfAUN6rXvdUOyrUP4D0K_Fcu5uEhNO4oKKy0yQDpzrw/viewform", target: "_blank", text: "Commission Demand Generator" });
            links.push({ href: "https://www.realscout.com/agents/sign_in", target: "_blank", text: "RealScout", style: "background:linear-gradient(to left,#134366 0, #134366 10%, white 10%, white 80%, #134366 10%,#134366 )no-repeat;background-size:100% 1px ;" });

            links.push({ href: "http://www.sfgate.com/openhomes/", target: "_blank", text: " Open House-SF Chron" });
            links.push({ href: "https://login.microsoftonline.com/", target: "_blank", text: "Office 365 Webmail", style: "background:linear-gradient(to left,#134366 0, #134366 10%, white 10%, white 80%, #134366 10%, #134366 )no-repeat; background-size:100% 1px ;" });
            links.push({ href: "/SSO?ConsumerServiceUrl=http://resources.ggsir.com/&RelayState=Dashboard&Issuer=http://resources.ggsir.com/wp-content/plugins/miniorange-saml-20-single-sign-on/", target: "_blank", text: "GGSIR Resources", style: "background:linear-gradient(to left,#134366 0, #134366 10%, white 10%, white 80%, #134366 10%,#134366 )no-repeat;background-size:100% 1px ;" });


        } else {

            links.push({ href: "https://solo.realogyfg.com/SSO/SIR/Account/LogOn/Access", target: "_blank", text: "Access/DASH" });
            links.push({ href: "http://norcalmls.rapmls.com/", target: "_blank", text: "BARIES MLS" });
            links.push({ href: "https://www.zipformplus.com/", target: "_blank", text: "CAR - Zipforms" });
            links.push({ href: "https://www.docusign.com/", target: "_blank", text: "Docusign" });
            links.push({ href: "https://www.dotloop.com/", target: "_blank", text: "Dotloop" });
            links.push({ href: "https://www.realscout.com/agents/sign_in", target: "_blank", text: "RealScout" });
            links.push({ href: "http://www.marinij.com/open-homes", target: "_blank", text: "Open House-Marin IJ", style: "background:linear-gradient(to left,#134366 0, #134366 10%, white 10%, white 80%, #134366 10%,#134366 )no-repeat;background-size:100% 1px ;" });
            links.push({ href: "http://www.sfgate.com/openhomes/", target: "_blank", text: " Open House-SF Chron" });
            links.push({ href: "https://login.microsoftonline.com/", target: "_blank", text: "Office 365 Webmail", style: "background:linear-gradient(to left,#134366 0, #134366 10%, white 10%, white 80%, #134366 10%, #134366 )no-repeat; background-size:100% 1px ;" });
            links.push({ href: "/SSO?ConsumerServiceUrl=http://resources.ggsir.com/&RelayState=Dashboard&Issuer=http://resources.ggsir.com/wp-content/plugins/miniorange-saml-20-single-sign-on/", target: "_blank", text: "GGSIR Resources", style: "background:linear-gradient(to left,#134366 0, #134366 10%, white 10%, white 80%, #134366 10%,#134366 )no-repeat;background-size:100% 1px ;" });

        }  
        var linksHtml = UIManager.getTemplate({ path: "misc/", template: "customNavBar", data: { links: links } });
        //console.log("formatNavbar.." + linksHtml);
        $("#Links").html(linksHtml);        

    };

    return {
        masterview: masterview,
        offlinelistingmanagerview: offlinelistingmanagerview,
        listingdetailview: listingdetailview,
        listingmanagerview: listingmanagerview,
        leaddetailview: leaddetailview,
        pocketlistingdetailview: pocketlistingdetailview,
        templatemanagerview: templatemanagerview,
        templatedetailview: templatedetailview,
        dashboardview: dashboardview,
        calendarmanagerview: calendarmanagerview,
        pocketlistingmanagerview: pocketlistingmanagerview,
        documentmanagerview: documentmanagerview,
        thememanagerview: thememanagerview       
    };
});