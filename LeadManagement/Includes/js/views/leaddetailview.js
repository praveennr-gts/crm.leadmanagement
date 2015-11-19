define(["mustache", "uimanager", "addonmanager", "api", "modals/workflow-manager", "modals/filter-listings", "modals/xcelerateconnect-manager", "mobile", "config", "modals/lead-chart", "modals/calendar-manager", "modals/deal-manager", "modals/contact-manager", "modals/upload-protected-manager", "backbone"],
    function (Mustache, UIManager, AddonManager, api, workflowManager, filter, xcelerateConnect, mobile, config, leadchart, calendarManager, dealManager, contactManager, protectedUpload) {
        return Backbone.View.extend({
            el: "#mainContentView",

            initialize: function (options) {

                var me = this;
                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    api.setViewCache("contactContext", null);
                    api.setViewCache("leadContext", null);
                    api.setViewCache("idLead", options.id);
                    api.setViewCache("loaded", false);
                    api.setViewCache("isMobile", options.isMobile);
                    me.render(options);
                });
            },

            render: function (options) {
                if (options.isMobile) {
                    this.renderMobile(options);
                }
                else {
                    this.renderBrowser(options);
                }
                api.getViewCache("addon").init();
                return this;
            },

            renderBrowser: function (options) {

                var adminMode = (options.UserDetail.UserType == "Broker");
                var enableXcelerateConnect = options.enableXcelerateConnect && !adminMode;

                this.$el.html(UIManager.getTemplate({ template: "leaddetail", data: $.extend({}, options, { enableXcelerateConnect: enableXcelerateConnect, AdminMode: adminMode }) }));

                api.getViewCache("addon").init();
                UIManager.formatView(this);
                this.loadLeadData();

                //                loadLeadData = $.proxy(this.loadLeadData, this);
                //                $("body").on("loadLeadData.addon", loadLeadData);

                //                if (config.enableLeadDocuments) {
                //                    $("body").on("mouseover", ".doc", function () {
                //                        $(this).find(".download").show();
                //                    }).on("mouseout", ".doc", function () {
                //                        $(this).find(".download").hide();
                //                    }).on("click", ".doc", function () {
                //                        var idlistingfile = $(this).data("id");
                //                        var passwordProtected = $(this).data("protected");
                //                        api.getViewCache("file").getFile(idlistingfile, passwordProtected);
                //                    });

                //                    $("body").on("click", ".btn-addDoc", function () {
                //                        api.getViewCache("file").showFileUpload();
                //                    });

                //                    $("body").on("click", ".deletemode", function () {

                //                        if ($(this).find("i").hasClass("icon-trash")) {
                //                            $(this).find("i").removeClass("icon-trash").addClass("icon-remove");
                //                            $.each($(".delete"), function (ind, ele) {
                //                                $(ele).show();
                //                            });

                //                        } else {
                //                            $(this).find("i").removeClass("icon-remove").addClass("icon-trash");
                //                            $.each($("body").find(".delete"), function (ind, ele) {
                //                                $(ele).hide();
                //                            });
                //                        }
                //                    });
                //                    $("body").on("click", ".delete", function () {
                //                        var idlistingfile = $(this).data("id");
                //                        api.getViewCache("file").deleteFile(idlistingfile, $(this).parent());

                //                    });
                //                    $("body").on("refresh.protectedUpload", function (e) {
                //                        api.getViewCache("file").getFiles();
                //                    });
                //                }



            },

            renderMobile: function (options) {
                this.$el.html(UIManager.getTemplate({ template: "leaddetail", data: options }));
                //if (options.UserDetail.UserType == "Agent") $("#btn_delete").hide();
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
                "click #toolBar #btn_edit": "editLeadContact",
                "click #toolBar .activity": "processActivity",
                "click .navLink": "onNavLink",
                "click #btn_call": "makeCall",
                "click #btn_delete": "deleteLead",
                "click .listing-picker": "showListingPicker",
                "click #showall": "toggleShowAll",
                "click .btn-campaign-detail": "navigateToCampaignDetail",
                "click .btn-campaignemail-detail": "getCampaignEmailById",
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
                "click #btn_associateListings": "associateListings"
            },
            getCampaignEmailById: function (e) {

                var idCampaignEmail = $(e.currentTarget).data("id");
                var modal = UIManager.loadModal('modal-campaign-email', {}, {});
                document.getElementById('previewer').contentWindow.document.body.innerHTML = "";
                modal.modal("show");
                $("#preview-loader").html("");
                api.getCampaignEmailById({ IdCampaignEmail: idCampaignEmail, IdContact: api.getViewCache("contactContext").IdContact },

                    function (response) {

                        if (response.Status) {
                            document.getElementById('previewer').contentWindow.document.body.innerHTML = response.Data.body;

                        } else {
                            $("#preview-loader").html("<h3 style='color:red'>Error retrieving email details.</h3>");
                        }

                    }, $("#preview-loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
            },
            associateListings: function () {
                api.getViewCache("addon").addLeadListingAssociation();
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
                    arrCampaignNameParts.push(displayFilters.location);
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
                if (!this.filter) this.filter = new filter("Filter Listings", {}, $("#spinner_filter"), $("<i class='icon-spinner icon-spin'></i>"));
                this.filter.showModal($.proxy(this.filterCallback, this), {});
            },
            addDripCampaign: function () {
                var loadLeadData = $.proxy(this.loadLeadData, this);
                if (!this.myWofkflowManager) this.myWofkflowManager = new workflowManager({ idlead: api.getViewCache("idLead"),
                    type: 50,
                    dripCampaigns: api.getViewCache("leadContext").DripMarketingCampaigns
                });
                this.myWofkflowManager.addDripCampaign(loadLeadData);
            },
            
            addDripCampaign_: function () {

                var loadLeadData = $.proxy(this.loadLeadData, this);
                api.getWorkflows({}, function (response) {
                    if (response.Status) {
                        var data = response.Data.workflows;
                        var workflows = [];

                        $.each(data, function (ind, ele) {
                            var assignedWorkflow = api.getViewCache("leadContext").DripMarketingCampaigns.filter(function (campaign) {
                                return ele.IdDripMarketingWorkflow == campaign.IdDripMarketingWorkflow && campaign.Active == "Active";
                            });

                            if (!assignedWorkflow.length) {
                                workflows.push(ele);
                            }

                        });
                        var modal = UIManager.loadModal('modal-add-drip', { workflows: workflows }, {},
                            function (formData, modalComplete) {
                                var params = $.extend({}, { idlead: api.getViewCache("idLead") }, formData);
                                api.addDripMarketingCampaign(params, function (result) {
                                    modalComplete(result);
                                    if (result.Status) {
                                        loadLeadData();
                                    }
                                });
                            }, true);

                        modal.find(".form_datetime").datetimepicker({
                            format: "m/d/yyyy",
                            autoclose: true,
                            startView: "month",
                            minView: "month",
                            maxView: "month",
                            todayBtn: true,
                            minuteStep: 15,
                            startDate: getTodayDate("mm/dd/yyyy"),
                            pickerPosition: "bottom-left"
                        });

                        $(".form_datetime[name='StartDate']").datetimepicker("setDate", new Date());
                        $(".form_datetime[name='EndDate']").datetimepicker("setDate", new Date());

                        modal.find(".uniform").uniform();

                        modal.find("#dripMarketingConfig").hide();
                        var setEndDate = function (startDate, duration) {
                            var endDate = new Date(startDate);
                            var minDate = new Date();
                            endDate.setDate(endDate.getDate() + duration);
                            minDate.setDate(minDate.getDate() + duration);
                            $(".form_datetime[name='EndDate']").datetimepicker("setDate", endDate);
                            $(".form_datetime[name='EndDate']").datetimepicker("setStartDate", minDate);
                        };
                        var setStartDate = function (endDate, duration) {
                            var startDate = new Date(endDate);
                            startDate.setDate(startDate.getDate() - duration);
                            $(".form_datetime[name='StartDate']").datetimepicker("setDate", new Date(startDate));
                        };
                        if (!modal.loaded) {

                            modal.on("change", "#dripMarketingWorkflow", function (e) {
                                $(".form_datetime[name='StartDate']").datetimepicker("setDate", new Date());
                                var id = $("#dripMarketingWorkflow").val();
                                if (id == "") {
                                    api.setViewCache("duration", 0);
                                    $(".form_datetime[name='StartDate']").datetimepicker("setDate", new Date());
                                    setEndDate($(".form_datetime[name='StartDate']").val(), 0);
                                    modal.find("#dripMarketingConfig").hide();
                                } else {
                                    modal.find("#dripMarketingConfig").show();

                                    var wData = workflows.filter(function (w) { return w.IdDripMarketingWorkflow == id; });
                                    if (wData.length > 0) {
                                        console.log(wData[0]);
                                        api.setViewCache("duration", wData[0].Duration);
                                        setEndDate($(".form_datetime[name='StartDate']").val(), wData[0].Duration);
                                    }
                                }
                                console.log(api.getViewCache("duration"));
                            });
                            modal.on("change", ".form_datetime[name='StartDate']", function (e) {
                                console.log(api.getViewCache("duration"));
                                setEndDate($(".form_datetime[name='StartDate']").val(), api.getViewCache("duration"));
                            });
                            modal.on("change", ".form_datetime[name='EndDate']", function (e) {
                                console.log(api.getViewCache("duration"));
                                setStartDate($(".form_datetime[name='EndDate']").val(), api.getViewCache("duration"));
                            });
                            modal.modal("show");
                        }
                    }
                });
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
                contactManager.showEditContactEditor($(e.currentTarget).data("id"), callback);

            },
            editLeadContact: function () {
                var loadLeadData = $.proxy(this.loadLeadData, this);
                var callback = function () {
                    $("#extraInfo").hide();
                    loadLeadData();
                };
                var adminMode = (api.getUserType() == "Broker");
                contactManager.showEditLeadEditor(api.getViewCache("leadContext").IdLead, adminMode, config.enableGTS, callback);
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
                                                    comments: ""
                                                });

                    }
                    view.wizardDripEmail.showWizard({ callback: loadLeadData }, $("#btn_drip > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
                });
            },

            navigateToCampaignDetail: function (e) {
                var idCampaign = $(e.currentTarget).data("id");
                UIManager.navigateTo("CampaignDetail", { id: idCampaign });
            },

            navigageToContactDetail: function (e) {
                var idContact = $(e.currentTarget).data("id");
                UIManager.navigateTo("ContactDetail", { id: idContact });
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
                var modal = UIManager.loadModal('modal-delete-lead', { "title": "Delete Lead", idcontact: api.getViewCache("leadContext").IdContact }, {},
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
            },

            loadLeadData: function () {
                var idLead = api.getViewCache("idLead");
                var displayCampaingsFilters = $.proxy(this.displayCampaingsFilters, this);
                api.getLeadDetail(idLead, function (responsedata) {
                    if (responsedata.Status) {
                        var result = responsedata.Data.lead;

                        result.DisplayFlag = [];
                        if (result.Flag) {
                            var arrFlags = result.Flag.split(",").filter(function (t) {
                                return t != "";
                            });

                            var allFlags = api.getLeadFlag();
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

                        }
                        api.getContact({ idcontact: result.IdContact }, function (response) {
                            if (response.Status) {
                                var data = response.Data.contact;
                                //we keep the original data for lookup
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
                                    result.LeadStatus = getKeyByValue(api.getLeadStatus(), result.LeadStatus);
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

                                        //ele.SerializedFilters = JSON.parse(ele.SerializedFilters);
                                        ele.Active = (ele.Active=='Y') ? 'Active' : 'Inactive';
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

                                    result.EmailPreference = (result.IdEmailPreference == -1) ? true : false;
                                    result.displayName = function () {
                                        return function (val, render) {
                                            return render(val) ? render(val) : "[no name]";
                                        };
                                    };
                                    var leadhtml = UIManager.getTemplate({ path: "misc/", template: "lead", data: $.extend(result, { enableGTS: config.enableGTS, enableDripCampaign: config.enableDripCampaign }) });

                                    $("#dataLead").html(leadhtml).find(".tip").tooltip();
                                    displayCampaingsFilters();
                                    if (config.enableLeadDocuments) {
                                        var file = new protectedUpload({ IdSource: api.getViewCache("idLead"), IdFileType: FileTypeEnum.LEAD, "displayFilesEle": $("#dataLead").find("#Docs"), enableDelete: true });
                                        api.setViewCache("file", file);
                                        api.getViewCache("file").getFiles();
                                    }

                                    /* draw lead activity chart */
                                    var leadChart = new leadchart(result, "#leadChart");
                                    leadChart.drawChart();

                                    $(".iButton-icons").iButton({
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
                                    $("#leadCampaigns table").find(".tip").tooltip("destroy").tooltip();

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
                    for (var key in displayFilters) {
                        if (displayFilters[key] !== "" && displayFilters[key] !== "$0" && displayFilters[key] !== "$Max" && displayFilters[key] !== "0+") {
                            ele += " <span class='label label-blue'>" + ((key == "datasourcetype") ? "LISTINGS" : key.toUpperCase()) + ":" + displayFilters[key] + "</span> ";
                        }
                    }

                    $(row).find(".display-filters").append(ele);
                });
            },
            /*processLead: function () {
            var name = api.getViewCache("leadContext").Name;
            var email = api.getViewCache("leadContext").Email;
            var phone = api.getViewCache("leadContext").Phone;
            var lastActive = api.getViewCache("leadContext").LastActive;
            var leadStatus = getValueByKey(api.getLeadStatus(), api.getViewCache("leadContext").LeadStatus);
            var leadType = getValueByKey(api.getLeadType(), api.getViewCache("leadContext").LeadType);

            loadLeadData = $.proxy(this.loadLeadData, this);
            var modal = UIManager.loadModal(
            'modal-lead',
            { "title": "Edit Details","leadMode":true, "leadstatus": api.getLeadStatus(), "leadtype": api.getLeadType(), showAgents: null },
            { idagent: "", "Name": name, "Email": email, "Phone": phone, "Comments": "", "LastActive": lastActive, "LeadStatus": leadStatus, "LeadType": leadType },
            function (formData, modalComplete) {
            
            api.updateLead(api.getViewCache("idLead"), formData, function (result) {
            modalComplete(result);
            loadLeadData();
            });
            },
            true
            );
            modal.modal("show");
            },*/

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
                var activitytype = $(e.currentTarget).closest(".activity").data("type");
                var idLead = api.getViewCache("idLead");
                var idAgent = api.getViewCache("leadContext").IdAgent;
                loadLeadData = $.proxy(this.loadLeadData, this);

                switch (activitytype) {
                    case ActivityTypeEnum.REASSIGNLEAD:
                        api.getAgents(function (result) {
                            modal = UIManager.loadModal('modal-reassign',
                            { "title": "Reassign Leads", "agents": result, adminMode: (api.getUserType() == "Broker") },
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
                    "leadName": api.getViewCache("leadContext").Name
                };

                var modal = calendarManager.editEvent(event, modalOptions, loadLeadData);
            },

            addDeal: function () {
                //let's add lead - no need to load all the leads
                dealManager.addDeal({ idlead: api.getViewCache("idLead"), leadName: api.getViewCache("leadContext").Name });
            },

            displayWorkflow: function (e) {
                // Initialize new window before ajax in order to fix the bug "window.open(...) is null" in firefox
                var id = $(e.currentTarget).closest("a").data("id");
                window.open('/ViewDripMarketingWorkflow.aspx?idcampaign=' + id, 'WorkflowChart', "width=550, height=750, scrollbars=yes");
            }

        });
    });