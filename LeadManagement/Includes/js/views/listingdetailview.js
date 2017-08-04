define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/calendar-manager", "modals/workflow-manager", "modals/showing-manager", "modals/generate-brochure", "modals/property-marketing", "modals/order-prints", "modals/upload-protected-manager", "modals/deal-manager", "modals/listing-notes", "modals/listing-support", "backbone", "sapling", "zabuto-calendar"],
function (Mustache, UIManager, AddonManager, api, mobile, config, calendarManager, workflowManager, showingManager, generateBrochure, propertyMarketing, orderPrints, protectedUpload, dealManager, notesManager, listingSupport) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {

            api.setViewCache("options", options);
            api.setViewCache("adminMode", options.AdminMode);
            var me = this;
           
            this.once("googleInitComplete", this.renderListingDetail);

            require(["goog!visualization,1.1,{packages:[bar]"], function () {
                api.setViewCache("google", google);
                me.trigger("googleInitComplete", options);
            });

            /*sellers Report donut chart for print Window*/
            require(["goog!visualization,1.1,{packages:[corechart]"], function () {
                api.setViewCache("googlePieChart", google);
                me.trigger("googleInitComplete", options);                
            }); 

            AddonManager.getAddon(options.view, options, function (addon) {
                api.getProjectStatus(function (status) {
                    api.setViewCache("addon", addon);
                    api.setViewCache("idListing", options["id"]);
                    api.setViewCache("idListingWithType", options["id"]);
                    api.setViewCache("view", options["view"]);
                    api.setViewCache("addressDisplay", null);
                    api.setViewCache("channel", null);
                    api.setViewCache("sumDoc", 0);
                    api.setViewCache("agentContactInfo", null);
                    api.setViewCache("agentContactInfoCustom", null);
                    var modal = UIManager.loadModal('modal-listing-support', { 'title': 'Listing Support - Step 1: Select From Support Menu' });
                    api.setViewCache("modal-listing-support", modal);
                    me.render(options);
                    api.setViewCache("colorArr", addon.getColorArr());                
                    api.setViewCache("projectStatus", status);
                  
                });
            });
        },
        //RENDER
        render: function (options) {
            api.getViewCache("addon").init();

            var listingType = ListingTypeEnum.ACTIVE;
            api.setViewCache("idListing", options["id"]);

            if (options["id"].indexOf("expired") > -1) {
                listingType = ListingTypeEnum.EXPIRED;
                api.setViewCache("idListing", options["id"].split("-expired")[0]);
            } else if (options["id"].indexOf("pocket") > -1) {
                listingType = ListingTypeEnum.POCKET;
                api.setViewCache("idListing", options["id"].split("-pocket")[0]);
            } else if (options["id"].indexOf("offline") > -1) {
                listingType = ListingTypeEnum.OFFLINE;
                api.setViewCache("offlinetype", "offline");
                api.setViewCache("idListing", options["id"].split("-offline")[0]);
            }
            api.setViewCache("listingType", listingType);

            var getListingImpressions = $.proxy(this.getListingImpressions, this);
            var getListingImpressionsChart = $.proxy(this.getListingImpressionsChart, this);

            api.getAgentContactInfo({}, function (response) {
                if (response.Status) {
                    //console.log(response.Data.agentContactInfo);
                    api.setViewCache("agentContactInfo", response.Data.agentContactInfo);
                }
            });
            var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];

            //console.log(options.enableListingEnhancement && api.getViewCache("listingType") == ListingTypeEnum.ACTIVE);
            //(options.enableListingEnhancement && api.getViewCache("listingType") == ListingTypeEnum.ACTIVE)
            this.$el.html(UIManager.getTemplate({
                template: "listingdetail",
                data: $.extend({}, {
                    enableListingEnhancement: options.enableListingEnhancement,
                    enableListingNotes: options.enableListingNotes,
                    enableListingSupport: api.getViewCache("enableListingSupport"),
                    enableShowings: options.enableShowings && (api.getViewCache("listingType") == ListingTypeEnum.ACTIVE || api.getViewCache("listingType") == ListingTypeEnum.EXPIRED),
                    enableListingReport: (api.getViewCache("addon").enableListingReport() && api.getViewCache("listingType") == ListingTypeEnum.ACTIVE),
                    listingReportUrl : api.getViewCache("addon").getListingReportUrl(api.getViewCache("idListing")),
                    listingType: api.getViewCache("listingType"), wrappedTypeDisplay: function () {
                        return function (text, render) {
                            var type = render(text);
                            if (type == 1) {
                                return "Listings";
                            } else if (type == 2) {
                                return "Expired Listings";
                            } else if (type == 3) {
                                return "Pocket Listings";
                            } else if (type == 4) {
                                return "Offline Listings";
                            }
                        };
                    },
                    wrappedDataRef: function () {
                        return function (text, render) {
                            var type = render(text);
                            if (type == 1) {
                                return "listingmanager";
                            } else if (type == 2) {
                                return "expiredlistingmanager";
                            } else if (type == 3) {
                                return "pocketlistingmanager";
                            } else if (type == 4) {
                                return "offlinelistingmanager";
                            }
                        };
                    }

                },
                options)
            }));

            $("#btn_propertyWebsite").parent().hide();
            $("#btn_propertyDomain").parent().hide();
            $("#btn_editListing").parent().hide();
            $("#btn_workflow").parent().hide();
            $("#btn_addEvent").parent().hide();            
            $("#btn_listingSupport").parent().hide();
            $("#btn_generateBrochure").parent().hide();
            $("#btn_addShowing").parent().hide();
            $("#btn_printShowing").parent().hide();
            $("#btn_listingReport").parent().hide();

            UIManager.formatView(this);

            $("body").on("change", "#Start", function () {
                var value = $(this).val();
                var index = timeArr.indexOf(value);

                $("#End option").removeAttr("disabled").removeAttr("selected");
                for (var i = 0; i < index + 1; i++) {
                    $("#End option").eq(i).attr("disabled", "disabled");
                }
                if (index == ($("#End option").length - 1)) $("#End option").eq(0).removeAttr('disabled').attr('selected', 'selected');
                else $("#End option").eq(index + 1).attr('selected', 'selected');

                $.uniform.update(".uniform");
            });


            $("body").on("mouseover", ".doc", function () {
                $(this).find(".download").show();
            }).on("mouseout", ".doc", function () {
                $(this).find(".download").hide();
            }).on("click", ".doc", function () {
                var idlistingfile = $(this).data("id");
                var isPasswordProtected = $(this).data("protected");
                api.getViewCache("file").getFile(idlistingfile, isPasswordProtected);
            });

            $("body").on("click", ".btn-addDoc", function () {
                api.getViewCache("file").showFileUpload();
            });
            $("body").on("click", ".deletemode", function () {

                if ($(this).find("i").hasClass("icon-trash")) {
                    $(this).find("i").removeClass("icon-trash").addClass("icon-remove");
                    $.each($(".delete"), function (ind, ele) {
                        $(ele).show();
                    });

                } else {
                    $(this).find("i").removeClass("icon-remove").addClass("icon-trash");
                    $.each($("body").find(".delete"), function (ind, ele) {
                        $(ele).hide();
                    });
                }
            });
            $("body").on("click", ".delete", function () {
                var idlistingfile = $(this).data("id");
                api.getViewCache("file").deleteFile(idlistingfile, $(this).parent());

            });

            $("body").on("refresh.protectedUpload", function () {
                api.getViewCache("file").getFiles();
            });
            $("body").on("click", ".chart-mode-option", function (e) {
                var mode = $(this).data("value");
                getListingImpressions(mode);
            });

            $("body").on("change", "#chartType", function () {
                getListingImpressionsChart(document.getElementById('ImpressionsChart'));
            });

            $("body").on("listingsupport.requestListingSupportResult", function (e, data) {
                if (data.Status) {
                    Growl.success({ title: "Success Requesting Listing Support", text: "Listing Support Request has been sent!" });
                    api.getViewCache("modal-listing-support").find('button.close').trigger('click');
                } else {
                    Growl.error({ title: "Listing Support Request Error", text: "Listing Support Request Error - Please contact ..." });
                };
            });
            $("body").on("listingsupport.navigate", function (e, data) {
                api.getViewCache("modal-listing-support").find('.js-modal-title').html(data.StepTitle);
            });
            //we should check if user has permissions to purchase the package
            
           
            return this;
        },
        showRequestPackage: function () {

            api.getListingMarketingRequest({ "IdListing": api.getViewCache("idListing") }, function (response) {
                var marketingRequest = {};
                var marketingRequestData = {};
                var packageExists = false;
                if (response.Status) {
                    packageExists = true;
                    marketingRequest = response.Data.marketingRequest;
                    try {
                        marketingRequestData = JSON.parse(marketingRequest.MarketingRequestData);
                    }
                    catch (ex) {
                        console.log(ex);
                    }
                }
                //later we can show request or update existing package ?...

            
            
            api.getProjectUsers(function (data) {
                console.log(data);                
                var admingroup = data.filter(function (ele) {
                    return ele.RecordType > 2;
                }).sort(function (a, b) {
                    return (a.FirstName <= b.FirstName) ? -1 : 1;
                });

                var modal = UIManager.loadModal('modal-package', { assignee: { admins: admingroup }, packageExists: packageExists }, marketingRequest, function (formData, modalComplete) {
                    console.log(modal.find(".package.active").data("addons"));
                    console.log(formData);
                    var addons = modal.find(".icheck");
                    var temp = [];
                    for (var i = 0; i < addons.length; i++) {
                        if ($(addons[i]).prop('checked'))
                            temp.push(addons[i].id);
                    }
                    var requestdata = { "addons": temp, "package": api.getViewCache("package") };
                   
                    var params = $.extend({}, formData, { MarketingRequestData: JSON.stringify(requestdata), IdListing: api.getViewCache("idListing") });

                    console.log(params);
                    api.requestMarketingPackage(params, function (response) {

                        //should we reload the page without the action?
                        modalComplete(response);
                    });

                }, true);

                var selectPackageHandler = function (e) {
                    
                    modal.find(".package").removeClass("active");
                    modal.find(".addons").removeClass("active");
                    modal.find(".icheck").iCheck('uncheck');
                    modal.find(".icheck").iCheck('update');
                    $(this).addClass("active");
                    var addons = ".js-" + $(this).data("addons");
                    modal.find(addons).addClass("active");
                    api.setViewCache("package", $(this).data("addons"));
                };

                modal.on('ifChecked', '.icheck', function (e) {
                    
                });
                modal.on('ifUnchecked', '.icheck', function (e) {
                    
                });

                if (packageExists) {
                    modal.one("click", ".package", selectPackageHandler);
                } else {
                    modal.on("click", ".package", selectPackageHandler);
                }
                

                var packageSelector = ".package:first";
                if (marketingRequestData["package"]) {
                    packageSelector = ".package[data-addons=" + marketingRequestData["package"] + "]"
                }
                modal.find(packageSelector).trigger("click");

                if (marketingRequestData["addons"]) {
                    for (var i = 0; i < marketingRequestData["addons"].length; i++) {
                        modal.find('.icheck[id=' + marketingRequestData["addons"][i] + ']').prop('checked', true);
                    }
                    modal.find('.icheck').iCheck('update');
                }               

                modal.modal("show");

            });
          });
            
        },
        renderListingDetail: function () {
            var options = api.getViewCache("options");
            var showRequestPackage = $.proxy(this.showRequestPackage, this);
            var getListingCalendarEvents = $.proxy(this.getListingCalendarEvents, this);
            var getListingImpressions = $.proxy(this.getListingImpressions, this);
            var showListingExpenses = $.proxy(this.showListingExpenses, this);
            var showListingDocuments = $.proxy(this.showListingDocuments, this);
            var showListingProjects = $.proxy(this.showListingProjects, this);

            api.getListing({ "idlisting": api.getViewCache("idListing"), type: api.getViewCache("listingType") }, function (response) {
                    if (response.Status) {
                        var listingResult = response.Data.listing;
                     
                        api.setViewCache("ServiceUrl", response.Data.ServiceUrl);
                        var id = api.getViewCache("idListing").indexOf("-expired") > 0 ? api.getViewCache("idListing").split("-expired")[0] : api.getViewCache("idListing");
                        api.getListingRawDataById({ "idlisting": id }, function (rawDataResponse) {
                            api.setViewCache("rawData", rawDataResponse.Data);

                            //START ENABLE/DISABLE LISTING TOOLS
                            var showingPermissions = PermissionsEnum.NONE;
                            var listingAgent = false;
                            /*var brokerListing = listingResult.IsBrokerListing ||
                                                api.getViewCache("listingType") == ListingTypeEnum.OFFLINE ||
                                                api.getViewCache("listingType") == ListingTypeEnum.POCKET ;*/
                           
                            
                            var enableShowings = options.enableShowings && (api.getViewCache("listingType") == ListingTypeEnum.ACTIVE || api.getViewCache("listingType") == ListingTypeEnum.EXPIRED);
                            var adminOrListingAgent = (api.getUserType() == "Broker");
                            
                            if (listingResult.IdAgents && listingResult.IdAgents != '') {
                                //this logic is added to handle the ggsir merged sites
                                var tempIdAgents = [];
                                var removeIdWebsiteFromIdAgent = function (idagent) {
                                    return idagent.split("-a-")[1];
                                }
                                $.each(listingResult.IdAgents.split('^'), function (ind, ele) {
                                    tempIdAgents.push(removeIdWebsiteFromIdAgent(ele));
                                });
                                console.log(tempIdAgents.join("^"));
                                listingAgent = tempIdAgents.join("^").indexOf(api.getIdUser()) > -1;
                                adminOrListingAgent = (api.getUserType() == "Broker" || listingAgent );
                            }
                            adminOrListingAgent = adminOrListingAgent || options.allowAgentAccessBrokerListings;
                            //saving the value for modal-property-website - custom logic for GGSIR idwebsite = 398 (file 288.js)


                            api.setViewCache("adminOrListingAgent", adminOrListingAgent);

                            //GOLDENGATE-9 - remove all action buttons for non-adminOrListingAgent
                            if (api.getViewCache("addon").removeAllActionButtons(adminOrListingAgent)) {
                                $(".action-nav-button").remove(); //important to remove not hide...
                            }

                            //WARREN LEWIS QUICK FIX - IF MLS LISTING HAS IDAGENT defined consider it is broker listing
                            var brokerListing = api.getViewCache("addon").isBrokerListing(listingResult.IsBrokerListing ||
                                                                                          api.getViewCache("listingType") == ListingTypeEnum.OFFLINE ||
                                                                                          api.getViewCache("listingType") == ListingTypeEnum.POCKET, listingAgent);

                            if (brokerListing && api.getViewCache("addon").getPropertyWebsiteSettings((api.getUserType() == "Broker"), listingAgent))
                                $("#btn_propertyWebsite").parent().show();                      

                            if (brokerListing && api.getViewCache("addon").getPropertyDomainSettings((api.getUserType() == "Broker"), listingAgent))
                                $("#btn_propertyDomain").parent().show();

                            if (brokerListing && api.getViewCache("addon").enablePropertyMarketing(adminOrListingAgent)) {
                                $("#btn_generateBrochure").parent().show();                               
                            }

                            if (brokerListing && adminOrListingAgent) {                            
                                $("#btn_editListing").parent().show();                            
                            }
                            var activeNotSoldListings = (api.getViewCache("listingType") == ListingTypeEnum.ACTIVE && listingResult.CodeMarketStatus != 4)
                            if (brokerListing && activeNotSoldListings && api.getViewCache("enableListingSupport")) {
                                $("#btn_listingSupport").parent().show();
                            }
                            if (adminOrListingAgent && listingResult.IsBrokerListing && api.getViewCache("listingType") == ListingTypeEnum.ACTIVE && api.getViewCache("addon").enableListingReport()) {
                                $("#btn_listingReport").parent().show();
                            }
                        
                            //ASK Brian if we need to add BrokerListing condition to Showings, Workflow, Listing event and Notes
                            //Also adding deals 

                            if (enableShowings) {
                                if (adminOrListingAgent) {
                                    showingPermissions = PermissionsEnum.FULL;
                                    $("#btn_addShowing").parent().show();
                                    $("#btn_printShowing").parent().show();
                                } else {
                                    showingPermissions = PermissionsEnum.READONLY;
                                    $("#btn_printShowing").parent().show();
                                }
                            }

                            if (options.enableListingWorkflow && adminOrListingAgent) {
                                $("#btn_workflow").parent().show();
                                $("#btn_addEvent").parent().show();
                            }

                            if (options.enableListingNotes && adminOrListingAgent) {
                                $("#btn_notes").parent().show();
                            }
                            //END ENABLE/DISABLE LISTING TOOLS


                            if (listingResult.AgentDirectoryNames) {
                                listingResult.AgentDirectoryNames = listingResult.AgentDirectoryNames.join(", ");
                            }

                            var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: $.extend({}, {
                                    enableShowings: enableShowings && adminOrListingAgent,
                                    enableListingWorkflow: (options.enableListingWorkflow && adminOrListingAgent),
                                    enableListingNotes: (options.enableListingNotes && adminOrListingAgent),
                                    enablePropertyWebsite: (brokerListing && api.getViewCache("addon").getPropertyWebsiteSettings((api.getUserType() == "Broker"), listingAgent)),
                                    enablePropertyMarketing: (brokerListing && api.getViewCache("addon").enablePropertyMarketing(adminOrListingAgent)),
                                    sellers: api.getViewCache("addon").getListingSeller(),
                                    dateavailable: api.getViewCache("addon").getListingRawDateAvailable,
                                    enableProjectManager: options.enableProjectManager
                                }, listingResult)
                            });

                            $("#dataListing").html(listinghtml);

                            if (config.enableListingImpression && adminOrListingAgent) {
                                getListingImpressions(2); //initial mode...monthly impression data
                            }

                            if (options.enableListingExpense && adminOrListingAgent) {
                                showListingExpenses();
                            }

                            api.getViewCache("addon").displayListingDetailCREST();

                            var file = new protectedUpload({ IdSource: api.getViewCache("idListing"),
                                IdFileType: FileTypeEnum.LISTING,
                                "displayFilesEle": $("#dataListing").find("#Docs"),
                                enableDelete: true
                            });
                            api.setViewCache("file", file);
                            api.getViewCache("file").getFiles();

                            var listingData = { Channel: listingResult.Channel,
                                IdListing: api.getViewCache("idListing"),
                                Thumbnail: listingResult.PropertyThumbnail,
                                Title: listingResult.AddressDisplay,
                                IdAgents: listingResult.IdAgents,
                                ListingAgentEmail: listingResult.AgentDirectoryEmail
                            };

                            listingResult = $.extend({}, api.getViewCache("addon").parseRawData(), listingResult);
                        
                            showingManager.render($("#dataListing"), $.extend({}, { Permissions: showingPermissions }, listingData), { allowEditOpenHouseShowing: api.getViewCache("addon").allowEditOpenHouseShowing() });

                            //same permissions as for showings
                            notesManager.render($("#dataListing"), { permissions: showingPermissions, idListing: api.getViewCache("idListing") });

                            var appendRecordLookupTitleParts = [];
                            appendRecordLookupTitleParts.push(listingResult.AddressDisplay);
                            appendRecordLookupTitleParts.push(listingResult.Price);
                            appendRecordLookupTitleParts.push(listingResult.BathsFull + " ba" + " / " + listingResult.Bedroom + " bd");

                            appendRecordLookupTitleParts = appendRecordLookupTitleParts.filter(function (ele) {
                                return ele && ele != '';
                            });
                            api.setViewCache("channel", listingResult.Channel);
                            api.setViewCache("addressDisplay", listingResult.AddressDisplay);
                            api.setViewCache("propertyThumbnail", listingResult.PropertyThumbnail);
                            api.setViewCache("IdMLS", listingResult.IdMLS);
                            api.setViewCache("listingPrice", listingResult.PriceUnformatted);
                            api.setViewCache("lookupTitle", appendRecordLookupTitleParts.join(", "));

                            api.setViewCache("listingData", listingResult);
                            api.setViewCache("agentContactInfoCustom", listingResult.ContactListingAgentInfo);

                            console.log(listingResult.ContactListingAgentInfo);
                            if (options["action"] && options["action"] == "propertymarketing" && brokerListing && api.getViewCache("addon").enablePropertyMarketing(adminOrListingAgent)) {
                                $("#btn_generateBrochure").trigger("click");
                            }
                            getListingCalendarEvents();
                            showListingDocuments();
                            if (options.enableProjectManager)
                            {
                                showListingProjects();
                            }
                            
                            if (UIManager.getAction("requestpackage") && adminOrListingAgent && listingResult.IsBrokerListing) {
                                showRequestPackage();
                            }
                            
                           
                    });
                }
            });
        },       
        //VEIW EVENTS
        events: {
            "click #btn_addShowing": "processShowing",
            "click #btn_addNote,.toolbar-link.notes": "processNote",
            "click .btn-editShowing": "editShowing",
            "click .btn-editNote": "editNote",
            "click #btn_editInstruct": "editInstruct",
            "click #btn_addDeal": "addDeal",
            "click #btn_printShowing": "printShowings",
            "click #btn_printImpressions": "printImpressions",
            "click #btn_sellersReport": "sellersReport",
            "click #btn_generateBrochure": "generateBrochure",
            "click #btn_propertyMarketing": "propertyMarketing",
            "click #btn_propertyWebsite": "getPropertyWebsite",
            "click #btn_propertyDomain": "getPropertyDomain",
            "click #btn_printSellerReport": "printSellerReport",
            "click #btn_workflow": "addDripCampaign",
            "click .edit-event": "editEvent",
            "click #btn_addEvent": "addListingCalendarEvent",
            "click #btn_editListing": "editListing",
            "click .js-delete-document": "deleteDocument",
            "click .js-order-print": "orderPrints",
            "click .js-edit-document": "generateBrochure",
            "click .js-edit-emailtemplate": "navigateToTemplateDetail",
            "click #btn_listingSupport": "showListingSupportManager",
            "click .js-approve-print": "submitForPrintApproval",
            "click .js-clone-document": "cloneDocument",
            "click .js-clone-emailtemplate": "cloneEmailTemplate",
            "click .btn-project-detail": "navigateToProjectDetail",

        },
       
        submitForPrintApproval: function (e) {
            var iddocument = $(e.currentTarget).data("id");
            var button = $(e.currentTarget);
            var modal = UIManager.loadModal('modal-confirm', { title: "Submit For Approval", what: "This document is about to be sent to your marketing team for print approval", additional: "Please, submit the document for review only once. ", buttonOK: "Submit", buttonCancel: "Cancel", buttonColor:"blue" }, {}, function (formData, modalComplete) {
                api.submitListingDocumentForReview({ iddocument: iddocument }, function (response) {
                    modalComplete(response);
                    if (response.Status) {
                        //remove the button -disable the button
                        button.hide()
                    }
                })
            }, true)
            modal.modal("show");            
        },
        showListingSupportManager: function () {
            //maybe we have full screen modal like UIManager.loadFullScreenModal or something ? 
            var modal = api.getViewCache("modal-listing-support");
            modal.modal("show");
            var listingView = new listingSupport({ listing: $.extend({}, api.getViewCache("listingData"), { AgentBudgetBalance: "$1000.00", CreditCardOnFile: "XXXX-XXXX-XXXX-1234" }) });
        },
        editListing: function () {

            //helper functions
            var setTimeStartEnd = function (ind, timestartsAndEnds) {
                try {
                    var idStart = "#OpenHouseTimeStart" + ind;
                    var idEnd = "#OpenHouseTimeEnd" + ind;
                    var timeParts = timestartsAndEnds.split("-");
                    if (timeParts.length > 0) {
                        $(idStart).val(timeParts[0].trim());

                    }
                    if (timeParts.length > 1) {
                        $(idEnd).val(timeParts[1].trim());

                    }
                    $.uniform.update();
                } catch (ex) {
                    //console.log(ex);
                }
            };

            var showListingPhotos = $.proxy(this.showListingPhotos, this);
            var generateImage = $.proxy(this.generateImage, this);
            var renderListingDetail = $.proxy(this.renderListingDetail, this);

            var listingResult = api.getViewCache("listingData");
            var photos = [];

            if (listingResult.Photos.length > 0) {
                photos = $.map(listingResult.Photos, function (ele, ind) {
                    return ele["Value"];
                });
            }
            api.setViewCache("photos", photos);
            //TODO: do we need them stored in cache?


            var editCallback = function (formData, modalComplete) {
                var jsonMultimedia = [];

                $.each(api.getViewCache("photos"), function (ind, ele) {
                    jsonMultimedia.push({ Path: ele, OrderNo: ind + 1, Type: 1 });
                });
                if (formData["VirtualTour"]) {
                    jsonMultimedia.push({ Path: formData["VirtualTour"], OrderNo: 1, Type: 16 });
                }
                if (formData["VideoTour"]) {
                    jsonMultimedia.push({ Path: formData["VideoTour"], OrderNo: 1, Type: 32 });
                }



                //TODO: how do we validate open house the data?
                var obj = {};

                if (formData["OpenHouseDate"]) {
                    formData["OpenHouse1Time"] = formData["OpenHouseTimeStart1"] + "-" + formData["OpenHouseTimeEnd1"];
                    formData["OpenHouse"] = 1;
                }
                if (formData["OpenHouseDate2"]) {
                    formData["OpenHouse2Time"] = formData["OpenHouseTimeStart2"] + "-" + formData["OpenHouseTimeEnd2"];
                    formData["OpenHouse"] = 1;
                }
                if (formData["OpenHouseDate3"]) {
                    formData["OpenHouse3Time"] = formData["OpenHouseTimeStart3"] + "-" + formData["OpenHouseTimeEnd3"];
                    formData["OpenHouse"] = 1;
                }
                if (formData["OpenHouseDate4"]) {
                    formData["OpenHouse4Time"] = formData["OpenHouseTimeStart4"] + "-" + formData["OpenHouseTimeEnd4"];
                    formData["OpenHouse"] = 1;
                }

                //class="deal-info formatMoney validate[required, custom[number]]" data-prompt-position="topLeft"

                var params = $.extend({}, formData, { "IdListing": api.getViewCache("idListing"), "multimedia": JSON.stringify(jsonMultimedia), "listingtype": api.getViewCache("listingType") });
                //console.log(params);
                //is this going to be only for multimedia or we might have the other things to update?

                api.enhanceListing(params, function (data) {
                    if (data.Status) {
                        //reload the entire page....
                        renderListingDetail();
                    }
                    modalComplete(data);
                });


            };
            var modal = UIManager.loadModal("modal-listing-enhancement", { time: TIME },
                { "CommentsLong": listingResult.CommentsLong,
                    "VideoTour": listingResult.VideoTour,
                    "VirtualTour": listingResult.VirtualTour,
                    "OpenHouseDate": listingResult.OpenHouseDate,
                    "OpenHouseDate2": listingResult.OpenHouseDate2,
                    "OpenHouseDate3": listingResult.OpenHouseDate3,
                    "OpenHouseDate4": listingResult.OpenHouseDate4
                }, editCallback);
            showListingPhotos();
            modal.modal("show");
            if (!modal.loaded) {

                $(".js-openhousetime").on("change", function () {
                    $('#frmListing').validationEngine('hideAll');
                });
                $(".form_datetime").on("change", function () {
                    $('#frmListing').validationEngine('hideAll');
                });
                if (listingResult.OpenHouse.length > 0) {

                    //TODO: this means that listing's at lease one date for open house is defined - from endeca or enhancement - 
                    //TODO:and we should set open house date controls...
                    //TODO: define helper function

                    if (listingResult.OpenHouseTime) {
                        setTimeStartEnd(1, listingResult.OpenHouseTime);
                    }
                    if (listingResult.OpenHouseTime2) {
                        setTimeStartEnd(2, listingResult.OpenHouseTime2);
                    }
                    if (listingResult.OpenHouseTime3) {
                        setTimeStartEnd(3, listingResult.OpenHouseTime3);
                    }
                    if (listingResult.OpenHouseTime4) {
                        setTimeStartEnd(4, listingResult.OpenHouseTime4);

                    }
                }
                $('.form_datetime').datetimepicker('update');

                $(".drag-drop").on("click", ".js-remove-photo", function (e) {
                                      
                    if ($(e.currentTarget).data("url")) {
                        var temp = $.grep(api.getViewCache("photos"), function (ele) {
                            return ele != $(e.currentTarget).data("url");
                        });                        
                        api.setViewCache("photos", temp);                       
                    }

                    $(e.currentTarget).parent().remove();
                });

                var imageDropZone = $(".js-dotted"), selectImage = $(".js-select-image");
                imageDropZone.on('drop dragdrop', function () {
                    imageDropZone.removeClass("is-hovered");
                    event.preventDefault();
                    var file = event.dataTransfer.files[0];
                    generateImage(event, file);
                });

                imageDropZone.on('dragleave', function () {
                    imageDropZone.removeClass("is-hovered");
                });

                imageDropZone.on('dragover', function (event) {
                    imageDropZone.addClass("is-hovered");
                    event.preventDefault();
                });

                imageDropZone.on('ondragend', function (event) {
                    event.preventDefault();
                });

                imageDropZone.on('click', function (event) {
                    event.preventDefault();
                    selectImage.trigger('click');
                });

                //browse and select image
                selectImage.on('change', function () {
                    var file = this.files[0];
                    generateImage(this, file);
                });

                $('.js-sortable').sortable({ items: ".image" });
            }
        },
        generateImage: function (val, file) {

            //first lets try to upload the file data 
            //if uploaded successfully lets then display it...
            var showListingPhotos = $.proxy(this.showListingPhotos, this);
            var xmlHttpRequest = new XMLHttpRequest();
            xmlHttpRequest.onreadystatechange = function (e) {
                console.log(e);
                //we cant access status or most of the xmlHttpRequest data...

                if (xmlHttpRequest.readyState == 4 && xmlHttpRequest.status == 200) {
                    try {
                        var message = JSON.parse(xmlHttpRequest.responseText);
                        if (message.status) {
                            Growl.success({ title: message.title, text: message.text });
                            api.getViewCache("photos").push(message.url);
                            showListingPhotos();
                        }
                        else {
                            console.log(message.error);
                            Growl.error({ title: message.title, text: message.text });
                        }


                    } catch (ex) {
                        console.log(ex);
                    }

                }
            };

            var uploadListingUrl = api.getViewCache("ServiceUrl") + "/uploadmedia";
            xmlHttpRequest.open("POST", uploadListingUrl, true);
            var dashes = '--';
            var boundary = 'crmlisting';
            var crlf = '\r\n';
            if (file.getAsBinary) { // Firefox
                var uploadeddata = dashes + boundary + crlf +
                            "Content-Disposition: form-data;" +
                            "name=\"" + settings.name + "\";" +
                            "filename=\"" + unescape(encodeURIComponent(file.name)) + "\"" + crlf +
                            "Content-Type: application/octet-stream" + crlf + crlf +
                            file.getAsBinary() + crlf + dashes + boundary + dashes;

                xmlHttpRequest.setRequestHeader("Content-Type", "multipart/form-data;boundary=" + boundary);
                xmlHttpRequest.sendAsBinary(uploadeddata);

            } else if (window.FormData) { // Chrome

                var formData = new FormData();
                formData.append("file", file);
                xmlHttpRequest.send(formData);
            }

            var reader = new FileReader();
            reader.onload = function (val) {
                var sortable = $(".js-sortable");
                sortable.append('<li class="image">' + '<a class="remove js-remove-photo" data-url=""></a>' + '<img src="' + val.target.result + '"/>' + '</li>');
                sortable.sortable({ items: ".image" });
            };
            reader.readAsDataURL(file);
            return false;
        },
        appendListingPhoto: function (url) {
            var src = "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=120&H=0&Option=P&ImageUrl=" + url;
            $(".js-sortable").append('<li class="image">' + '<a class="remove js-remove-photo" data-url="' + url + '"></a>' + '<img src="' + src + '"/>' + '</li>');
        },
        showListingPhotos: function () {
            var appendListingPhoto = $.proxy(this.appendListingPhoto, this);
            $(".js-sortable").html("");
            $.each(api.getViewCache("photos"), function (ind, url) {
                appendListingPhoto(url);
            });

            //bind to the event imageDropped to update the photo array after sorting is done
            $(".js-sortable").on("sortupdate", function () {
                var images = $(this).find('img');
                var temp = [];
                for (var i = 0; typeof (images[i]) != 'undefined'; temp.push(images[i++].getAttribute('src')));
                api.setViewCache("photos", temp);

            });
        },
        appendRecordLookup: function () {
            var formData = {
                idlisting: api.getViewCache("idListing"),
                Channel: api.getViewCache("channel"),
                Title: api.getViewCache("lookupTitle"),
                Thumbnail: api.getViewCache("propertyThumbnail")
            };
            api.appendRecordLookup(formData);

        },
        addListingCalendarEvent: function () {
            this.appendRecordLookup();

            calendarManager.addEvent(
               $.proxy(this.getListingCalendarEvents, this),
                { ListingTitle: api.getViewCache("addressDisplay"),
                    IdListing: api.getViewCache("idListing")
                }
            );
        },
        editListingExpenses: function () {
            var Max_Uploaded = 5;
            var showListingExpenses = $.proxy(this.showListingExpenses, this);
            var data = api.getViewCache("listingExpenseData");
            var listingExpense = data.listingExpense;
            
           /* $.each(listingExpense, function (ind, ele) {
                var temp = [];
                var attachments = [];
                console.log(ele);
                if (ele.Attachments && ele.Attachments != "") {
                    temp = ele.Attachments.split(",");
                    $.each(temp, function (ind, o) {
                        var name = o.split("|")[1] || o.split("|")[0];
                        var displayname = name;
                        if (name.split(".")[0].length > 14) {
                            displayname = name.split(".")[0].substring(0, 13) + "..." + name.split(".")[1];
                        }
                        attachments.push({ Url: o.split("|")[0], FileName: name, DisplayFileName: displayname });
                    });
                }
                ele.Attachments = attachments;
               
            });*/
           
            console.log(listingExpense);

            //             var placeHolderRowContent = "<tr data-id=0 style='font-style:italic'>" +
            //                                        "<td>" + getTodayDate() + "</td>" +
            //                                        "<td>Miscellaneous</td>" +
            //                                        "<td>$0.01</td>" +
            //                                        "<td>placeholder</td>" +
            //                                        "<td> </td>" +
            //                                    "</tr>";

            $.each(listingExpense, function (ind, ele) {
                ele["DisplayAmount"] = nFormatter(ele["Amount"], 0, '.', ',', '$');
            });

            var colorArr = api.getViewCache("colorArr");
            var allCategories = colorArr.map(function (ele) {
                return ele.Key;
            });

            var modal = UIManager.loadModal("modal-listing-expense", { listingExpense: listingExpense, categories: allCategories }, {}, null, true);
            modal.find(".form_datetime[name='date']").datetimepicker("setStartDate", null);
            modal.find(".form_datetime[name='date']").datetimepicker("setDate", new Date());

            var table = modal.find(".dataTable tbody");
            console.log(listingExpense.length);
            //             if (listingExpense.length == 0) {
            //                 table.append($(placeHolderRowContent));
            //             }
            modal.modal("show");
            var selectAttachment = modal.find(".js-select-attachment");
            var attachmentContainer = modal.find(".js-attachment-container");

            modal.on("click", ".btn-attachment", function (e) {
                //check the number of already apploaded files
                console.log(attachmentContainer.find("a").length);   
               
                selectAttachment.trigger('click');               
               

            }); 
            modal.on("click", ".js-remove-attachment", function (e) {
                $(this).parent().remove();
            })
            selectAttachment.on('change', function (e) {
                if (this.files.length == 0) {
                    //closed or cancel was clicked
                    return false;
                }
                var file = this.files[0];                
                api.getUtilityServiceContext({}, function (result) {
                    var uri = result.ServiceUrl + '/uploadpublic',
                    token = result.Token,
                    type = FileTypeEnum.UPLOADONLY,
                    preloader = '<i class="icon-spinner icon-spin js-loader"></i>';                    

                    attachmentContainer.append(preloader);
                    var xmlHttpRequest = new XMLHttpRequest();
                    xmlHttpRequest.onreadystatechange = function (e) {
                        //we cant access status or most of the xmlHttpRequest data...

                        if (xmlHttpRequest.readyState == 4 && xmlHttpRequest.status == 200) {
                            try {
                                var message = JSON.parse(xmlHttpRequest.responseText);
                                console.log(message);
                                if (message.status) {
                                    //build link from element message.FileName, message.Url and append it to the container...
                                    console.log(message);
                                    var displayName = message.FileName;
                                    if (displayName.split(".")[0].length > 12) {
                                        displayName = displayName.substring(0, 11) + "..." + displayName.split(".")[1];
                                    }
                                    var eleLink = '<div><a href="' + message.Url + '" title="' + message.FileName + '" target="_blank" class="js-attachment">' + displayName + '</a> &nbsp; <a class="js-remove-attachment"><i class="icon-remove icon"></i></a></div>';
                                    attachmentContainer.find(".js-loader").remove();
                                    attachmentContainer.append(eleLink);
                                    if (attachmentContainer.find("a").length == Max_Uploaded)
                                        modal.find(".btn-attachment").attr("disabled", true).removeClass("label-green").addClass("label-default");
                                    Growl.success({ title: message.title, text: message.text }); 
                                }
                                else {
                                    Growl.error({ title: message.title, text: message.text });
                                }
                            } catch (ex) {
                                console.log(ex);
                            }
                        }
                    };

                    xmlHttpRequest.open("POST", uri, true);
                    var formData = new FormData();
                    formData.append("uploadedFile", file);
                    formData.append("Token", token);
                    formData.append("IdFileType", type);
                    formData.append("Tag", api.getViewCache("tag") || "");
                    formData.append("postMessageToParent", false);
                    xmlHttpRequest.send(formData);
                });
                
            });

            modal.on("focus", "#amount", function (e) {
                modal.find("#lblAmount").validationEngine('hide');
            });
            modal.on("click", ".btn-add", function () {

                var form = modal.find("form:first");
                var attachments = [];
                console.log(attachmentContainer.find("a.js-attachment"));

                $.each(attachmentContainer.find("a.js-attachment"), function (ind, ele) {
                    console.log(ele.href);
                    console.log(ele.title);
                    attachments.push(ele.href + "|" + ele.title);
                });                
                var formdata = $.extend({}, { idlisting: api.getViewCache("idListing"), attachments: attachments.join(",") }, form.serializeObject());
                if ($("#amount").val().length > 0 && isNaN($("#amount").val())) {
                    $("#lblAmount").validationEngine('showPrompt', '* Please enter only numeric characters for the amount', 'load');
                    return;
                }
                api.addListingExpense(formdata, function (response) {
                    var callback = (response.Status) ? showListingExpenses : null;
                    UIManager.promptResult(response, "Add Listing Expense", callback);
                    if (response.Status) {
                        var recordData = response.Data.listingExpense;
                        recordData["DisplayAmount"] = nFormatter(recordData["Amount"], 0, '.', ',', '$');
                        attachmentsHtml = "-";
                        if (recordData["Attachments"] && recordData["Attachments"] != "") {
                            var temp = recordData["Attachments"].split(",");
                            attachmentsHtml = "";
                            $.each(temp, function (ind, ele) {
                                var url = ele.split("|")[0];
                                var name = ele.split("|")[1] || url;
                                attachmentsHtml += "<a href='"+url+"' target='_blank' style='display:block'>" + name + "</a>"
                            });
                        }
                        var newRowContent = "<tr data-id=" + recordData.IdListingExpense + ">" +
                                        "<td>" + recordData.Date + "</td>" +
                                        "<td>" + recordData.Category + "</td>" +
                                        "<td>" + recordData.DisplayAmount + "</td>" +
                                        "<td>" + recordData.Comments + "</td>" +
                                        "<td class='center'>" + attachmentsHtml + "</td>" +
                                        "<td><span class='btn btn-delete label label-red'>DELETE</span></i>" +
                                    "</tr>";

                        table.append($(newRowContent));
                        modal.find(".dataTable tbody > tr[data-id=0]").remove();
                        modal.find(".uniform").val("");
                        modal.find("input[name=amount]").val("");
                        modal.find("input[name=comments]").val("");
                        attachmentContainer.html("");
                        $.uniform.update(".uniform");


                    }
                });
            });
            modal.on("click", ".btn-delete", function () {
                var removeRow = $(this).closest("tr");
                var idListingExpense = removeRow.data("id");

                api.deleteListingExpense({ idListingExpense: idListingExpense }, function (response) {
                    var callback = (response.Status) ? showListingExpenses : null;
                    UIManager.promptResult(response, "Delete Listing Expense", callback);
                    if (response.Status) {
                        removeRow.remove();
                        //                         if (modal.find(".dataTable tbody>tr").length == 0) {
                        //                             table.append($(placeHolderRowContent));
                        //                         }
                    }
                });
            });
            /*
            //http://stackoverflow.com/questions/12319171/how-to-handle-the-modal-closing-event-in-twitter-bootstrap
            modal.on('hidden.bs.modal', function () {
            showListingExpenses();
            });*/
        },
        showListingExpenses: function () {
            var colorArr = api.getViewCache("colorArr");
            var allCategories = colorArr.map(function (ele) {
                return ele.Key;
            });
            var editListingExpenses = $.proxy(this.editListingExpenses, this);

            api.getListingExpense({ "idlisting": api.getViewCache("idListing") }, function (response) {
                if (response.Status) {

                    api.setViewCache("listingExpenseData", response.Data);
                    var result = response.Data.listingExpense;

                    $.each(result, function (ind, ele) {
                        var temp = [];
                        var attachments = [];
                        console.log(ele);
                        if (ele.Attachments && ele.Attachments != "") {
                            temp = ele.Attachments.split(",");
                            $.each(temp, function (ind, o) {
                                var name = o.split("|")[1] || o.split("|")[0];
                                var displayname = name;
                                if (name.split(".")[0].length > 14) {
                                    displayname = name.split(".")[0].substring(0, 13) + "..." + name.split(".")[1];
                                }
                                attachments.push({ Url: o.split("|")[0], FileName: name, DisplayFileName: displayname });
                            });
                        }
                        ele.Attachments = attachments;

                    });

                    
                    var categories = response.Data.categories;

                    if (result != null) {
                        var categoryGroups = [];                      

                        var values = result.map(function (ele) {
                            return ele.Amount;
                        });
                        var total = 0.01;
                        if (result.length > 0) {
                            total = values.reduce(function (a, b) {
                                return a + b;
                            });
                        }
                        for (var i = 0; i < allCategories.length; i++) {
                            var catData = result.filter(function (ele) {
                                return ele.Category == allCategories[i];
                            });

                            var v = [0];

                            if (catData.length > 0) {
                                v = catData.map(function (ele) {
                                    return ele.Amount;
                                });
                            } else if (catData.length == 0 && allCategories[i] == "Miscellaneous") {
                                v = [0.01];
                            }
                            var subtotal = v.reduce(function (a, b) {
                                return a + b;
                            });
                            categoryGroups.push({ subtotal: subtotal, subtotalFormatted: formatMoney(subtotal, 0, '.', ',', '$'), category: allCategories[i], color: getValueByKey(colorArr, allCategories[i]) });
                        }

                        //console.log(categoryGroups);

                        var tooltipLookup = {};
                       

                        
                        /*
                        categoryGroups = categoryGroups.filter(function (ele) {
                            return ele.subtotal != 0;
                        });
                        */


                        categoryGroups.forEach(function (ele) {
                            tooltipLookup[ele.subtotal] = ele.category + " - " + formatMoney(ele.subtotal, 0, '.', ',', '$');
                        });

                        categoryGroups.sort(
                                   function (a, b) {
                                       if (a.subtotal == b.subtotal) {
                                           return (a.category < b.category) ? -1 : 1;
                                       } else {
                                           return (b.subtotal - a.subtotal);
                                       }
                                       
                                   });
                        var temp = categoryGroups.filter(function (ele) {
                            return ele.subtotal != 0;
                        });
                        //make sure we sort category groups...

                        
                        categoryGroups.length = Math.max(6, temp.length);
                        

                        var categoryGroupsTotal = categoryGroups.map(function (ele) {                            
                            return ele.subtotal;
                        });
                        
                        
                        var colors = categoryGroups.map(function (ele) {
                            for (var i = 0; i < colorArr.length; i++) {
                                if ($.trim(ele.category) == $.trim(colorArr[i].Key)) return colorArr[i].Value;
                            }
                        });


                        $("#statusDocs").html(Mustache.render($("#tpl_expenses").html(), { total: total, categories: categoryGroups }));

                    } else {

                    }
                    
                    
                    $("#countDown").sparkline(categoryGroupsTotal, {
                        type: 'pie',
                        offset: -90,
                        width: 150,
                        height: 150,
                        sliceColors: colors,
                        tooltipFormat: '<span style="color: {{color}}">&#9679;</span>{{value:names}} ({{percent.0}}%)',
                        tooltipValueLookups: { names: tooltipLookup }
                    });

                    $("#countDown").append('<a class="js-edit-chart edit-chart" style="font-weight:bold;">' + formatMoney(total, 0, '.', ',', '$') + '</a>');

                    //add Edit button - admin login only
                    $(".toolbar-link.expenses").on("click", editListingExpenses);

                };
            });
        },
        navigateToProjectDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            UIManager.navigateTo("ProjectDetail", { id: id });
        },
        showListingProjects: function () {
           
            var listingData = UIManager.getTemplate({ path: "misc/", template: "listingprojects", data: '' });
            $("#Projects").html(listingData);

            $("#Projects").find(".js-listing-projects table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No listing projects found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "t<\"table-footer\"ip>",
                "bPaginate": false,
                "pageLength": 5,
                "ajax": function (data, callback) {
                    api.getProjects({ IdListing: api.getViewCache("idListing") }, function (result) {
                        console.log(result);
                        if (result.Status) {
                            callback({ "data": result.Data.projects });                            
                        }
                    });
                },
                "columns": [
                { "data": "IdTaskRef","width": "160px" },
                { "data": "Title", "width": "160px" },
                { "data": "Status", "width": "160px"},
                { "data": "DateCreated", "width": "200px" },
                { "data": "CreatedByName" },
                { "data": "AssigneeName" },
                { "data": "DueDate" },
                { "data": null, "width": "100px" }
                ],
                "columnDefs": [
                { "orderable": false, "targets": [7] },
                { "className": "center", "targets": [7] }
                ],
                "order": [[3, "desc"]],
                "rowCallback": function (nRow, aData) {
                    $('td:eq(2)', nRow).html(getValueByKey(api.getViewCache("projectStatus"), aData.Status));
                    var actionhtml = "<button style= 'padding:4px 7px; margin-right:2px' class='tip btn btn-blue btn-project-detail' title='Details' data-id='" + aData.IdTask + "'><i class='icon-book'></i></button>";
                    $('td:eq(7)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $(".js-project-count").html(display.length);
                }
            });
        },
        showListingDocuments: function () {
            var listingData = UIManager.getTemplate({ path: "misc/", template: "listingdocuments", data: '' });
            $("#Documents").html(listingData);

            $("#Documents").find(".js-listing-documents table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No listing documents found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "t<\"table-footer\"ip>",
                "bPaginate": false,
                "pageLength": 5,
                "ajax": function (data, callback) {
                    api.getListingDocuments({ idlisting: api.getViewCache("idListing") }, function (response) {
                        if (response.Status) {
                            
                            var result = response.Data.listingDocuments;
                            api.setViewCache("listingDocuments", result);
                            callback({ "data": result });
                            console.log(result);
                        }
                    })
                },
                "columns": [
                    { "data": "DocumentName" },
                    { "data": "IdDocumentType" },
                    { "data": "DateCreated"},
                    { "data": null, "width":"160px" }
                ],
                "columnDefs": [
                    { "className": "actions-wrap", "orderable": false, "targets": [3] }
                ],
                "rowCallback": function (nRow, aData) {
                    $('td:eq(0)', nRow).html(aData.DocumentName);
                    var html = "";
                    var type = '';
                    if (aData.IdDocumentType == 10) {
                        //document - 
                        
                        var enableListingDocumentPrintOrder = config.enableListingDocumentPrintOrder && api.getUserType() == "Broker";
                        console.log(enableListingDocumentPrintOrder);
                        html = '<button class="tip btn btn-green js-edit-document" title="Edit" data-id="' + aData.IdDocument + '"><i class="icon-edit"/></button>' +
                               '<button class="tip btn btn-gold js-clone-document" title="Clone" data-id="' + aData.IdDocument + '"><i class="icon-clone"/></button>' +
                               (enableListingDocumentPrintOrder ?
                               '<button class="tip btn btn-blue js-order-print" title="Order prints" data-id="' + aData.IdDocument + '"><i class="icon-print"></i></button>' :
                               api.getViewCache("addon").requestPrintApprovalButton(aData.IdAppUser, aData.IdDocument)) +
                               '<button class="tip btn btn-red js-delete-document" title="Delete" data-id="' + aData.IdDocument + '"><i class="icon-trash"></i></button>';
                                         
                        type = 'Print';
                    } else if (aData.IdDocumentType == 20) {
                        //email template
                        html = '<button class="tip btn btn-green js-edit-emailtemplate" title="Edit" data-id="' + aData.IdDocument + '"><i class="icon-edit"/></button>' +
                                '<button class="tip btn btn-gold js-clone-emailtemplate" title="Clone" data-id="' + aData.IdDocument + '"><i class="icon-clone"/></button>';
                        type = 'Email';
                    }
                   
                    $('td:eq(1)', nRow).html(type);
                    $('td:eq(3)', nRow).html(html);
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $(".js-document-count").html(display.length);
                }
            });
        },
        deleteDocument: function (e) {
            api.deleteListingDocument({ iddocument: $(e.currentTarget).data('id') }, function (data) {
                if (data.Status) {
                    Growl.success({ title: "Success", text: data.Message });
                } else {
                    Growl.error({ title: "Error", text: data.Message });
                };
                //update listing documents table
                var oTable = $(".js-listing-documents table").DataTable();
                oTable.ajax.reload();
            });
            
        },
        cloneEmailTemplate: function (e) {
           var id = $(e.currentTarget).data("id");            
           api.getTemplate({ IdEmailTemplate: id }, function (response) {
               if (response.Status) {
                   var data = response.Data.template;                    
                   delete data.IdEmailTemplate;
                   delete data.DateModified;
                   
                   //when cloning the template by agent the template becomes private...
                   if (api.getUserType() == "Agent") {
                       data.IsShared = 'N';
                   }                 

                   var modal = UIManager.loadModal("modal-clone", { title: "Clone Template", label: "Template Name", name:"Name" }, { Name: data.Name + " - CLONE"},
                       function (formData, modalComplete) {
                           var params = $.extend({}, data, formData, { idlisting: api.getViewCache("idListing") });                           
                           api.addTemplate(params, function (result) {
                               modalComplete(result);
                               if (result.Status) {
                                   var oTable = $(".js-listing-documents table").DataTable();
                                   oTable.ajax.reload();
                               }
                           });
                       }, true);

                   modal.modal("show");
                    
                }
            });           
        },
        cloneDocument: function (e) {
            var id = $(e.currentTarget).data("id");
            var data = this.getDocumentData(e); 
            delete data.IdDocument;
            delete data.DateModified;           
            var modal = UIManager.loadModal("modal-clone", { title: "Clone Document", label: "Document Name", name: "DocumentName" }, { DocumentName: data.DocumentName + " - CLONE" },
                function (formData, modalComplete) {
                    var params = $.extend({}, data, formData, { idlisting: api.getViewCache("idListing") });
                    api.addListingDocument(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            var oTable = $(".js-listing-documents table").DataTable();
                            oTable.ajax.reload();
                        }
                    });
                }, true);

            modal.modal("show");
        },
        editEvent: function (e) {

            var idCalendarEvent = $(e.currentTarget).closest("tr").data("id");
            var event = api.getViewCache("dripCalendarEvents").filter(function (ele) {
                return ele.IdCalendarEvent == idCalendarEvent;
            });
            if (event.length > 0) {
                var title = event[0].Title;
                var status = event[0].IdEventStatus;
                var description = event[0].Description;
                var idlead = event[0].IdLead;
                var leadname = event[0].LeadName || "";
                var isprivate = event[0].IsPrivate;
                var allowUpdate = event[0].AllowUpdate;
                var isallday = event[0].IsAllDay;
                var date = event[0].StartDate.split(" ")[0];
                var starttime = calendarManager.formatTime(event[0].StartDate);
                var endtime = calendarManager.formatTime(event[0].EndDate);
                var ListingTitle = event[0].ListingTitle;
                var IdListing = event[0].IdListing;
                var getListingCalendarEvents = $.proxy(this.getListingCalendarEvents, this);

                var modalOptions = {
                    "title": "Edit/Delete Event",
                    "eventTitle": title,
                    "description": description,
                    "date": date,
                    "idLead": idlead,
                    "leadname": leadname,
                    "isPrivate": isprivate,
                    "startTime": starttime,
                    "endTime": endtime,
                    "status": status,
                    "isallday": isallday,
                    "allowUpdate": allowUpdate == "N" ? false : true,
                    "idevent": idCalendarEvent,
                    "ListingTitle": ListingTitle || api.getViewCache("addressDisplay") //for the previously saved events we may not have the listing lookup entry for listing address....
                };
                var modal = calendarManager.editEvent(event, modalOptions, getListingCalendarEvents);
            }
        },
        getListingCalendarEvents: function () {
            $("#ListingCalendar").empty();
            $("#ListingCalendarEvents").empty();
            $("#ListingCalendarEvents").find(".tip").tooltip("destroy");
            api.getListingCalendarEvents({ idlisting: api.getViewCache("idListing") }, function (response) {
                var dripCalendarEvents = response.Data.DripCalendarEvents || [];
                api.setViewCache("dripCalendarEvents", dripCalendarEvents);
                var eventDataMapped = $.map(dripCalendarEvents, function (ele, ind) {
                    return { "badge": true,
                        "title": ele.Title,
                        "date": getShortDateString(new Date(ele.StartDate), "yyyy-mm-dd"),
                        "eventData": ele
                    };
                });
                var year = api.getViewCache("lastDateClickedYear") || (new Date()).getFullYear();
                var month = api.getViewCache("lastDateClickedMonth") || (new Date()).getMonth() + 1;

                $("#ListingCalendar").zabuto_calendar({
                    show_previous: true,
                    show_next: true,
                    cell_border: true,
                    today: true,
                    show_days: true,
                    weekstartson: 0,
                    year: year,
                    month: month,
                    nav_icon: {
                        prev: '<i class="icon-chevron-left"></i>',
                        next: '<i class="icon-chevron-right"></i>'
                    },
                    data: eventDataMapped,
                    action_nav: function () {
                        var nav = $("#" + this.id).data("navigation");
                        var to = $("#" + this.id).data("to");
                        api.setViewCache("lastDateClickedYear", to.year);
                        api.setViewCache("lastDateClickedMonth", to.month);
                    },
                    action: function () {
                        var date = $("#" + this.id).data("date");
                        api.setViewCache("lastDateClickedDay", date);
                        //var title = $("#" + this.id).data("title");
                        var hasevent = $("#" + this.id).data("hasEvent");
                        var allevents = null;
                        if (hasevent) {
                            allevents = eventDataMapped.filter(function (e) {
                                return e.date == date;
                            });
                        } else {
                            $("#ListingCalendarEvents").html('');
                        }
                        var html = UIManager.getTemplate({ path: "misc/", template: "listingevents", data: $.extend({}, { date: date, events: allevents,
                            "wrappedTitle": function () {
                                return function (text, render) {
                                    if (render(text).length > 50) {
                                        return render(text).substring(0, 50) + "...";
                                    } else return render(text);
                                };
                            },
                            "wrappedDate": function () {
                                return function (text, render) {
                                    //add the lond date and time...
                                    var fullDate = new Date();
                                    var parts = render(text).split("-");

                                    if (parts.length == 3) {
                                        fullDate.setFullYear(parseInt(parts[0]));
                                        fullDate.setMonth(parseInt(parts[1]) - 1);
                                        fullDate.setDate(parseInt(parts[2]));
                                    }

                                    var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
                                    return monthNames[fullDate.getMonth()] + ' ' + fullDate.getDate() + ', ' + fullDate.getFullYear();
                                };
                            },
                            "wrappedCompleted": function () {
                                return function (text, render) {
                                    if (render(text) != "10") {
                                        return "line-through;";
                                    } else return "none;";
                                };
                            }
                        })
                        });
                        $("#ListingCalendarEvents").html(html);
                        $("#ListingCalendarEvents").find(".tip").tooltip();
                        $("#ListingCalendarEvents").find('.icheck').iCheck({
                            checkboxClass: 'icheckbox_flat-aero'
                        });
                        return true;
                    }
                });
                var lastDateClickedDay = api.getViewCache("lastDateClickedDay") || getShortDateString(new Date(), "yyyy-mm-dd");
                var eleLastDateClickedDay = $("#ListingCalendar_" + lastDateClickedDay);
                eleLastDateClickedDay.trigger("click");

            });

        },
        addDripCampaign: function () {
            // callback - what do we do after workflow is added
            if (!this.wofkflow_manager) {
                this.appendRecordLookup();

                this.wofkflow_manager = new workflowManager({
                    idlisting: api.getViewCache("idListing"),
                    type: 60,
                    dripCampaigns: api.getViewCache("listingData").DripMarketingCampaigns
                });
            }
            var getListingCalendarEvents = $.proxy(this.getListingCalendarEvents, this);
            this.wofkflow_manager.addDripCampaign(getListingCalendarEvents, true);
        },
        getListingImpressionReportData: function (mode, template, callback) {
            api.setViewCache("chartModeOption", mode);
            var idlisting = api.getViewCache("idListing").indexOf("-expired") > 0 ? api.getViewCache("idListing").split("-expired")[0] : api.getViewCache("idListing");

            api.getlistingImpressionsReportData({ IdListing: idlisting, Mode: mode }, function (response) {
                console.log(response);
                if (response.Status) {
                    var listingImpressionsData = response.Data.listingImpressionsReportData.Impressions;
                    var listingLeadData = response.Data.listingImpressionsReportData.LeadData;
                    var leadCount = listingLeadData.length;

                    $.each(listingLeadData, function (ind, ele) {
                        ele["LeadStatusName"] = getKeyByValue(api.getLeadStatus(), ele["LeadStatus"]);
                    });

                    var sites = response.Data.listingImpressionsReportData.Sites;
                    var dates = response.Data.listingImpressionsReportData.reportDates;

                    var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
                    var shortMonthNames = ["Jan", "Feb", "Mar", "Apr", "May", "June", "July", "Aug", "Sept", "Oct", "Nov", "Dec"];

                    var subtitleDateRange = "";

                    if (dates.length > 0) {
                        var reportFirstDate = new Date(dates[0]);
                        var reportLastDate = new Date(dates[dates.length - 1]);
                        var reportLastMonth = reportLastDate.getMonth();
                        var reportPreviousMonth = reportLastDate.getMonth() == 0 ? 11 : reportLastDate.getMonth() - 1;
                        var dayFirstDate = "";
                        var dayLastDate = "";

                        if (mode == 3) {
                            dayFirstDate = " " + reportFirstDate.getDate();
                            dayLastDate = " " + reportLastDate.getDate();
                        }
                        if (dates.length == 1) {
                            subtitleDateRange = monthNames[reportFirstDate.getMonth()] + dayFirstDate + ", " + reportFirstDate.getFullYear();
                        } else {
                            subtitleDateRange = monthNames[reportFirstDate.getMonth()] + dayFirstDate + ", " + reportFirstDate.getFullYear() + " - " + monthNames[reportLastDate.getMonth()] + dayLastDate + ", " + reportLastDate.getFullYear();
                        }
                    }

                    var resultChartData = [];
                    var detailChartData = [];
                    sites.unshift('Report Date');

                    var sitesLookup = {};
                    $.each(sites, function (ind, ele) {
                        sitesLookup[ele] = ind;
                    });


                    var columnNumber = sites.length;

                    resultChartData.push(sites);
                    detailChartData.push(sites);

                    $.each(listingImpressionsData, function (ind, ele) {
                        var d = new Date(ele["Date"]);
                        if (mode == 3) {
                            ele["DisplayDate"] = shortMonthNames[d.getMonth()] + " " + ordinal_suffix_of(d.getDate()) + ", " + d.getFullYear();
                        } else {
                            ele["DisplayDate"] = shortMonthNames[d.getMonth()] + ", " + d.getFullYear();
                        }

                        ele["ResultPageRateIncreased"] = (ele["ResultPageImpTotalRate"] > 0);
                        ele["DetailPageRateIncreased"] = (ele["DetailPageImpTotalRate"] > 0);
                        ele["ClickThroughsRateIncreased"] = (ele["ClickThroughsTotalRate"] > 0);

                        var tempDetail = new Array(columnNumber);
                        var tempResult = new Array(columnNumber);

                        tempResult[0] = ele["DisplayDate"];

                        $.each(ele["SitesResultPageImpressions"], function (ind, ele) {

                            tempResult[sitesLookup[ele.Key.WebsiteName]] = ele.Value;
                        });

                        resultChartData.push(tempResult);

                        tempDetail[0] = ele["DisplayDate"];
                        $.each(ele["SitesDetailPageImpressions"], function (ind, ele) {
                            tempDetail[sitesLookup[ele.Key.WebsiteName]] = ele.Value;
                        });

                        detailChartData.push(tempDetail);

                    });


                    api.setViewCache("resultChart", {
                        data: resultChartData,
                        options: {
                            chart: {
                                title: 'Total Views - Search Result',
                                subtitle: subtitleDateRange
                            },
                            legend: { position: 'none'} //top and bottom are not supported 
                        }
                    });

                    api.setViewCache("detailChart", {
                        data: detailChartData,
                        options: {
                            chart: {
                                title: 'Total Views - Details Page',
                                subtitle: subtitleDateRange
                            },
                            legend: { position: 'none'} //top and bottom are not supported 
                        }
                    });

                    var impressions;
                    var date;
                    if (mode == 3) {
                        //take last week (we have always completed week data - so simply take the last one)
                        impressions = new Array(listingImpressionsData[listingImpressionsData.length - 1]);
                        date = new Date(impressions[0]["Date"]);
                        impressions[0]["DisplayDate"] = " the Week of " + shortMonthNames[date.getMonth()] + " " + ordinal_suffix_of(date.getDate()) + ", " + date.getFullYear();
                    } else {
                        impressions = listingImpressionsData.filter(function (ele) {
                            if (reportLastMonth == (new Date()).getMonth() && dates.length > 1) {
                                //for active listings report that have more than one month of data we will take the completed (previous) month data
                                return (new Date(ele.Date)).getMonth() == reportPreviousMonth;
                            } else {
                                //for active listings report that have one month of data or for expired listings with report data in past (all completed) we will always take the last report...
                                return (new Date(ele.Date)).getMonth() == reportLastMonth;
                            }

                        });
                        if (impressions.length > 0) {
                            date = new Date(impressions[0]["Date"]);
                            impressions[0]["DisplayDate"] = monthNames[date.getMonth()] + ", " + date.getFullYear();
                        }
                        
                    }

                     /*sellers Report chart Agent data*/
                    var chartAgentDetail = api.getViewCache("agentContactInfoCustom");
                    
                    var html = UIManager.getTemplate({
                        path: "misc/",
                        template: template,
                        data: {
                            ShowLeads: listingLeadData.length > 0 ? true : false,
                            Leads: listingLeadData,
                            LeadCount: leadCount,
                            Impressions: impressions,
                            ChartAgentDetail: chartAgentDetail,
                            ChartModeOption: [{ mode: 2, icon: (mode == 2 ? "icon-check" : "icon-check-empty"), label: "Monthly View" },
                                 { mode: 3, icon: (mode == 3 ? "icon-check" : "icon-check-empty"), label: "Weekly View"}],
                            address: api.getViewCache("addressDisplay"),
                            domain: window.document.domain,
                            wrappedAddress: function () {
                                return function (text, render) {
                                    var addressArr = render(text).split(",");
                                    var content = "<ul>";
                                    addressArr.forEach(function (ele, ind) {
                                        if (ind == 0) content += ("<li>" + ele + "</li><li>");
                                        else if (ind < addressArr.length - 2) content += (ele + ",");
                                        else content += ele;
                                    });
                                    content += "</li></ul>";
                                    return content;
                                };
                            }
                        }
                    });
                    callback(html);
                }
            }, $("#Impressions"), $("<div class='overlay'/>").append("<div><i class='icon-spinner icon-spin'></i> Loading Listing Impressions...</div>"));
        },
        getListingImpressions: function (mode) {
            var getListingImpressionsChart = $.proxy(this.getListingImpressionsChart, this);

            this.getListingImpressionReportData(mode, "impressions", function (html) {
                $("#Impressions").html(html);
                $(".uniform").uniform();
                getListingImpressionsChart(document.getElementById('ImpressionsChart'));
            });


        },
        printImpressions: function () {
            var getListingImpressionsChart = $.proxy(this.getListingImpressionsChart, this);
            this.getListingImpressionReportData(api.getViewCache("chartModeOption"), "printimpressions", function (html) {
                var printWindow = window.open("", 'printImpressions', "width=750, height=750, scrollbars=yes");
                printWindow.document.write(html);
                getListingImpressionsChart(printWindow.document.getElementById('ImpressionsChart'));
            });

        },
        sellersReport: function () {
            var getSellersReportChart = $.proxy(this.getSellersReportChart, this);
            this.getListingImpressionReportData(api.getViewCache("chartModeOption"), "sellersReport", function (html) {
                var printSellersWindow = window.open("", 'sellersReport', "resizable=0, width=750, height=950, scrollbars=yes");
                printSellersWindow.document.write(html);
                printSellersWindow.addEventListener("resize", function(){
                    printSellersWindow.resizeTo(750, 950);
                });

                getSellersReportChart(printSellersWindow);
            });
        },
        getSellersReportChart: function (printWindow) {
            var type = $("#chartType").val();
            var chartData = api.getViewCache(type);

            console.log("chartData.."+JSON.stringify(chartData));
            /* Chart Containers */
            var chartContainerDonut = printWindow.document.getElementById('SellersReportChartArea');
            var chartContainerArea = printWindow.document.getElementById('SellersReportChartArea1');
            
            /* chart js initialization */
            var google = api.getViewCache("googlePieChart");

            //colors: ['#DC3912','#3366CC','#FF9900','#109618','#F2E2E2','#DD4477','#0099C6'],

            /* AreaChart */
            var chartDataArea = google.visualization.arrayToDataTable(chartData.data);
            var chartArea = new google.visualization.AreaChart(chartContainerArea);
            var chartOptionsArea = {
              isStacked: true,
              width: 750,
              chartArea: {  width: "83%" },
              hAxis: {title: '',  titleTextStyle: {color: '#333'}},
              vAxis: {minValue: 0},
              legend: { position: 'bottom', textStyle: {color: 'black'}, maxLines: 5 },
              titleTextStyle: { fontSize: 15, bold: true }
            };
            chartArea.draw(chartDataArea, chartOptionsArea);

            /* donutChart */
            var total = 0;
            for (var kj = 0; kj < chartData.data.length; kj++) {
                for (var k = 0; k < chartData.data[0].length; k++) {
                    if(!isNaN(parseInt(chartData.data[kj][k]))){  
                      total += parseInt(chartData.data[kj][k]);
                    }
                } 
            }

            var count = 1, donutChartData = [], perc = "";
            donutChartData.push([chartData.data[0][0], "value"]);

            for (var ij = 1; ij < chartData.data[1].length; ij++) {
              var subTotal = 0 ; 
              for (var j = 1; j < chartData.data.length; j++) {
                 if(!isNaN(parseInt(chartData.data[j][count]))){ 
                    subTotal += chartData.data[j][count];
                 }             
              }
              //perc = " (" + (((parseInt(subTotal) / total) * 100).toFixed(1)) + "%)";
              donutChartData.push([chartData.data[0][ij] + perc , subTotal]);
              count++;  
            }
            console.log(JSON.stringify(donutChartData));

            var chartDataDonut = google.visualization.arrayToDataTable(donutChartData);
            var chartDonut = new google.visualization.PieChart(chartContainerDonut);
            var chartOptionsDonut = {
              pieHole: 0.4,
              width: 750,
              chartArea: {  width: "95%" },
              legend: { position: 'bottom', textStyle: {color: 'black'}, maxLines: 5},
              titleTextStyle: { fontSize: 15, bold: true }
            };
            chartDonut.draw(chartDataDonut, chartOptionsDonut);

            /* Header text */
            printWindow.document.getElementById('chartTitle').innerHTML = chartData.options.chart.title;
            printWindow.document.getElementById('chartSubTitle').innerHTML = chartData.options.chart.subtitle;
            printWindow.document.getElementById('chartTitleCount').innerHTML = "Total Views: "+total.toLocaleString();

            $(".overlay").remove();

        },
        getListingImpressionsChart: function (container) {
            var type = $("#chartType").val();
            var chartData = api.getViewCache(type);
            if (chartData) {
                var google = api.getViewCache("google");
                var chartDataFormatted = google.visualization.arrayToDataTable(chartData.data);
                var chart = new google.charts.Bar(container);
                chart.draw(chartDataFormatted, google.charts.Bar.convertOptions(chartData.options));
            }
           
        },
        printSellerReport: function () {
            var modal = UIManager.loadModal("modal-seller-report", {}, {});
            modal.modal("show");
        },
        getPropertyDomain: function () {
            $.proxy(this.getPropertyWebsite, this)("property-domain");
        },
        getPropertyWebsite: function (mode) {
            var modal = {};
            var idListing = api.getViewCache("idListing");
            var dispAddress = api.getViewCache("addressDisplay");
            var tempParts = dispAddress.split(",");
            var domainSuggested = "";
            if (tempParts.length > 0) {
                domainSuggested = tempParts[0].replace(/\s+/g, "-").toLowerCase() + ".com";
                domainSuggested = domainSuggested.replace(/\.{2,}/, ".");
            }
            console.log(domainSuggested);
            var buttonLabel = ["Create", "Recreate"];
            if (mode == "property-domain")
                buttonLabel = ["Order", null];

            var showSiteStatusSection = function (siteData, message) {
                modal.find("[data-status='SITE']").hide();
                modal.find(".website-status").each(function () {
                    $(this).hide();
                });
                var processStatus = siteData.ProcessStatus;

                modal.find(".btn-create").html(buttonLabel[0]);
                modal.find(".btn-create").hide();
                console.log(processStatus);
                switch (processStatus) {
                    case -10:
                        {
                            modal.find("div[data-status='NO_SITE']").show();
                            modal.find(".btn-create").show();
                            break;
                        }
                    case -1:
                        {
                            modal.find("div[data-status='ERROR']").show();
                            break;
                        }
                    case 0:
                    case 2:
                        {
                            modal.find("div[data-status='IN_PROGRESS']").show();
                            break;
                        }
                    case 1:
                        {

                            var websiteUrl = modal.find("a[name='WebsiteUrl']").first();
                            if (siteData.DedicatedDomain) {
                                websiteUrl.attr("href", "http://" + siteData.WebsiteUrl);
                                websiteUrl.text("http://" + siteData.WebsiteUrl);

                                modal.find("#customDomain").show();

                                var internalUrl = modal.find("a[name='InternalUrl']").first();
                                internalUrl.attr("href", "http://" + siteData.DedicatedDomain);
                                internalUrl.text("http://" + siteData.DedicatedDomain);
                            } else {
                                modal.find("#customDomain").hide();

                                websiteUrl.attr("href", "http://" + siteData.WebsiteUrl);
                                websiteUrl.text("http://" + siteData.WebsiteUrl);
                            }
                            if (config.enableOpenHouse) {
                                var openhouseportal = "http://" + siteData.OpenHousePortalUrl;
                                var html = "<label>Open House Sign-In Portal:</label> <a target='_blank' style='color:#3d94c0; text-decoration:underline' href='" + openhouseportal + "'>" + openhouseportal + "</a><br/> ";
                                $("#openhouseportal").html(html);
                            }
                            api.getViewCache("addon").addWebsiteUrlUnbrandedLink(siteData.WebsiteUrl);

                            if (api.getViewCache("addon").showUserNameAndPassword()) {
                                modal.find("[name='Username']").text(siteData.Username);
                                modal.find("[name='Password']").text(siteData.Password);
                            } else {
                                modal.find("#jsLogin").hide();
                            }

                            modal.find("[data-status='SITE']").show();
                            
                            if (buttonLabel[1]) {
                                modal.find(".btn-create").show();                                
                                modal.find(".btn-create").html(buttonLabel[1]);
                            }

                            break;
                        }
                }
            };

            var modalName = "modal-property-website";
            var modalTitle = "Property Website";

            if (mode == "property-domain") {
                modalName = "modal-property-domain";
                modalTitle = "Property Domain";
            }

            var appendRecordLookup = $.proxy(this.appendRecordLookup, this);
            console.log(api.getViewCache("idListingWithType"));
            api.getPropertyWebsite({ idlisting: api.getViewCache("idListingWithType") }, function (response) {
                //if (response.Status) {
                var siteData = response.Data.propertyWebsite;

                var themes = response.Data.themes;
                var enableThemes = false;
                if (themes.length > 0) {
                    enableThemes = true;
                }
                modal = UIManager.loadModal(
                         modalName,
                         $.extend({}, {
                             isAdmin:api.getViewCache("addon").allowListingAgentCreatePropertyWebsite(api.getViewCache("adminOrListingAgent")),
                             themes: themes,
                             enableThemes: enableThemes,
                             enableOpenHouse:config.enableOpenHouse,
                             title: modalTitle,
                             IdListing: idListing,
                             DisplayAddress: dispAddress,
                             DomainName: siteData.DedicatedDomain || domainSuggested,
                             enableSettings:api.getViewCache("addon").enablePropertySettings()
                         }, siteData),
                         {},
                         function (formData, modalComplete) {
                             showSiteStatusSection({ ProcessStatus: 0 });
                             appendRecordLookup();
                             var params = $.extend({}, { listingtype: api.getViewCache("listingType"), idlisting: idListing, createDedicatedDomain: modal.find(".icheck").prop('checked'), domainName: modal.find("#domainname").val() }, siteData);
                             if (enableThemes) {
                                 params = $.extend({}, params, { IdTemplate: modal.find("#IdTemplate").val() });
                             }
                             

                             if (mode == "property-domain") {
                                 api.createPropertyDomain(params, function (data) {
                                     showSiteStatusSection(data.Data.propertyWebsite, data.Data.Message);
                                 });
                             } else {
                                
                                
                                 if (api.getViewCache("addon").enablePropertySettings() && formData.submittype == "settings") {
                                     modal.modal("hide");
                                     api.getViewCache("addon").showSiteSettingsModal(idListing);
                                 } else {
                                     api.createPropertyWebsite(params, function (data) {
                                         showSiteStatusSection(data.Data.propertyWebsite, data.Data.Message);
                                     });
                                 }
                                 
                             }

                         });
                

                

                showSiteStatusSection(siteData);                
                modal.find(".icheck").prop('checked', false);
                modal.find(".icheck").iCheck('update');
                modal.find("#checkDomainAvailability").hide();
                modal.find("#availabilityStatus").hide();
                modal.find("#createPropertyWebsitePrompt").hide();

                if (!modal.loaded) {
                    var buttonDisplayed = false;
                    modal.on("click", ".btn-check-availability", function () {
                        console.log("btn-check-availability click")
                        var domainName = modal.find("#domainname").val();

                        modal.find("#availabilityStatus").show();
                        api.checkDomainNames({ "domainname": domainName },
                                 $("#availabilityStatus"),
                                 $("<i class='icon-spinner icon-spin'></i>"),
                                 function (data) {
                                     if (data.Status) {
                                         var domainList = data.Data.domainAvailabilityStatus;
                                         if (domainList[domainName]) {
                                             modal.find(".btn-create").removeClass("disabled");
                                             api.getViewCache("addon").showCreatePropertyWebsitePrompt(modal.find("#createPropertyWebsitePrompt"));
                                             modal.find(".btn-check-availability").hide();
                                             modal.find("#availabilityStatus").append("<i class='icon-ok green'></i>");
                                         } else {
                                             modal.find("#createPropertyWebsitePrompt").hide();
                                             modal.find(".btn-check-availability").hide();
                                             modal.find(".btn-create").addClass("disabled");
                                             modal.find("#availabilityStatus").append("<i class='icon-remove red'></i>");
                                         }
                                     } else {
                                         modal.find(".btn-check-availability").hide();
                                         modal.find("#createPropertyWebsitePrompt").hide();
                                         Smodal.find(".btn-create").addClass("disabled");
                                         modal.find("#createPropertyWebsitePrompt").hide();
                                         if (data.Message == "TLDError") {
                                             modal.find("#availabilityStatus").append("<i class='icon-remove red'></i> <span style='font-size:0.8em'> *Limit top level domain to .com, .us or .info!</span>");
                                         } else {
                                             modal.find("#availabilityStatus").append("<i class='icon-remove red'></i>");
                                         }
                                     }
                                 });
                    });

                    modal.on("click", "#domainname", function (e) {
                        modal.find("#availabilityStatus").html("");
                        modal.find(".btn-check-availability").hide();
                        modal.find("#createPropertyWebsitePrompt").hide();
                        modal.find(".btn-create").addClass("disabled");
                        modal.find(".btn-check-availability").show();
                        buttonDisplayed = false;
                    });

                    modal.on('ifChecked', '.icheck', function (e) {
                        modal.find(".btn-create").addClass("disabled");
                       
                        modal.find("#checkDomainAvailability").show();
                        modal.find(".btn-check-availability").show();
                    });
                    modal.on('ifUnchecked', '.icheck', function (e) {
                        modal.find(".btn-create").removeClass("disabled");                        
                        modal.find("#checkDomainAvailability").hide();
                    });

                    // property domain special logic
                    if (mode == "property-domain") {
                        modal.find(".btn-create").addClass("disabled");
                        modal.find("#checkDomainAvailability").show();
                        modal.find(".btn-check-availability").show();
                    }

                    // property settings - mini CRM
                   
                }
                modal.modal("show");
                if (siteData.ProcessStatus==-10)
                    api.getViewCache("addon").customizePropertyWebsiteModal(modal);
                
            });
        },
        processShowing: function () {
            showingManager.showAddShowing();
        },
        processNote: function () {
            notesManager.showAddNote();
        },
        editNote: function (e) {
            var id = $(e.currentTarget).data("id");
            notesManager.editNote(id);
        },
       
        editShowing: function (e) {
            var id = $(e.currentTarget).data("id");           
            showingManager.editShowing(id);
        },
        editInstruct: function () {
            showingManager.editInstruct();
        },
        addDeal: function () {
            dealManager.addDeal({ Channel: api.getViewCache("channel"), DisplayAddress: api.getViewCache("addressDisplay"),
                IdListing: api.getViewCache("idListing"),
                PropertyThumbnail: api.getViewCache("propertyThumbnail"),
                ListingPrice: api.getViewCache("listingPrice"),
                source: "listingdetailview"
            });
        },
        printShowings: function () {
            var content = showingManager.printShowings(api.getViewCache("addressDisplay"), window.document.domain);
            var printShowingWindow = window.open("", 'printShowing', "width=1050, height=750, scrollbars=yes");
            printShowingWindow.document.write(content);
        },
        getDocumentData: function (e) {
            var id = $(e.currentTarget).data("id"), obj;
            obj = void 0 != id ? api.getViewCache("listingDocuments").filter(function (i) {
                return i.IdDocument == $(e.currentTarget).data("id") ? i : void 0
            })[0] : void 0;
            return obj;
        },
        navigateToTemplateDetail: function(e){
            var id = $(e.currentTarget).data("id");
            UIManager.navigateTo("TemplateDetail", { id: id, referer: "templatemanager/listing_marketing" });
        },
        generateBrochure: function (e) {
            this.appendRecordLookup();
            var documentData = $.proxy(this.getDocumentData, this);
            var title = "Marketing";
            
            generateBrochure.render(
                title,
                api.getViewCache("listingData"),
                api.getViewCache("agentContactInfo"), 
                api.getViewCache("agentContactInfoCustom"), 
                documentData(e));
            return false;
        },
        propertyMarketing: function (e) {
            this.appendRecordLookup();
            var documentData = $.proxy(this.getDocumentData, this);
            var title = "Property Marketing";
            
            propertyMarketing.render(
                title,
                api.getViewCache("listingData"),
                api.getViewCache("agentContactInfo"), 
                api.getViewCache("agentContactInfoCustom"), 
                documentData(e));
            return false;
        },         
        orderPrints: function (e) {
            this.appendRecordLookup();
            var documentData = $.proxy(this.getDocumentData, this);
            if (api.getUserType() == "Agent") {
                orderPrints.render(documentData(e), api.getViewCache("agentContactInfo"));
            } else {
                orderPrints.render(documentData(e), {});
            }
           
            return false;
        }
    });
});