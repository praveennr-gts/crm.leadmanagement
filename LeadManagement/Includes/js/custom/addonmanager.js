define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var AddonManager = {},
        //561 - GGSIR global?
        shared = { 
            398: 288, //silicon valley
            561: 288, //marin - 288
            395: 288 //bay sir
        },
       
        defaultAddon = {
            masterview: {
                formatNavbar: function () {
                    console.log("formatNavbar in addonmanager.js");
                    return;
                }
            },
            documentmanagerview: {
                getManagerFolder: function () {
                    return null;
                },
                addDefaultFolders: function (result, isAgentAccount, isOfficeAccount, isCorporateAccount, rootName) {

                    var is_SIR_CIRE_Affiliate = (api.getUserIdAccountGroup() == 170 || api.getUserIdAccountGroup() == 10);
                    //console.log(api.getUserIdAccountGroup());
                    var getAllFolders = function (result) {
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
                            "state": { "opened": isCorporateAccount }
                        },
                        { 
                            "id": "20",
                            "parent": "0",
                            "text": "Office",
                            "type": "folder",
                            "IdFile": "20",
                            "FileName": "Office",
                            "Url": "",
                            "DateCreated": "",
                            "FileType": "folder",
                            "state": { "opened": isOfficeAccount || isCorporateAccount }
                        });

                        if (isAgentAccount) {
                            result.splice(3, 0, { "id": "30",
                                "parent": "0",
                                "text": "My Storage",
                                "type": "folder",
                                "IdFile": "30",
                                "FileName": "My Storage",
                                "Url": "",
                                "DateCreated": "",
                                "FileType": "folder",
                                "state": { "opened": true }
                            });
                       
                        }
                        return result;
                    };
                    var getFoldersNoCompany = function(result){
                        //we need to remove elements with parent 10 since we don't show them in order to avoid Uncaught TypeError: Cannot read property 'children' of undefined
                        for (i=0; i<result.length; i++){
                            if (result[i].parent == "10") {
                                result.splice(i, 1);
                            }
                        };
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
                        },  {
                            "id": "20",
                            "parent": "0",
                            "text": "Office",
                            "type": "folder",
                            "IdFile": "20",
                            "FileName": "Office",
                            "Url": "",
                            "DateCreated": "",
                            "FileType": "folder",
                            "state": { "opened": isOfficeAccount }
                        });

                        if (isAgentAccount) {
                            result.splice(2, 0, {
                                "id": "30",
                                "parent": "0",
                                "text": "My Storage",
                                "type": "folder",
                                "IdFile": "30",
                                "FileName": "My Storage",
                                "Url": "",
                                "DateCreated": "",
                                "FileType": "folder",
                                "state": { "opened": true }
                            });
                        }
                        return result;
                    };

                    if (is_SIR_CIRE_Affiliate || config.enableSingleAccount ) {
                        return getFoldersNoCompany(result);    
                    } else {
                        return getAllFolders(result);
                    }
                }
            },
            dealdetailview: {
                init: function () {
                },
                showSendTestimonialsButton: function () { return false;}
            },
            dealmanagerview: {
                init: function () {
                },
                getCustomContent: function (aData) {
                    return aData.DealSide;
                }
            },
            dashboardview: {
                init: function (callback) {
                    if (callback)
                        callback();
                },
                sameHeightExclusiveAnnouncementAndRecentInquiries: function () {
                    return null;
                },
                enableReplaceExclusiveWithAgentListings : function () {
                    return false;
                },
                loadTab: function (tab) {
                },
                getFollowUps: function () {
                },
                enableShowings: function () {
                    return config.enableShowings;
                },
                filterShowings: function (showings) {
                    //no custom filter
                    return showings;
                },
                getRssFeedData: function () {
                    //return empty array...
                    //or we can generate company news json..
                    return [];
                },
                getYapmoFeedData: function () {
                    return [];
                }
            },
            calendarmanagerview: {
                enableShowings: function () {
                    return config.enableShowings;
                },
                filterShowings: function (showings) {
                    //no custom filter
                    return showings;
                }
            },
            campaignmanagerview: {
                init: function () {
                    api.setViewCache("curSymbol", "$");
                }
            },
            campaigndetailview: {
                init: function () {
                    api.setViewCache("curSymbol", "$");
                }
            },
            offlinelistingmanagerview: {
                init: function (id) {
                    api.setViewCache("offlinetype", "offline");
                },
                getListingsByFlag: function (filters, callback) {
                    api.getOfflineListings(filters, callback);
                },
                hideActionColumn: function () {
                    return;
                }
            },
            leadmanagerview: {
                getDefaultFlag: function () {
                    return null; //all flags no restriction
                },
                handleChangeTags: function (oTable) {
                    var tagVal = $("#contactTags").find("input").select2("data").text;                
                    var temp = "";
                    if (tagVal != "[ALL]" && typeof tagVal !== "undefined") {
                        temp="," + tagVal + ",";
                    }               
                    oTable.column(8).search(temp).draw();
                },
                loadContactTags: function ($ele) {
                    api.getTags(function (data) {                    
                        var temp = [];
                        for (var i = 0; i < data.length; i++) {
                            temp.push({ id: i, text: data[i].Key });
                        }
                        temp.unshift({ id: -1, text: "[ALL]" });
                        $ele.select2({ data: temp, placeholder: "Select Tag" });
                    });
                },
                loadLocationTags: function ($ele) {
                    return;
                },
                init: function (options) {
                },
                showDownloadButton: function () {
                    return !config.allowAgentAccessBrokerContacts || api.getUserType() == "Broker";
                },
                filterLeadByFlag: function (leads) {
                    return leads;
                },
                setDefaultFilterByLeadType: function () {
                },
                sortDefault: function (oTable) {
                    oTable.order([4, 'desc']).draw();
                },
                preProcessLeadEle: function (ele) {
                    //do nothing
                },
                getLeadTableCustomColumns: function () {
                    return [
                        { "data": null, "width": "40px", "orderable": false },
                        { "data": "Name", "title": "Name", "orderable": true },
                        { "data": null, "title": "Contact Info", "width": "300px", "orderable": false },
                        { "data": "LeadStatusName", "width": "78px", "title": "Status", "orderable": true },
                        { "data": "LastActive", "width": "103px", "title": "Last Active", "orderable": true },
                        { "data": "AgentName", "title": "Agent Name", "orderable": true },
                        { "data": null, "width": "245px", "title": "Client Listing Portfolio", "orderable": false },
                        { "data": null, "width": "70px", "title": "Action", "orderable": false },
                        { "data": "Tag", "orderable": true },
                        { "data": "LeadType", "orderable": true },
                        { "data": "Flag", "orderable": true },
                        { "data": "LeadStatus", "orderable": true }
                    ];
                },
                hideLeadTableColumns: function (hideAgentColumn, oTable) {
                    if (hideAgentColumn) oTable.column(5).visible(false); // hide agent column for agent login
                    oTable.column(8).visible(false); //Tag
                    oTable.column(9).visible(false); //LeadType
                    oTable.column(10).visible(false); //Flag
                    oTable.column(11).visible(false); //LeadStatus
                },
                //appendCustomFilterControls: function (leadsTableHeader, oTable) { },

                loadCustomAdvancedSearch: function (leadsTableHeader, oTable) {
                    var advancedSearchHtml = UIManager.getTemplate({ path: "misc/", template: "advancedfilters", data: { "leadtype": api.getLeadType(), "leadflag": api.getLeadFlag()} });
                    $("#Reset").after(advancedSearchHtml);
                    leadsTableHeader.find(".uniform").uniform();
                    //we aff from all change.advanced on #advanced click event
                    $("#leadType").on('change.advanced', 'select', function () {
                        var typeVal = $(this).find("option:selected").val();
                        if (typeVal !== "") oTable.column(9).search(paddingWithZeros(typeVal)).draw(); //assume column 5 holds the data of lead type
                        else oTable.column(9).search("").draw();

                    });
                    $("#leadFlag").on('change.advanced', 'select', function () {
                        var typeVal = $(this).find("option:selected").val();
                        if (typeVal !== "") oTable.column(10).search(typeVal).draw();
                        else oTable.column(10).search("").draw();
                    });
                },
                resetCustomFilters: function () {
                    if ($("#leadType").find("select").val() !== "") {
                        $("#leadType").find("select").val("");
                        $.uniform.update();
                    }
                    if ($("#leadFlag").find("select").val() !== "") {
                        $("#leadFlag").find("select").val("");
                        $.uniform.update();
                    }
                },
                getLeadDetailLinkTarget: function () {
                    return "_self";
                }
            },
            leaddetailview: {
                getDefaultFlag: function () {
                    return null; //all flags no restriction
                },
                init: function () {
                    api.setViewCache("curSymbol", "$");
                },                
                getLeadListingAlertSettings:function(adminMode){
                    return config.enableLeadListingAlert && !adminMode
                },            
                addCustomLeadData: function (leadData) {
                },
                getDripWorkflowTitle: function () {
                    return null;
                },
                showReferralInfo: function () {
                    return false;
                }
            },
            bhhscontactdetailview: {
                init: function () {
                    api.setViewCache("curSymbol", "$");
                },

                addCustomLeadData: function (leadData) {
                }
            },
            templatemanagerview: {
                init: function () {
                },
                setDefaultTemplateGroup: function () {
                },
                showAddTemplateButton: function (isAdminMode) {
                    return true;
                }
            },
            thememanagerview: {
                setDefaultThemeGroup: function () {
                    $(".js-filter-group  a[data-statusdisplay='All']").parent().trigger("click.filterGroup");
                }
            },
            reportmanagerview: {
                initDates: function () {
                }
            },
            contactmanagerview: {
                init: function () {
                },
                BHHSContact: function () {
                    return false;
                },
                showDownloadButton: function () {
                    return api.getUserType() == "Agent";
                }
            },
            listingmanagerview: {
                init: function () {
                    api.setViewCache("curSymbol", "$");
                },
                ShowPropertyWebsiteForMasterLoginOnly: function () {
                    return;
                },
                loadDefaultFilter: function () {
                    return;
                },
                disableGenerateTemplateButton: function (type) {
                    return false;
                },
                hideActionColumn: function () {
                    return;
                }
            },
            listingdetailview: {
                removeAllActionButtons: function () {
                    return false;
                },
                init: function () {
                    api.setViewCache("curSymbol", "$");
                    api.setViewCache("enableListingSupport", false);

                },
                allowEditOpenHouseShowing: function () {
                    return false;
                },
                allowListingAgentCreatePropertyWebsite:function(){
                    return (api.getUserType() == "Broker");
                },
            
                requestPrintApprovalButton: function () {
                    return "";
                },
                isBrokerListing : function (brokerlisting, agentlisting) {
                    return brokerlisting;
                },
                enablePropertyMarketing:function(isAdminOrListingAgent){
                    return isAdminOrListingAgent;
                },
                showCreatePropertyWebsitePrompt: function (ele) { return;},
                customizePropertyWebsiteModal: function (modal) { return;},
                enablePropertySettings: function () {
                    return false;
                },
                showSiteSettingsModal: function (siteData) { return;},
                getColorArr: function () {
                    return [{ Key: "Direct Mail", Value: "#E8EEF1" }, { Key: "Website", Value: "#6BAED6" }, { Key: "Advertisement", Value: "#5198CB" }, { Key: "Property Flyer / Brochure", Value: "#A1D99B" }, { Key: "Open House", Value: "#4da944" }, { Key: "Miscellaneous", Value: "#d8efd6"}];
                },
                addWebsiteUrlUnbrandedLink: function (url) {
                    return null;
                },
                parseRawData: function () {
                    return null;
                },

                getListingSeller: function () {
                    return null;
                },
                getListingRawDateAvailable: function () {
                    return null;
                },
                displayListingDetailCREST: function () {
                    return null;
                },
                getPropertyWebsiteSettings: function (isAdmin, isListingAgent) {
                    return (isAdmin || isListingAgent) && config.enablePropertyWebsite;
                },
                getPropertyDomainSettings: function () {
                    return true;
                },
                showUserNameAndPassword: function () {
                    return true;
                },
                enableListingReport: function () {
                    
                    return false;
                },
                getListingReportUrl: function (id) { return "";}
            },
            pocketlistingmanagerview: {
                enableMarketingButton: function () {
                    $(".btn-listing-marketing").show();
                }
            },
            pocketlistingdetailview: {
                init: function () {
                    api.setViewCache("enableMapLookup", true);
                },
                getContactInfo: function (contactInfo) {
                    return {};
                }
            },
            projectdetailview: {
                allowEditDeleteProject: function (createdBy) {
                    return createdBy == api.getIdAppUser() || (api.getUserType() == "Broker" && api.getPermissionGroup() == 1000);
                }
            },
            projectmanagerview: {
                allowEditDeleteProject: function (createdBy) {
                    return createdBy == api.getIdAppUser() || (api.getUserType() == "Broker" && api.getPermissionGroup() == 1000);
                }
            },
           
            templatedetailview:{
                getCKEditorCustomConfig: function () {
                    return '../ckeditor/config_full.js';
                }
            }

        };

    AddonManager.getAddon = function (view, options, callback) {
        console.log(view);
        var addon = defaultAddon[view];
            if (options.isMobile) {
                callback(addon);
            } else {
                var viewName = view.substr(0, view.indexOf("view"));
                var idWebsite = options.UserDetail.IdWebsite;
                var id = shared[idWebsite] || idWebsite;
                if (id) {
                    require(["custom/addons/" + id], function (custom) {                       
                        $.extend(addon, custom[view]);
                        callback(addon);
                        
                    }, function (err) {
                        console.log(err);                    
                        callback(addon);
                    });
                }
            }        
        
        
        
    };

    return AddonManager;
});