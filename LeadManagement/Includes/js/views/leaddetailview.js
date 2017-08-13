define(["mustache", "uimanager", "addonmanager", "api", "modals/generate-lead-template", "modals/workflow-manager", "modals/filter-listings", "modals/xcelerateconnect-manager", "mobile", "config", "modals/lead-chart", "modals/calendar-manager", "modals/deal-manager", "modals/contact-manager", "modals/upload-protected-manager", "search-listings", "backbone"],
    function (Mustache, UIManager, AddonManager, api, generateTemplate, workflowManager, filter, xcelerateConnect, mobile, config, leadchart, calendarManager, dealManager, contactManager, protectedUpload) {
        return Backbone.View.extend({
            el: "#mainContentView",

            initialize: function (options) {
                api.getLeadStatus();
                api.getLeadType();
                var me = this;
                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    api.setViewCache("contactContext", null);
                    api.setViewCache("leadContext", null);
                    api.setViewCache("leadDetails", null);
                    api.setViewCache("idLead", options.id);
                    api.setViewCache("loaded", false);
                    api.setViewCache("isMobile", options.isMobile);
                    me.render(options);
                });
            },

            render: function (options) {
                api.getViewCache("addon").init();
                if (options.isMobile) {
                    this.renderMobile(options);
                }
                else {
                    this.renderBrowser(options);
                }

                $("body").on("click", ".nav-tabs > li", function (e) {
                    console.log($(e.currentTarget));
                    if ($(e.currentTarget).hasClass("contactedlistings")) {
                        $(".add-listing").show();
                    } else {
                        $(".add-listing").hide();
                    }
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
    s                    });
                    }
                });
                $("body").on("click", ".delete", function () {
                    var idlistingfile = $(this).data("id");
                    api.getViewCache("file").deleteFile(idlistingfile, $(this).parent());

                });

                $("body").on("refresh.protectedUpload", function () {
                    api.getViewCache("file").getFiles();
                });
                return this;
            },

            renderBrowser: function (options) {
                var adminMode = (options.UserDetail.UserType == "Broker"),
                    enableXcelerateConnect = options.enableXcelerateConnect && !adminMode,
                    enableLeadListingAlert = api.getViewCache("addon").getLeadListingAlertSettings(adminMode); // options.enableLeadListingAlert && !adminMode,
                    allowAgentDeleteLead = options.allowAgentDeleteLead;

                api.setViewCache("allowAgentDeleteLead", allowAgentDeleteLead);
                api.setViewCache("IdWebsite", options.UserDetail.IdWebsite);

                this.$el.html(UIManager.getTemplate({
                    template: "leaddetail", data: $.extend({}, options, {
                        enableLeadListingAlert: enableLeadListingAlert,
                        enableXcelerateConnect: enableXcelerateConnect,
                        enableShowLeadDeals: options.enableShowLeadDeals,
                        showReferralInfo:api.getViewCache("addon").showReferralInfo(),
                        AdminMode: adminMode,
                        allowAgentDeleteLead: allowAgentDeleteLead || adminMode,
                        wrapDripTitle: function () {
                            return function (text, render) {
                                var text = render(text);
                                return api.getViewCache("addon").getDripWorkflowTitle()||text;
                            };
                        },
                    })
                }));
                $("#btn_delete").hide();
                $("#btn_referral_info").parent().hide();
                $("#btn_routeLead").parent().hide();
                $("#btn_requestLeadUpdate").parent().hide();

                UIManager.formatView(this);
                this.loadLeadData();
                //CLM-2557 _  Create new utility function to return lead emall tokens 
                /*api.getLeadEmailContext(api.getViewCache("idLead"), function (result) {
                    console.log("Lead Email Context");
                    console.log(result.Data.leadEmailContext);
                });*/
                //END 
            },

            renderMobile: function (options) {
                this.$el.html(UIManager.getTemplate({ template: "leaddetail", data: options }));

                UIManager.formatView(this);
                this.loadLeadData();

                $("body").on("click", ".arrow", function () {
                    if ($(this).hasClass("arrow-down")) {
                        $(this).removeClass("arrow-down").addClass("arrow-up");
                        $("#extraInfo").show();
                    } else {
                        $(this).removeClass("arrow-up").addClass("arrow-down");
                        $("#extraInfo").hide();
                    }
                });

            },


            events: {
                "click #toolBar #btn_SMS":"sendSMSToLead",
                "click #toolBar #btn_edit": "editLeadContact",
                "click #toolBar .activity": "processActivity",
                "click .navLink": "onNavLink",
                "click #btn_call": "makeCall",
                "click #btn_delete": "deleteLead",
                "click .listing-picker": "showListingPicker",
                "click #showall": "toggleShowAll",
                "click .btn-campaign-detail": "navigateToCampaignDetail",
                "click .btn-logEmail-detail": "getMPSEmailById",
                "click .btn-campaignemail-detail": "getCampaignEmailById",
                "click .js-send-email": "sendEmail",
                "click #btn_drip": "dripEmailWizzard",
                "click #btn_drip_campaign": "addDripCampaign",
                "click .extra-info": "navigageToContactDetail",
                "click #btn_addEvent": "addEvent",
                "click .edit-event": "editEvent",
                "click  .toContactDetail": "editChildContact",
                "click #btn_add_contact": "addContact",
                "click #btn_addDeal": "addDeal",
                "click #btn_filter": "showFilterListingsWizard",
                "click #btn_xcelerate": "xcelerateConnectShow",
                "click #btn_associateListings": "associateListings",
                "click #btn_routeLead": "routeLead",
                "click #btn_requestLeadUpdate": "requestLeadUpdate",
                "change #js-filter-activity": "filterActivityType",
                "click .btn-deal-detail": "navigateToDealDetails",
                "click #btn_referral_info":"setLeadReferralInfo"
            },
            setLeadReferralInfo: function () {
                api.getLeadReferralInfo({ idlead: api.getViewCache("idLead") }, function (response) {
                    if (response.Status) {
                        var info = response.Data.learReferralInfo;
                        api.getBrokerAgents(function (result) {
                            var modal = UIManager.loadModal('modal-leadreferral-info',
                                { "title": "Set Lead Referral Info", "agents": result }, info,
                                function (formData, modalComplete) {
                                    var params = $.extend(formData, { IdLead: api.getViewCache("idLead") });
                                    api.updateLeadReferralInfo(formData, function (data) {
                                        modalComplete(data);
                                    });
                                }, true);

                            if (!modal.loaded) {
                                //should we set up datetimepicker?

                            }
                            modal.modal("show");
                        });
                    }
                });
            },
            sendSMSToLead: function () {
                api.getSmsTemplates({}, function (templates) {

                    //what should we do if there is no phone on the lead?
                    //what should we do if the phone is of a bad format?
                    
                    var modal = UIManager.loadModal("modal-sms", { smstemplates: templates }, {}, function (formData, modalComplete) {

                        var params = $.extend({}, formData, { IdLead: api.getViewCache("idLead"), ToPhoneNumber: api.getViewCache("leadContext").Phone });                       
                        api.sendSMSToLead(params, function (response) {
                            modalComplete(response);
                        });
                    });

                    modal.modal("show");
                    if (!modal.loaded) {
                        modal.on("change", "#SmsTemplate", function (e) {
                            var selvalue = $(this).val();
                            var temp = templates.filter(function (t) {
                                return t.IdSmsTemplate == selvalue;
                            });
                            modal.find("#SmsMessageBody").val(temp[0].SmsTemplateBody);
                        });
                    }
                });
                
            },
            requestLeadUpdate: function () {
                var modal = UIManager.loadModal("modal-request-update", {}, { "Comments": "" }, function (formData, modalComplete) {
                    var params = $.extend({}, formData, { idlead: api.getViewCache("idLead") });
                    api.requestLeadUpdate(params, function (response) {
                        modalComplete(response);
                    });
                });
                modal.modal("show");

            },
            routeLead: function () {
                var processActivity = $.proxy(this.processActivity, this);
                var deleteLead = $.proxy(this.deleteLead, this);


                var modal = UIManager.loadModal(
                'modal-route-lead',
                {},
                {},
                function (formData, modalComplete) {
                    var params = $.extend(formData, { "IdLead": api.getViewCache("idLead") });
                    if (formData.submittype == "reassign") {
                        //trigger reassign click event and close modal
                        modal.modal("hide");
                        processActivity(null);
                        return false;

                    } else if (formData.submittype == "forward") {
                        var email = modal.find("#email").val();
                        //validate email 
                        var mailformat = /^\w+([\.-]?\w+)*@\w+([\.-]?\w+)*(\.\w{2,3})+$/;
                        if (!email.match(mailformat)) {
                            $("#email").validationEngine('showPrompt', 'Please provide email in the valid email format!', 'load');
                            return false;
                        }
                        console.log(params);
                        api.forwardLead(params, function (result) {
                            //console.log(result);
                            modal.data("title", "Forward Lead");
                            modalComplete(result);
                           
                            
                        });
                    } else if (formData.submittype == "routing") {
                        api.startLeadRouting(params, function (result) {
                            modal.data("title", "Start Lead Routing");
                            modalComplete(result);
                        });
                    } else if (formData.submittype == "delete") {
                        //console.log(params);
                        api.deleteLead(params, function (result) {
                            modal.data("title", "Delete Lead");
                            modalComplete(result);
                            if (result.Status) {
                                setTimeout(function () { UIManager.navigateTo("leadmanager"); }, 500);
                            }
                        });
                    }

                }, true);
                modal.find("#email").on("click", function () { $("#email").validationEngine('hide'); });
                modal.modal("show");
            },
            getMPSEmailById: function (e) {

                var idEmail = $(e.currentTarget).data("id");
                var modal = UIManager.loadModal('modal-mpsemail', {}, {});
                modal.find('#previewer').html(""); 
                modal.find('#subject').html(""); 
                modal.find('#datecreated').html("");
                modal.find("#preview-loader").html("");
                api.getMPSEmailById({ idEmail: idEmail },  
                    function (response) {
                        if (response.Status) {
                            var mpsemail=response.Data.logMPSEmail
                            modal.find('#subject').html(mpsemail.Subject)
                            modal.find('#previewer').html(mpsemail.Body);
                            modal.find('#datecreated').html(mpsemail.DateCreated);
                        } else {
                            $("#preview-loader").html("<h3 style='color:red'>Error retrieving email details.</h3>");
                        }

                    }, $("#preview-loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));

                modal.modal("show");
            },
            getCampaignEmailById: function (e) {

                var idCampaignEmail = $(e.currentTarget).data("id");
                var modal = UIManager.loadModal('modal-campaign-email', {}, {});
                document.getElementById('previewer').contentWindow.document.body.innerHTML = "";
                modal.modal("show");
                $("#preview-loader").html("");
                api.getCampaignEmailById({ IdCampaignEmail: idCampaignEmail, IdContact: api.getViewCache("contactContext").IdContact, idlead: api.getViewCache("idLead") },

                    function (response) {

                        if (response.Status) {
                            document.getElementById('previewer').contentWindow.document.body.innerHTML = response.Data.body;

                        } else {
                            $("#preview-loader").html("<h3 style='color:red'>Error retrieving email details.</h3>");
                        }

                    }, $("#preview-loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
            },
            associateListings: function () {
                var loadLeadData = $.proxy(this.loadLeadData, this);

                var lead = api.getViewCache("leadContext");
                var idlead = api.getViewCache("idLead");
                var selectedListing = null;

                var modal = UIManager.loadModal('modal-associate-listings', {}, { idlead: idlead, Message: "" },
                function (formData, modalComplete) {
                    var params = {};
                    var titleparts = [];
                    var title;

                    titleparts.push(selectedListing.AddressDisplay);
                    if (selectedListing["ListingPrice"]) {
                        titleparts.push(formatMoney(selectedListing["ListingPrice"], 0, ".", ",", "$"));
                    }
                    var bedbathsparts = [];
                    if (selectedListing["Beds"]) {
                        bedbathsparts.push(selectedListing["Beds"] + " BD ");
                    }
                    if (selectedListing["Baths"]) {
                        bedbathsparts.push(selectedListing["Baths"] + " BA ");
                    }
                    title = titleparts.join(" ") + bedbathsparts.join(" / ");

                    params = $.extend({}, { title: title, IdListing: selectedListing.IdListing, PropertyThumbnail: selectedListing.PropertyThumbnail, Channel: selectedListing.Channel }, formData);
                    //console.log(params);
                    api.addLeadListingAssociation(params, function (data) {
                        if (data.Status) {
                            loadLeadData();
                        }
                        modalComplete(data);
                    });
                }, true);

                var contactListings = api.getViewCache("leadContext").ContactListings || [];
                contactListings = contactListings.map(function (ele) {
                    return ele.IdRecord;
                });


                $("#listings").searchListings({ maxheight: 195,
                    renderSelectedText: "SELECTED",
                    renderSelectText: "SELECT LISTING",
                    validateListingRenderStatusCallback: function (listing) {
                        //return (contactListings.length > 0 && $.inArray(listing.IdListing, contactListings) > -1);
                        //always return false - we can add same listing more than once here.
                        return false;
                    },
                    listingSelectCallback: function (selectedListings) {
                        selectedListing = selectedListings.filter(function (l) {
                            return $.inArray(l.IdListing, contactListings) < 0;
                        })[0];

                        modal.find(".btn-submit").removeClass('disabled');
                        $(".search-listing").find(".text-info").html(selectedListing.AddressDisplay).end().show();
                        $("#listings").data('searchListings').clearSearch();
                    }
                });

                modal.modal("show");
                modal.find(".btn-submit").addClass('disabled');

            },
            xcelerateConnectShow: function () {
                console.log(api.getViewCache("leadContext"));
                xcelerateConnect.Show({ lead: api.getViewCache("leadContext") });
            },
            filterCallback: function (selectedFilters) {
                var loadLeadData = $.proxy(this.loadLeadData, this);

                var formDataFilters = {};
                var displayFilters = {};
                for (var key in selectedFilters) {

                    var arrKeyValues = [];
                    var arrKeyNames = [];

                    if (key == "location") {
                        try {
                            selectedFilters["location"] = JSON.parse(selectedFilters["location"]);
                        } catch (ex) {
                            selectedFilters["location"] = [];
                        }
                    }

                    if (typeof selectedFilters[key] == "object") {
                        //for multiselect 
                        $.each(selectedFilters[key], function (ind, o) {
                            arrKeyValues.push(o.split("|")[0]);
                            arrKeyNames.push(o.split("|")[1]);
                        });
                        formDataFilters[key] = arrKeyValues.join(",");
                        displayFilters[key] = arrKeyNames.join(";");
                    } else {

                        if (selectedFilters[key].indexOf("|") > 0) {
                            formDataFilters[key] = selectedFilters[key].split("|")[0];
                            displayFilters[key] = selectedFilters[key].split("|")[1];
                        }
                        else {
                            //keyword  doesnt have the value|display value 
                            formDataFilters[key] = selectedFilters[key];
                            displayFilters[key] = selectedFilters[key];
                        }
                    }
                }

                var arrCampaignNameParts = [];
                if (displayFilters.location.length != 0)
                    arrCampaignNameParts.push(displayFilters.location.split(";").join("; "));
                if (displayFilters.channel !== "")
                    arrCampaignNameParts.push(displayFilters.channel);
                if (displayFilters.pricemin !== "$0" || displayFilters.pricemax != "$Max")
                    arrCampaignNameParts.push(displayFilters.pricemin + "-" + displayFilters.pricemax);
                if (displayFilters.beds !== "")
                    arrCampaignNameParts.push(displayFilters.beds + "beds");
                if (displayFilters.propertytype !== "")
                    arrCampaignNameParts.push(displayFilters.propertytype);
                if (displayFilters.baths !== "")
                    arrCampaignNameParts.push(displayFilters.baths + "baths");
                if (displayFilters.keyword !== "")
                    arrCampaignNameParts.push("Keyword:" + displayFilters.keyword.toUpperCase());
                if (displayFilters.lifestyle !== "")
                    arrCampaignNameParts.push("Lifestyle:" + displayFilters.lifestyle);
                if (displayFilters.openhouse !== "")
                    arrCampaignNameParts.push("Open House");
                if (displayFilters.datasourcetype !== "")
                    arrCampaignNameParts.push(displayFilters.datasourcetype);
                if (displayFilters.lotacreage !== "")
                    arrCampaignNameParts.push(displayFilters.lotacreage);
                if (displayFilters.parking !== "")
                    arrCampaignNameParts.push(displayFilters.parking);

                var filtersNoCustom = $.extend({}, selectedFilters);
                delete filtersNoCustom["customfilters"];
                var campaignName = "Listing Alert";
                if (arrCampaignNameParts.length > 0) {
                    if (arrCampaignNameParts.length > 4) {
                        arrCampaignNameParts.length = 4;
                        campaignName += " [" + arrCampaignNameParts.join(" ,") + " ...] ";
                    }
                    else {
                        campaignName += " [" + arrCampaignNameParts.join(" ,") + "] ";
                    }
                }
                campaignName += " created on " + getTodayDate("mm/dd/yyyy") + " for " + api.getViewCache("leadContext").Name;
                if (campaignName.length == 0) {
                    campaignName = "Campaign Created On " + getTodayDate("mm/dd/yyyy");
                }


                var params = $.extend({}, formDataFilters, { "filters": JSON.stringify(filtersNoCustom), name: campaignName, idlead: api.getViewCache("idLead"), "status": false });

                api.addLeadCampaign(params, function (data) {
                    if (data.Status) {
                        Growl.success({ title: "Add Listing Alert", text: "Add Listing Alert succeeded" });
                        loadLeadData();
                    } else {
                        Growl.error({ title: "Add Listing Alert", text: "Error Add Listing Alert" });
                    }
                });
            },
            showFilterListingsWizard: function () {
                if (!this.filter) this.filter = new filter("Add Alert", {}, $("#spinner_filter"), $("<i class='icon-spinner icon-spin'></i>"));
                this.filter.showModal($.proxy(this.filterCallback, this), {});
            },
            addDripCampaign: function () {
                var loadLeadData = $.proxy(this.loadLeadData, this);
                console.log(api.getViewCache("leadContext"));
                var bdate;
                try{
                    var extraInfo = JSON.parse(api.getViewCache("leadContext").ExtraInfo);
                    var bd = extraInfo.filter(function(ele){
                        return ele["birthday"] && ele["birthday"]!="" //and valid date
                    });                    
                    if (bd.length > 0) {
                        //Given a date string of "March 7, 2014", parse() assumes a local time zone, 
                        //but given an ISO format such as "2014-03-07" it will assume a time zone of 
                        //UTC (ES5 and ECMAScript 2015). Therefore Date objects produced using those 
                        //strings may represent different moments in time depending on the version of 
                        //ECMAScript supported unless the system is set with a local time zone of UTC. 
                        //This means that two date strings that appear equivalent may result in two 
                        //different values depending on the format of the string that is being converted.

                        var birthday = new Date(bd[0].birthday + "T00:00:00");
                        var rightnow = new Date();
                        if (birthday >= rightnow) {
                            bdate = birthday;
                        } else {
                            
                            var year = birthday.getFullYear();
                            var month = birthday.getMonth();                                                       
                            var day = birthday.getDate();                            
                            bdate = new Date(year + 1, month, day);
                        }
                        
                    }
                } catch (ex) {
                    console.log("parsing BD for workflow error lead detail");
                }
                
                if (!this.myWofkflowManager) this.myWofkflowManager = new workflowManager({ idlead: api.getViewCache("idLead"),
                    type: 50,
                    dripCampaigns: api.getViewCache("leadContext").DripMarketingCampaigns
                });
                this.myWofkflowManager.addDripCampaign(loadLeadData, { Birthday: bdate });
            },

            addContact: function (e) {
                var loadLeadData = $.proxy(this.loadLeadData, this);
                contactManager.showAddContactEditor({ idParentContact: $(e.currentTarget).data("id"), enableGTS: config.enableGTS }, loadLeadData);
            },

            editChildContact: function (e) {
                var elem = $(e.currentTarget);
                var loadLeadData = $.proxy(this.loadLeadData, this);
                var callback = function () {
                    $("#extraInfo").hide();
                    loadLeadData();
                };
                contactManager.showEditContactEditor({ enableGTS: config.enableGTS, idContact: $(e.currentTarget).data("id") }, callback);

            },

            editLeadContact: function (e) {
                if (contactManager.getState() != null) return;
                contactManager.open($(e.currentTarget).find("span"), true);
                
                var loadLeadData = $.proxy(this.loadLeadData, this);
                var callback = function () {
                    $("#extraInfo").hide();
                    loadLeadData();
                };
                var adminMode = (api.getUserType() == "Broker");
                api.getTags(function (tags) {
                    contactManager.showEditLeadEditor({ idlead: api.getViewCache("leadContext").IdLead, adminMode: adminMode, enableGTS: config.enableGTS }, callback);
                });
                
            },

            dripEmailWizzard: function () {
                var view = this;
                var loadLeadData = $.proxy(this.loadLeadData, this);

                require(["modals/drip-email-new"], function (dripEmail) {
                    if (!view.wizardDripEmail) {
                        view.wizardDripEmail = new dripEmail(
                                                { recipientType: "contact",
                                                    childcontacts: (config.allowChildContactsPerAccount) ? api.getViewCache("leadContext").ChildContacts : [],
                                                    recipient: api.getViewCache("leadContext").IdContact,
                                                    type: EmailTemplateTypeEnum.CUSTOMIZED,
                                                    childContactsOnly: false,
                                                    idlead:api.getViewCache("idLead"),
                                                    comments: ""
                                                });

                    }
                    view.wizardDripEmail.showWizard({ callback: loadLeadData }, $("#btn_drip > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
                });
            },

            sendEmail: function (e) {
                var el = $(e.currentTarget);
                generateTemplate.render(api.getViewCache("IdWebsite"), el, api.getViewCache("leadDetails"));
                el.append("<i class='icon-spinner icon-spin' style='position: absolute; top: 40px; font-size: 20px;'></i>");
                return false;
            },

            navigateToCampaignDetail: function (e) {
                var idCampaign = $(e.currentTarget).data("id");
                UIManager.navigateTo("CampaignDetail", { id: idCampaign });
            },

            navigageToContactDetail: function (e) {
                var idContact = $(e.currentTarget).data("id");
                UIManager.navigateTo("ContactDetail", { id: idContact });
            },

            filterActivityType: function (e) {
                var ele = $(e.currentTarget);
                if (ele.val() == "all") {
                    $("#activityHistory table").find('tr.datarow').show();
                    $("#activityHistory table").find('tr.datarow:gt(9)').hide();
                    if (ele.data("count") > 10) {
                        $("#showall").closest("tr").show();
                    }
                } else {
                    $("#activityHistory table").find('tr.datarow').hide();
                    $("#activityHistory table").find('tr.datarow[data-type=' + ele.val() + ']').show();
                    $("#showall").closest("tr").hide();
                }                
            },
            toggleShowAll: function (e) {
                var ele = $(e.currentTarget);

                if (ele.data("action") == "show") {
                    //show all the records
                    $("#activityHistory table").find('tr.datarow').show();
                    ele.html("Hide <i class='icon-sort-up'></i>");
                    ele.data("action", "hide");
                } else {
                    $("#activityHistory table").find('tr.datarow:gt(9)').hide(); //:gt(index) index is 0-based so to see 10 rows use 9!
                    ele.html("Show All <i class='icon-sort-down'></i>");
                    ele.data("action", "show");
                }
            },

            makeCall: function () {
                var phone = api.getViewCache("leadContext").Phone.replace(/[^\d]/gi, '');
                var idLead = api.getViewCache("idLead");
                var idAgent = api.getViewCache("leadContext").IdAgent;
                var me = this;

                api.logCall(idLead, idAgent, function (result) {
                    UIManager.promptResult(result, "Add Acctivity", function () { me.loadLeadData(); });
                });

                mobile.makeCall(phone);
            },

            deleteLead: function () {
                var defaults = { "title": "Delete Lead", idcontact: api.getViewCache("leadContext").IdContact };
                var modal = UIManager.loadModal('modal-delete-lead', defaults, {},
                function (formData, modalComplete) {
                    api.deleteLead($.extend({}, formData, { idlead: api.getViewCache("idLead") }), function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            //TODO: is it ok to use setTimeout in the view?
                            setTimeout(function () { UIManager.navigateTo("leadmanager"); }, 500);
                        }
                    });
                });
                modal.modal("show");
                modal.find("[name='markAsSpam']").prop('checked', false);
                modal.find(".icheck").iCheck('update');
            },

            loadLeadData: function () {
                var idLead = api.getViewCache("idLead");

                
                var displayCampaingsFilters = $.proxy(this.displayCampaingsFilters, this);
                var showLeadDeals = $.proxy(this.showLeadDeals, this);
                api.getLeadDetail({ "idLead": idLead, "flag": api.getViewCache("addon").getDefaultFlag() }, function (responsedata) {
                    if (responsedata.Status) {
                        var result = responsedata.Data.lead;

                        
                        var isRegisteredUser = (result.IdUser > 0);
                        api.setViewCache("leadDetails", { "idContact": result.IdContact, "email": result.Email, "name": result.Name, "agentName": result.AgentName });
                        var allowAgentDeleteLead = (api.getUserType() == "Broker");
                        var showReferralInfo = api.getViewCache("addon").showReferralInfo();
                        result.DisplayFlag = [];
                        if (result.Flag) {
                            var arrFlags = result.Flag.split(",").filter(function (t) {
                                return t != "";
                            });

                            var allFlags = api.getLeadFlag();
                            var iscompanylead = allFlags.filter(function (flag) {
                                return flag.Value == "Company Lead";
                            });

                            allowAgentDeleteLead = ((api.getUserType() == "Agent") &&
                                api.getViewCache("allowAgentDeleteLead") &&
                                    (iscompanylead.length == 0)) || (api.getUserType() == "Broker");

                            //CLM-3489
                            showReferralInfo = api.getViewCache("addon").showReferralInfo() && iscompanylead;


                            $.each(arrFlags, function (ind, ele) {
                                var found = allFlags.filter(function (f) {
                                    return f.Value == ele;
                                });

                                if (found.length > 0) {
                                    //var matches = found[0].Value.match(/\b(\w)/g);
                                    //var acronym = matches.join('');
                                    result.DisplayFlag.push({ Key: found[0].Key, Value: found[0].Value });

                                }
                            });

                        } else {
                            allowAgentDeleteLead = ((api.getUserType() == "Agent") &&
                                api.getViewCache("allowAgentDeleteLead")) || (api.getUserType() == "Broker");
                        }

                        if (allowAgentDeleteLead) {
                            $("#btn_delete").show();
                        }

                        if (showReferralInfo) {
                            $("#btn_referral_info").parent().show();
                        }

                        if (result.IdAgent == "") {
                            $("#btn_routeLead").parent().show();
                            $("#btn_requestLeadUpdate").parent().hide();

                        } else {
                            $("#btn_routeLead").parent().hide();
                            $("#btn_requestLeadUpdate").parent().show();
                        }
                        api.getContact({ idcontact: result.IdContact }, function (response) {
                            if (response.Status) {
                                var data = response.Data.contact;
                                //we keep the original data for lookup
                                result.EmailVerified = data.Email && data.ContactFlag.indexOf("EmailVerified") > -1;
                                result.PhoneVerified = data.Phone && data.ContactFlag.indexOf("PhoneVerified") > -1;

                                api.setViewCache("contactContext", data);
                                result.ContactGroupName = data.ContactGroupName;
                               

                                result.Tag = "";
                                if (data.Tag) {
                                    var arrTags = data.Tag.split(",").filter(function (t) {
                                        return t != "";
                                    });
                                    result.Tag = arrTags.join(",");
                                }

                                api.setViewCache("leadContext", result);


                                if (result.LeadStatus) {
                                    //result.LeadStatusName = getKeyByValue(api.getLeadStatus(), result.LeadStatus);
                                }
                                if (result.LeadType) {

                                    result.LeadType = getKeyByValue(api.getLeadType(), result.LeadType);
                                }
                                var regexPhoneUsa = /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/;
                                if (result.Phone) {
                                    if (regexPhoneUsa.test(result.Phone)) {
                                        result.PhoneDisplay = result.Phone.replace(regexPhoneUsa, "($1) $2-$3");
                                    } else
                                        result.PhoneDisplay = result.Phone;
                                }
                                var camp = [];
                                if (result.ListingSearchCampaigns.length > 0) {
                                    $.each(result.ListingSearchCampaigns, function (ind, ele) {
                                        ele.DateCreated = getShortDateString(new Date(ele.DateCreated));
                                        ele.Active = (ele.Active == 'Y') ? 'Active' : 'Inactive';
                                        ele.Ratio = ((ele.EmailOpened / ele.EmailSent) * 100).toFixed();
                                        ele.Frequency = getValueByKey([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], ele.Frequency);
                                        camp.push(ele);
                                    });
                                }
                                result.ListingSearchCampaigns = camp;
                                result.LeadListingSearchCampaignCount = camp.length;

                                camp = [];
                                if (result.DripMarketingCampaigns.length > 0) {
                                    $.each(result.DripMarketingCampaigns, function (ind, ele) {
                                        ele.Active = (ele.Active) ? 'Active' : 'Inactive';
                                        camp.push(ele);
                                    });
                                }
                                result.DripMarketingCampaigns = camp;
                                result.LeadDripMarketingCampaignCount = camp.length;

                                result.ActivitiesFiltered = result.Activities.filter(function (item) {
                                    return item.Type != ActivityTypeEnum.STATUSCHANGED;
                                });
                                result.ActivityTypes = [];
                                var flag = [];
                                
                                result.ActivitiesFiltered.forEach(function (act, ind) {
                                    if (!flag[act.Type]) {
                                        flag[act.Type] = true;
                                        result.ActivityTypes.push({value:act.Type,key:act.Description})
                                    }                                    
                                });

                                //console.log(result.ActivityTypes);
                                result.ActivityCount = result.ActivitiesFiltered.length;
                                result.ContactsCount = result.ChildContacts.length;

                                result.ChildContacts = result.ChildContacts.map(function (ele) {
                                    if (ele.Phone) {
                                        if (regexPhoneUsa.test(ele.Phone)) {
                                            ele.Phone = ele.Phone.replace(regexPhoneUsa, "($1) $2-$3");
                                        }
                                    }

                                    if (ele.ExtraInfo) {
                                        try {
                                            ele.ExtraInfo = JSON.parse(ele.ExtraInfo);
                                            for (var i = 0; i < ele.ExtraInfo.length; i++) {
                                                var othername = ele.ExtraInfo[i].othername;
                                                if (othername) {
                                                    if (othername.toLowerCase() == "title") {
                                                        ele.Title = ele.ExtraInfo[i].othervalue;
                                                    }
                                                }


                                            }
                                        } catch (err) {


                                        }
                                    }
                                    return ele;
                                });

                                result.CalendarEventsCount = result.CalendarEvents.length;
                                result.showCalendarEvents = (api.getViewCache("isMobile")) ? api.getViewCache("isMobile") : config.enableLeadCalendar;
                                if (result) {
                                    result = $.extend({}, result, config,
                                {
                                    wrapped: function () {
                                        return function (text, render) {
                                            var text = render(text);
                                            if (text === "") return text;
                                            var comments = text.split("--");
                                            if (comments.length > 1) {
                                                var rendered = '';
                                                comments.forEach(function (v, i, arr) {
                                                    rendered += ("<span class='space'>" + v + "</span><br/>");
                                                });
                                                return rendered;
                                            } else return text;
                                        };
                                    },
                                    displayEventStatus: function () {
                                        return function (text, render) {
                                            var status = render(text);
                                            if (status == 10) return "Scheduled";
                                            if (status == 100) return "Completed";
                                        };
                                    }
                                });


                                    //dummy data for extra info
                                    //var extraInfo = [{ "othername": "ACCOUNTID", "othervalue": "A6UJ9A0012ND", "control": "other" }, { "othername": "Work Time", "othervalue": "9am - 5pm", "control": "other"}];
                                    //ExtraInfo for phone, address and email is having different structure - so, not all have the same structure...

                                    var extraInfo = [];
                                    try {
                                        if (result.ExtraInfo)
                                            extraInfo = JSON.parse(result.ExtraInfo);
                                    } catch (err) {
                                        console.log(err);
                                        // potential ExtraInfo serialization bug
                                        // ignore all Extrainfo.
                                    }
                                    try {
                                        $.each(extraInfo, function (ind, control) {
                                            switch (control.control) {
                                                case "phone":
                                                    {
                                                        result.ExtraInfoPhones = $.grep(extraInfo, function (o) {
                                                            return o.control == "phone";
                                                        });
                                                        $.each(result.ExtraInfoPhones, function (i, ele) {
                                                            ele.ptDisplay = function () {
                                                                return function (val, render) {
                                                                    switch (render(val)) {
                                                                        case "0":
                                                                            {
                                                                                return "Mobile Phone";
                                                                            }
                                                                        case "1":
                                                                            {
                                                                                return "Home Phone";
                                                                            }
                                                                        case "2":
                                                                            {
                                                                                return "Work Phone";
                                                                            }
                                                                    }
                                                                };
                                                            };
                                                        });
                                                    }
                                                case "address":
                                                    {
                                                        //TODO: add function to render the address nicely 
                                                        //if some of the address values are missed 
                                                        result.ExtraInfoAddresses = $.grep(extraInfo, function (o) {
                                                            return o.control == "address";
                                                        });

                                                        $.each(result.ExtraInfoAddresses, function (i, ele) {
                                                            ele.displayAddress = "";
                                                            var temp = [];
                                                            temp.push(ele.address1);
                                                            temp.push(ele.address2);
                                                            temp.push(ele.city);
                                                            temp.push((ele.state + " " + ele.zip).trim());
                                                            temp.push(ele.country);
                                                            //remove empty or undefined
                                                            temp = temp.filter(function (e) {
                                                                return e;
                                                            });
                                                            ele.displayAddress = temp.join(", ");
                                                        });
                                                        break;
                                                    }
                                                case "email":
                                                    {
                                                        result.ExtraInfoEmails = $.grep(extraInfo, function (o) {
                                                            return o.control == "email";
                                                        });

                                                        break;
                                                    }
                                                case "other":
                                                    {
                                                        if (config.enableGTS) {
                                                            if (control.othername.toLowerCase() == "url") {
                                                                result.URL = control.othervalue;
                                                            } else if (control.othername.toLowerCase() == "location") {
                                                                result.Location = control.othervalue;
                                                            } else if (control.othername.toLowerCase() == "agents") {
                                                                result.AgentCount = control.othervalue;
                                                            } else {
                                                                result.ExtraInfoOther = $.grep(extraInfo, function (o) {
                                                                    return o.control == "other";
                                                                });
                                                            }
                                                        } else {

                                                            result.ExtraInfoOther = $.grep(extraInfo, function (o) {
                                                                return o.control == "other";
                                                            });


                                                        }
                                                        break;
                                                    }
                                                default:
                                                    {
                                                        //add here user created extra info
                                                        break;
                                                    }
                                            }
                                        });



                                    } catch (e) {
                                        console.log(e);
                                        console.log(extraInfo);
                                    }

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


                                    result.EmailPreference = (result.IdEmailPreference == -1) ? true : false;
                                    result.displayName = function () {
                                        return function (val, render) {
                                            return render(val) ? render(val) : "[no name]";
                                        };
                                    };

                                   
                                    
                                    var leadhtml = UIManager.getTemplate({
                                        path: "misc/", template: "lead", data: $.extend(result,
                                            {
                                                isRegisteredUser: isRegisteredUser,
                                                enableGTS: config.enableGTS,
                                                enableDripCampaign: config.enableDripCampaign,
                                                enableShowLeadDeals: config.enableShowLeadDeals,
                                                wrapLabel: function () {
                                                    return function (text, render) {
                                                        var text = render(text);
                                                        if (text.toLowerCase() === "broker or office") return "broker";
                                                        else return text.toLowerCase();
                                                       
                                                    };
                                                }
                                            })
                                    });
                                    
                                    $("#dataLead").html(leadhtml).find(".tip").tooltip();
                                    
                                    api.getViewCache("addon").addCustomLeadData(result);

                                    displayCampaingsFilters();

                                    if (config.enableLeadDocuments) {
                                        var file = new protectedUpload({ IdSource: api.getViewCache("idLead"), IdFileType: FileTypeEnum.LEAD, "displayFilesEle": $("#dataLead").find("#Docs"), enableDelete: true });
                                        api.setViewCache("file", file);
                                        api.getViewCache("file").getFiles();
                                    }
                                    if (config.enableShowLeadDeals) {
                                        showLeadDeals();
                                    }

                                    /* draw lead activity chart */
                                    var leadChart = new leadchart(result, "#leadChart");
                                    leadChart.drawChart();

                                    $("[name='showChart']").iButton({
                                        labelOn: "<i class='icon-table'></i>",
                                        labelOff: "<i class='icon-bar-chart'></i>",
                                        handleWidth: 30,
                                        change: function ($input) {
                                            var checked = $input.is(":checked") ? true : false;
                                            if (checked) {
                                                $("#activityHistory").show();
                                                $("#leadChart").hide();
                                            } else {
                                                $("#activityHistory").hide();
                                                $("#leadChart").show();
                                                $("#js-filter-activity").val("all");
                                                $.uniform.update();
                                                leadChart.drawChart();
                                            }
                                        }
                                    });


                                    $("#activityHistory").show();
                                    $("#leadChart").hide();

                                    if (result.ActivitiesFiltered.length <= 10) {
                                        $("#showall").closest("tr").hide();
                                    }
                                    
                                    $("#activityHistory table").find('tr.datarow:gt(9)').hide(); //gt is jquery selector that counts from 0                                   
                                    $(".uniform").uniform();



                                    $("#leadCampaigns table").find(".tip").tooltip("destroy").tooltip();


                                    $("[name='calendarFilter']").iButton({
                                        labelOn: "<i class='icon-ok'></i>",
                                        labelOff: "<i class='icon-remove'></i>",
                                        handleWidth: 30,
                                        change: function ($input) {
                                            var checked = $input.is(":checked") ? true : false;
                                            if (checked) {
                                                $("#calendarEvents table tr[data-status='100']").hide();
                                                //hide completed 
                                            } else {
                                                //show completed 
                                                $("#calendarEvents table tr[data-status='100']").show();
                                            }
                                        }
                                    });

                                    $("#calendarEvents table tr[data-status='100']").hide();
                                    //question counter?

                                } else {
                                    $("#dataLead").html("Invalid Lead");
                                }

                                var verificationcode = api.getViewCache("leadContext")["LeadRoutingVerificationCode"];

                                if (verificationcode != "") {
                                    var modal = UIManager.loadModal('modal-lead-alert', {}, {},
                                        function (formData, modalComplete) {
                                            api.AcknowledgeLeadRouting({ IdLead: api.getViewCache("idLead"), VerificationCode: verificationcode },
                                            function (result) {
                                                modalComplete(result);
                                            });
                                        });
                                    modal.modal("show");
                                }
                            }
                        });
                    }

                });
            },

            displayCampaingsFilters: function () {
                var tableCampaigns = $("#myCampaigns");
                var dataRows = tableCampaigns.find(".datarow");

                if (dataRows.length > 0) {
                    $.each(dataRows, function (ind, row) {
                        var filters = ($(row)).data("filters");
                        var displayFilters = {};

                        for (var key in filters) {
                            var arrKeyNames = [];

                            if (typeof filters[key] == "object") {
                                $.each(filters[key], function (ind, o) {
                                    arrKeyNames.push(o.split("|")[1]);
                                });
                                displayFilters[key] = arrKeyNames.join(",");
                            } else {
                                if (filters[key].indexOf("|") > 0) {
                                    displayFilters[key] = filters[key].split("|")[1];
                                } else {
                                    displayFilters[key] = filters[key];
                                }
                            }
                        }

                        var ele = "";

                        (displayFilters[key] !== "" &&
                    displayFilters[key] !== (api.getViewCache("curSymbol") + "0") &&
                    displayFilters[key] !== (api.getViewCache("curSymbol") + "Max") &&
                    displayFilters[key] !== "0+" &&
                    displayFilters[key] !== "0 sq.ft." &&
                    displayFilters[key] !== "Max sq.ft." &&
                    displayFilters[key] !== "0 sq.m." &&
                    displayFilters[key] !== "Max sq.m.") ||
                    (displayFilters[key] == (api.getViewCache("curSymbol") + "0") && key.toUpperCase() == "PRICEMAX")


                        for (var key in displayFilters) {
                            if (displayFilters[key] !== "" &&
                                displayFilters[key] !== (api.getViewCache("curSymbol") + "0") &&
                                    displayFilters[key] !== (api.getViewCache("curSymbol") + "Max") &&
                                        displayFilters[key] !== "0+" &&
                                        displayFilters[key] !== "0 sq.ft." &&
                                        displayFilters[key] !== "Max sq.ft." &&
                                        displayFilters[key] !== "0 sq.m." &&
                                        displayFilters[key] !== "Max sq.m.") {
                                ele += " <span class='label label-blue'>" + ((key == "datasourcetype") ? "LISTINGS" : key.toUpperCase()) + ":" + displayFilters[key] + "</span> ";
                            }
                        }

                        $(row).find(".display-filters").append(ele);
                    });
                }
            },

            addToContacts: function () {
                //TODO:Ask Brian about btn-submit and modal.load
                var modal = UIManager.loadModal('modal-add-contact', {
                    "title": "Add To PhoneBook",
                    "name": api.getViewCache("leadContext").Name,
                    "phone": api.getViewCache("leadContext").Phone,
                    "email": api.getViewCache("leadContext").Email
                }, {}, null);
                //if (!modal.loaded) {
                modal.on("click.modalManager", ".btn-submit", function () {
                    modal.modal('hide');
                    mobile.addToContact(params);
                });
                //}
                modal.modal("show");

            },

            processActivity: function (e) {
                var context = {};
                var modal = null;
                var activitytype = e ? $(e.currentTarget).closest(".activity").data("type") : 1;
                var idLead = api.getViewCache("idLead");
                var idAgent = api.getViewCache("leadContext").IdAgent;
                loadLeadData = $.proxy(this.loadLeadData, this);
               
                switch (activitytype) {
                    case ActivityTypeEnum.REASSIGNLEAD:
                        api.getAgents(function (result) {
                            var agents = $.extend(true, [], result);
                            if (api.getUserType() == "Broker") {
                                agents.unshift({ "Key": "unassigned", "Value": "[unassigned]" });
                            }
                            modal = UIManager.loadModal('modal-reassign',
                            { "title": "Reassign Leads", "agents": agents, adminMode: (api.getUserType() == "Broker") },
                            { "idagent": idAgent, Comments: "" }, function (formData, modalComplete) {
                                api.reassignLead(idLead, $.extend({}, formData, { "ShouldNotifyAgentByEmail": $(".notification").prop("checked") ? "Y" : "N" }), function (result) {
                                    modalComplete(result);
                                    loadLeadData();
                                });
                            });
                            modal.modal("show");
                            modal.find(".notification").iCheck("check");
                        });
                        break;
                    case ActivityTypeEnum.ADDNOTE:
                        context = { title: 'Add Notes', commentsLabel: "Notes", showActivityTypeDropdown: false };
                        break;
                    default:
                        context = { title: 'Add Activity',
                            commentsLabel: "Comments",
                            showActivityTypeDropdown: { ActivityTypeList: api.getActivityType().filter(function (activity) {
                                return (activity.Value != ActivityTypeEnum.REASSIGNLEAD &&
                                    activity.Value != ActivityTypeEnum.ADDNOTE &&
                                    activity.Value != ActivityTypeEnum.STATUSCHANGED &&
                                    activity.Value < 1000);
                            })
                            }
                        };

                        if (api.getViewCache("leadContext").ChildContacts.length > 0) {
                            context = $.extend(context, { childContacts: api.getViewCache("leadContext").ChildContacts, showChildContacts: config.enableGTS });
                        }
                        if (config.enableGTS) {
                            context = $.extend(context, { products: ["Xcelerate", "Affinity"], showProducts: config.enableGTS });
                        }
                        break;
                }

                if (activitytype != ActivityTypeEnum.REASSIGNLEAD) {

                    modal = UIManager.loadModal(
                    'modal-activity',
                    context,
                    { "activitytype": activitytype },
                    function (formData, modalComplete) {
                        api.addLeadActivity(idLead, idAgent, formData, function (result) {
                            modalComplete(result);
                            loadLeadData();
                        });
                    }, true);

                    if (config.enableGTS) {
                        modal.find("#gtsproducts").hide();
                        modal.on("change", "[name='activitytype']", function (e) {
                            if ($(this).val() >= 100) {
                                modal.find("#gtsproducts").show();
                                modal.find("[name='idrecord']").val("Affinity").change();
                            } else {
                                modal.find("#gtsproducts").hide();
                            }
                        });
                    }
                    modal.modal("show");
                }


            },

            onNavLink: function (e) {
                var view = $(e.currentTarget).data("ref");
                UIManager.navigateTo(view);
            },

            addEvent: function () {
                calendarManager.addEvent(
                $.proxy(this.loadLeadData, this),
                { idLead: api.getViewCache("idLead"), "leadName": api.getViewCache("leadContext").Name }
            );

            },

            editEvent: function (e) {
                var idevent = $(e.currentTarget).closest(".datarow").data("id");
                var event = api.getViewCache("leadContext").CalendarEvents.filter(function (ele) { return ele.IdCalendarEvent == idevent });

                var title = event[0].Title;
                var status = event[0].IdEventStatus;
                var description = event[0].Description;
                var idlead = event[0].IdLead;
                var isprivate = event[0].IsPrivate;
                var allowUpdate = event[0].AllowUpdate;
                var isallday = event[0].IsAllDay;
                var date = event[0].StartDate.split(" ")[0];
                var starttime = calendarManager.formatTime(event[0].StartDate);
                var endtime = calendarManager.formatTime(event[0].EndDate);
                var leadname = event[0].LeadName;

                var loadLeadData = $.proxy(this.loadLeadData, this);

                var modalOptions = {
                    "title": "Edit/Delete Event",
                    "eventTitle": title,
                    "description": description,
                    "date": date,
                    "idLead": idlead,
                    "isPrivate": isprivate,
                    "startTime": starttime,
                    "endTime": endtime,
                    "status": status,
                    "isallday": isallday,
                    "allowUpdate": allowUpdate == "N" ? false : true,
                    "idevent": idevent,
                    "leadName": leadname
                };

                var modal = calendarManager.editEvent(event, modalOptions, loadLeadData);
            },

            addDeal: function () {
                //let's add lead - no need to load all the leads
                dealManager.addDeal({ idlead: api.getViewCache("idLead"), leadName: api.getViewCache("leadContext").Name });
            },
            navigateToDealDetails: function (e) {
                var id = $(e.currentTarget).data("id");
                UIManager.navigateTo("DealDetail", { id: id }, true);
            },
            showLeadDeals: function () {

                var startDate = getTodayDate("yyyy-mm-dd");
                //I dont think we need the different columns on the lead page...
                var columns = [
                    { "data": "DisplayAddress" },
                    { "data": "ClosingDate" },
                    { "data": "ContractPrice" },
                    { "data": "IdDealStatus" },
                    { "data": "IdDeal", "width": "70px" }
                ];               

                var columnsDefs =  [
                     { "orderable": false, "targets": [4] },
                     { "className": "center", "targets": [4] }
                ];

                var oTable = this.$("#leadDeals table").DataTable({
                    "autoWidth": false,
                    "lengthChange": false,
                    "language": {
                        "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                        "emptyTable": "<span> No records found ...</span>"
                    },
                    "pagingType": "full_numbers",
                    "dom": "t<\"table-footer\"ip>",
                    "ajax": function (data, callback) {
                        api.getLeadDeals({IdLead:api.getViewCache("idLead")}, function (result) {
                            if (result.Status) {
                                callback({ "data": result.Data.deals });
                            }
                        });
                    },
                    "columns": columns,
                    "columnDefs": columnsDefs,
                    "rowCallback": function (nRow, aData) {
                        $('td:eq(0)', nRow).html("<a href='/ListingDetail/"+ aData.IdListing +  "' target='_blank'>" + aData.DisplayAddress + "</a>");
                        $('td:eq(1)', nRow).html(getShortDateString(new Date(aData.ClosingDate)));
                        $('td:eq(2)', nRow).html(formatMoney(aData.ContractPrice, 0, "", ",", "$")); //format with no decimal digits
                        $('td:eq(3)', nRow).html(getKeyByValue(api.getDealStatus(), aData.IdDealStatus));
                        var actionhtml = "<button class='tip btn btn-blue btn-deal-detail' title='Details' data-id='" + aData.IdDeal + "'><i class='icon-book'></i></button>";
                        $('td:eq(4)', nRow).html(actionhtml);
                        $(nRow).find(".tip").tooltip("destroy").tooltip();
                    },
                    "footerCallback": function (thead, data, start, end, display) {
                        $(".js-deal-count").html(display.length);
                    }
                });
            },

            displayWorkflow: function (e) {
                // Initialize new window before ajax in order to fix the bug "window.open(...) is null" in firefox
                var id = $(e.currentTarget).closest("a").data("id");
                window.open('/ViewDripMarketingWorkflow.aspx?idcampaign=' + id, 'WorkflowChart', "width=550, height=750, scrollbars=yes");
            }

        });
    });