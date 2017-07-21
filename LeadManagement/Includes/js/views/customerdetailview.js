define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/workflow-manager", "modals/lead-chart", "modals/drip-email-new", "modals/upload-protected-manager", "modals/calendar-manager", "modals/contact-manager", "backbone", "ckeditor-jquery"],
    function (Mustache, UIManager, AddonManager, api, mobile, config, workflowManager, leadchart, dripEmail, protectedUpload, calendarManager, contactManager) {
        return Backbone.View.extend({
            el: "#mainContentView",

            initialize: function (options) {
                var me = this;
                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    api.setViewCache("contactContext", null);
                    api.setViewCache("leadContext", null);

                    if (options.id.indexOf("-vendor") > 0) {
                        api.setViewCache("type", "Vendor");
                        api.setViewCache("idLead", options.id.split("-vendor")[0]);
                    } else {
                        api.setViewCache("type", "Customer");
                        api.setViewCache("idLead", options.id);
                    }

                    api.setViewCache("colorArr", [
                        { Key: "Contract Received", Value: "#E8EEF1" },
                        { Key: "Beta Site Delivered", Value: "#6BAED6" },
                        { Key: "Site Implementation Deliverables Received", Value: "#5198CB" },
                        { Key: "Soft Launch Delivered", Value: "#A1D99B" },
                        { Key: "Site Launched", Value: "#4da944" },
                        { Key: "Site Launched (Responsive)", Value: "#2e7d18" },
                        { Key: "Xcelerate Launched", Value: "#1CD044" }]);

                    me.render(options);
                });
            },

            render: function (options) {

                var callback = $.proxy(function (allowSiteSetup) {
                    if (api.getViewCache("type") == "Customer") {
                        this.$el.html(UIManager.getTemplate({ template: "customerdetail", data: $.extend({}, options, { allowSiteSetup: allowSiteSetup }) }));

                    } else {
                        this.$el.html(UIManager.getTemplate({ template: "vendordetail", data: $.extend({}, options) }));
                    }

                    UIManager.formatView(this);
                    this.showLaunchStatus();

                    api.getCustomerDocumentTypes({}, function (data) {

                        var file = new protectedUpload({
                            IdSource: api.getViewCache("idLead"),
                            IdFileType: FileTypeEnum.LEAD,
                            displayFilesEle: $("#Docs"),
                            colNum: 4,
                            documentTypes: data,
                            enableDelete: true,
                            enableUpdate: true
                        });
                        api.setViewCache("file", file);
                        api.getViewCache("file").getFiles();

                    });

                    this.loadLeadData();
                }, this);

                api.allowSiteSetup(api.getViewCache("idLead"), function (response) {
                    if (response.Status) {
                        callback(response.Data.allowSiteSetup);
                    }
                });


                $("body").on("mouseover", ".doc", function () {
                    $(this).find(".download").show();
                    $(this).find(".update").show();
                }).on("mouseout", ".doc", function () {
                    $(this).find(".download").hide();
                    $(this).find(".update").hide();
                })

                $("body").on("click", ".download", function () {
                    var docinfo = $(this).closest(".doc");
                    var idlistingfile = docinfo.data("id");
                    var passwordProtected = docinfo.data("protected");
                    api.getViewCache("file").getFile(idlistingfile, passwordProtected);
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
                $("body").on("click", ".update", function () {
                    var idlistingfile = $(this).data("id");
                    var idDocumentType = $(this).data("type");
                    api.getViewCache("file").updateFile(idlistingfile, idDocumentType, $(this).parent());

                });
                $("body").on("refresh.protectedUpload", function (e) {
                    api.getViewCache("file").getFiles();
                });
                //upload, add, delete files - event handlers for filemanager
                return this;
            },

            events: {
                "click #toolBar #btn_edit": "editLeadContact",
                "click #toolBar #btn_info": "setCustomerInfo",
                "click #toolBar .activity": "processActivity",
                "click #toolBar #btn_managebilling": "manageBilling",
                "click .navLink": "onNavLink",
                "click #btn_addContact": "addToContacts",
                "click #btn_call": "makeCall",
                "click #btn_delete": "deleteLead",
                "click .listing-picker": "showListingPicker",
                "click #showall": "toggleShowAll",
                "click .btn_detailCampaign": "navigateToCampaignDetail",
                "click #btn_drip": "dripEmailWizzard",
                "click #btn_toCustomer": "convertToCustomer",
                "click .extra-info": "navigageToContactDetail",
                "click #btn_addEvent": "addEvent",
                "click .edit-event": "editEvent",
                "click .toContactDetail": "editChildContact",
                "click #btn_add_contact": "addContact",
                "click .js-edit-chart": "updateLaunchStatus",
                "click .js-update-status": "updateStatus",
                "click .js-cancel-update": "cancelUpdatingStatus",
                "click #btn_betasitesetup": "setupBetaSite",
                "click #btn_change_status": "changeStatus",
                "click #btn_survey": "makeSurveyCall",
                "click .btn-campaignemail-detail": "getCampaignEmailById",
                "click #btn_drip_campaign": "addDripCampaign"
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
                            startDate: getTodayDate("yyyy-mm-dd"),
                            pickerPosition: "bottom-left"
                        });

                        $(".form_datetime[name='StartDate']").datetimepicker("setDate", new Date());
                        modal.find(".uniform").uniform();

                        modal.find("#dripMarketingConfig").hide();
                        var setEndDate = function (startDate, duration) {
                            var endDate = new Date(startDate);
                            endDate.setDate(endDate.getDate() + duration);
                            modal.find("[name=EndDate]").val(getShortDateString(endDate, "mm/dd/yyyy", true));
                        };
                        if (!modal.loaded) {

                            modal.on("change", "#dripMarketingWorkflow", function (e) {
                                var id = $("#dripMarketingWorkflow").val();
                                if (id == "") {
                                    modal.find("#dripMarketingConfig").hide();
                                    modal.find("[name=EndDate]").val("");
                                } else {
                                    modal.find("#dripMarketingConfig").show();
                                    var wData = workflows.filter(function (w) { return w.IdDripMarketingWorkflow == id });
                                    if (wData.length > 0) {
                                        api.setViewCache("duration", wData[0].Duration);
                                        setEndDate($(".form_datetime[name='StartDate']").val(), wData[0].Duration);
                                    }
                                }
                            });
                            modal.on("change", ".form_datetime[name='StartDate']", function (e) {
                                setEndDate($(".form_datetime[name='StartDate']").val(), api.getViewCache("duration"));
                            });
                            modal.modal("show");
                        }
                    }
                });
            },
            getCampaignEmailById: function (e) {

                var idCampaignEmail = $(e.currentTarget).data("id");
                var modal = UIManager.loadModal('modal-campaign-email', {}, {});
                modal.find("#previewer").html("");
                modal.modal("show");
                api.getCampaignEmailById({ IdCampaignEmail: idCampaignEmail, IdContact: api.getViewCache("contactContext").IdContact },
                    function (response) {

                        if (response.Status) {
                            document.getElementById('previewer').contentWindow.document.body.innerHTML = response.Data.body;

                        } else {
                            $("#preview-loader").html("<h3 style='color:red'>Error retrieving email details.</h3>");
                        }

                    }, $("#preview-loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
            },
            makeSurveyCall: function () {
                var lead = api.getViewCache("leadContext");


                var questionnaire = [
              { isMultiple: true,
                  type: "All",
                  name: "RatingOverall",
                  question: "Overall, how satisfied or dissatisfied are you with Gabriels Technology Solutions?",
                  answers: [{ key: "Very satisfied", value: "5" },
                        { key: "Somewhat satisfied", value: "4" },
                        { key: "Neither satisfied nor dissatisfied", value: "3" },
                        { key: "Somewhat dissatisfied ", value: "2" },
                        { key: "Very dissatisfied", value: "1"}]
              },
                 { isMultiple: true,
                     name: "RatingAffinity",
                     type: "Affinity",
                     question: "How would you rate the Affinity Website Platform?",
                     answers: [{ key: "Excellent ", value: "5" },
                        { key: "Very Good ", value: "4" },
                        { key: "Good", value: "3" },
                        { key: "Fair", value: "2" },
                        { key: "Poor", value: "1"}]
                 },
                 { isMultiple: false,
                     type: "Affinity",
                     name: "CommentsAffinity",
                     question: "What specifically can we do to improve your rating?"
                 },
                { isMultiple: true,
                    name: "RatingXcelerate",
                    type: "Xcelerate",
                    question: "How would you rate the Xcelerate CRM Website Platform?",
                    answers: [{ key: "Excellent ", value: "5" },
                        { key: "Very Good ", value: "4" },
                        { key: "Good", value: "3" },
                        { key: "Fair", value: "2" },
                        { key: "Poor", value: "1"}]
                },
                 { isMultiple: false,
                     type: "Xcelerate",
                     name: "CommentsXcelerate",
                     question: "What specifically can we do to improve your rating?"
                 },
                 { isMultiple: true,
                     type: "All",
                     name: "RatingCustomerService",
                     question: "How would you rate your Customer Service Experience?",
                     answers: [{ key: "Excellent ", value: "5" },
                        { key: "Very Good ", value: "4" },
                        { key: "Good", value: "3" },
                        { key: "Fair", value: "2" },
                        { key: "Poor", value: "1"}]
                 },
                 { isMultiple: false,
                     type: "All",
                     name: "CommentsCustomerService",
                     question: "What specifically can we do to improve your rating?"
                 },
                { isMultiple: false,
                    type: "All",
                    name: "CommentsOverall",
                    question: " Do you have any other comments, questions, or concerns?"
                }
            ];

                questionnaire = questionnaire.filter(function (q) {
                    var flag = "";
                    if (lead.Flag.indexOf(",Xcelerate CRM,") > -1 &&
                    lead.Flag.indexOf(",Affinity Platform,") > -1) {
                        return true;
                    } else {
                        if (lead.Flag.indexOf(",Xcelerate CRM,") > -1) {
                            return q.type == "Xcelerate" || q.type == "All";
                        } else if (lead.Flag.indexOf(",Affinity Platform,") > -1) {
                            return q.type == "Affinity" || q.type == "All";
                        } else {
                            return q.type == "All";
                        }

                    }
                });

                var modal = UIManager.loadModal(
            'modal-survey',
            { "title": "Customer Expirience Survey", "questionnaire": questionnaire, Xcelerate: lead.Flag.indexOf(",Xcelerate CRM,") > -1, Affinity: lead.Flag.indexOf(",Affinity Platform,") > -1 },
            {
                "RatingOverall": "",
                "RatingAffinity": "",
                "CommentsAffinity": "",
                "RatingXcelerate": "",
                "CommentsXcelerate": "",
                "RatingCustomerService": "",
                "CommentsCustomerService": "",
                "CommentsOverall": ""

            },
            function (formData, modalComplete) {
                var survey = [];
                for (p in formData) {
                    var question = questionnaire.filter(function (q) {
                        return q.name == p;
                    });
                    if (question.length > 0) {
                        //"<h6>" + question[0].question + "</h6>";
                        if (question[0].isMultiple) {
                            var answer = question[0].answers.filter(function (a) {
                                return a.value == formData[p];
                            });
                            if (answer.length > 0) {
                                survey.push("<h5>" + question[0].question + "</h5>" + "<p>" + answer[0].key + "</p>");
                            } else {
                                survey.push("<h5>" + question[0].question + "</h5>" + "<p>N/A</p>");
                            }
                        } else {
                            survey.push("<h5>" + question[0].question + "</h5>" + "<p>" + formData[p] + "</p>");
                        }
                    }
                }

                var params = $.extend({ idlead: api.getViewCache("idLead"), idcontact: api.getViewCache("leadContext").IdContact, surveyResponse: survey.join("") }, formData);

                console.log(params);
                api.saveCustomerAccountHealthSurvey(params, function (response) {
                    modalComplete(response);
                    if (response.Status) {
                        //loadLeadData();//will we have some sort of UI for account health - if so, we can reload the lead data
                    }
                });

            });
                if (!modal.loaded) {

                }
                modal.find(".uniform").uniform();
                modal.modal("show");
            },
            changeStatus: function () {
                var lead = api.getViewCache("leadContext");
                var leadstatus = "";
                if (lead.LeadStatus) {
                    leadstatus = getValueByKey(api.getLeadStatus(2), lead.LeadStatus);
                }
                console.log(leadstatus);
                var loadLeadData = $.proxy(this.loadLeadData, this);
                var modal = UIManager.loadModal(
            'modal-change-status',
            { "title": "Change Customer Status",
                leadstatus: api.getLeadStatus(2)
            },
            { "Reason": "", Competitor: "", Comments: "", LeadStatus: leadstatus },
            function (formData, modalComplete) {
                var params = $.extend({}, formData);
                api.updateLeadStatus(api.getViewCache("idLead"), params, function (response) {
                    modalComplete(response);
                    if (response.Status) {
                        loadLeadData();
                    }
                });

            });
                modal.find(".more-details").hide();
                modal.modal("show");


            },
            setupBetaSite: function () {
                //ask question site setup status
                api.getCustomerInfo({ idlead: api.getViewCache("idLead"), forcerefresh: true }, function (info) {
                    console.log(info);
                    var pipelineGroups = [{ Key: "SIR", Value: 1 },
                                        { Key: "RENO CMS", Value: 2 },
                                        { Key: "CIRE", Value: 3 },
                                        { Key: "Brokers", Value: 5 },
                                        { Key: "RENO CMS G3", Value: 6 }
                                    ];


                    var siteName = info["SiteName"] || "";
                    var idWebsite = info["IdWebsite"] || 0;
                    var idAccountGroup = info["IdAccountGroup"] || 0;
                    var adminGroupId = info["AdminGroupId"] || 0;
                    var pipelineGroup = getKeyByValue(pipelineGroups, adminGroupId) || "";
                    var adminToolUrl = info["AdminSiteUrl"] || "";
                    var siteUrl = info["BetaSiteUrl"] || "";
                    var adminSiteUrl = info["AdminSiteUrl"] || "";

                    var step1completed = false;
                    var step2completed = false;
                    var step3completed = false;
                    var step4completed = false;

                    var status = info["BetaSiteStatus"] || 0;

                    switch (status) {
                        case 1:
                            {
                                step1completed = true;
                                break;
                            }
                        case 2:
                            {
                                step1completed = true;
                                step2completed = true;
                                break;
                            }
                        case 3:
                            {
                                step1completed = true;
                                step2completed = true;
                                step3completed = true;
                                break;
                            }
                        case 4:
                            {
                                step1completed = true;
                                step2completed = true;
                                step3completed = true;
                                step4completed = true;
                                break;
                            }
                        default:
                            {
                                step1completed = false;
                                step2completed = false;
                                step3completed = false;
                                step4completed = false;
                                break;
                            }
                    }
                    var steps = [];
                    var step1 = { completed: step1completed,
                        name: "Step1 - Generate Website Id",
                        showPipelineGroups: (step1completed ? false : true),
                        pipelineGroups: pipelineGroups,
                        step: "step1",
                        params: [{ name: "IdWebsite", value: idWebsite },
                            { name: "SiteName", value: siteName },
                            { name: "IdAccountGroup", value: idAccountGroup },
                            { name: "PipelineGroup", value: pipelineGroup },
                            { name: "AdminGroupId", value: adminGroupId}]

                    };
                    steps.push(step1);

                    var step2 = { completed: step2completed,
                        name: "Step2 - Configure Admin Website",
                        showPipelineGroups: false,
                        pipelineGroups: null,
                        step: "step2",
                        params: [{ name: "AdminSiteUrl", value: adminSiteUrl }, { name: "WebsiteUrl", value: siteUrl}]

                    };
                    steps.push(step2);

                    var step3 = { completed: step3completed,
                        name: "Step3 - Finalize Beta Site System Setup",
                        showPipelineGroups: false,
                        pipelineGroups: null,
                        step: "step3",
                        params: []

                    };
                    steps.push(step3);

                    var step4 = { completed: step4completed,
                        name: "Step4 - Finalize Beta Site CMS Setup",
                        showPipelineGroups: false,
                        pipelineGroups: null,
                        step: "step4",
                        params: []

                    };
                    steps.push(step4);

                    var modal = UIManager.loadModal('modal-site-setup', { steps: steps }, {}, null, true);
                    if (!modal.loaded) {
                        modal.on("click", ".btn-step", function (e) {
                            var oButton = $(e.currentTarget);
                            var step = oButton.data("step");
                            switch (step) {
                                case "step1":
                                    {
                                        if ($("#pipelinegroup").val() == "") return;
                                        var namep = (api.getViewCache("leadContext").Name).split(" ");
                                        $.each(namep, function (ind, ele) {
                                            if (ele.toLowerCase() == "sir")
                                                ele = "Sotheby's International Realty";
                                            if (ele.toLowerCase() == "cire")
                                                ele = "‎";

                                        });

                                        var data = {
                                            idlead: api.getViewCache("idLead"),
                                            siteName: namep.join(' ').replace(/[^\w\s]/g, ''), //leave space for site names - e.g. List Sothebys International Realty
                                            pipelineGroup: $("#pipelinegroup").val()
                                        };
                                        ///TODO: add waiting icon...
                                        api.generateIdWebsite(data, function (response) {
                                            console.log(response);
                                            if (response.Status) {
                                                oButton.removeClass("btn-green").addClass("btn-gray").prop("disabled", "disabled");
                                                oButton.find("i").addClass("icon-check").removeClass("icon-check-empty");
                                                $("#uniform-pipelinegroup").hide();
                                                $.each(response.Data, function (i, param) {
                                                    $("#step1-params").append('<label><span><i class="icon-check"></i></span></label> ' + param.name + " : " + param.value + "<br/>");
                                                    if (param.name == "IdWebsite") idWebsite = param.value;
                                                    if (param.name == "IdAccountGroup") idAccountGroup = param.value;
                                                    if (param.name == "PipelineGroup") pipelineGroup = param.value;
                                                    if (param.name == "AdminGroupId") adminGroupId = param.value;
                                                    if (param.name == "SiteName") siteName = param.value;
                                                });

                                                $("#step2").find("button").addClass("btn-green").removeClass("btn-gray").prop("disabled", "");
                                            } else {

                                            }
                                        }, $("#step1_loading"), $("<i class='icon-spinner icon-spin'></i>"));
                                        break;
                                    }
                                case "step2":
                                    {
                                        var siteUrlParts = (api.getViewCache("leadContext").Name).split(" ");
                                        var urlParts = siteUrlParts.filter(function (ele) {
                                            return ele.toLowerCase() != "sir" || ele.toLowerCase() != "cire";
                                        });
                                        var url = urlParts.join('').replace(/\W/g, '').toLowerCase();
                                        siteUrl = url + ".beta.gabriels.net";
                                        if (pipelineGroup == "SIR") {
                                            //All SIR clients
                                            adminToolUrl = "sirdms-admin.gabriels.net";
                                        } else {
                                            adminToolUrl = api.getViewCache("leadContext").Name.replace(/\W/g, '') + ".realestate-admin.gabriels.net";
                                        }


                                        var params = {
                                            "IdWebsite": idWebsite,
                                            "IdAccountGroup": idAccountGroup,
                                            "SiteName": siteName,
                                            "SiteUrl": siteUrl,
                                            "idlead": api.getViewCache("idLead"),
                                            "AdminGroupId": adminGroupId,
                                            "AdminToolUrl": adminToolUrl
                                        };
                                        ///TODO: add waiting icon...
                                        api.configureAdminSetup(params, function (response) {
                                            console.log(response);
                                            if (response.Status) {
                                                oButton.removeClass("btn-green").addClass("btn-gray").prop("disabled", "disabled");
                                                oButton.find("i").addClass("icon-check").removeClass("icon-check-empty");
                                                $.each(response.Data, function (i, param) {
                                                    if (param.name == "AdminToolUrl") {
                                                        adminToolUrl = param.value;
                                                    }
                                                    if (param.name == "BetaSiteUrl") {
                                                        siteUrl = param.value;
                                                    }
                                                    $("#step2-params").append('<label><span><i class="icon-check"></i></span></label>' + param.name + " : " + param.value + "<br/>");
                                                });
                                                $("#step3").find("button").addClass("btn-green").removeClass("btn-gray").prop("disabled", "");
                                            } else {

                                            }
                                        }, $("#step2_loading"), $("<i class='icon-spinner icon-spin'></i>"));
                                        break;
                                    }
                                case "step3":
                                    {
                                        var prefix = "";
                                        if (pipelineGroup == "SIR" || pipelineGroup == "CIRE") {
                                            prefix = pipelineGroup;
                                        } else {
                                            prefix = "Broker";
                                        }
                                        var siteNameParts = (api.getViewCache("leadContext").Name).split(" ");
                                        var nameParts = siteNameParts.filter(function (ele) {
                                            return ele.toLowerCase() != "sir" && ele.toLowerCase() != "cire";
                                        });
                                        var systemSiteName = nameParts.join(" ");
                                        systemSiteName = systemSiteName.toProperCase();
                                        systemSiteName = systemSiteName.replace(/\W/g, '');
                                        systemSiteName = prefix + "_" + systemSiteName;

                                        var paramData = {
                                            "siteUrl": siteUrl,
                                            "siteName": systemSiteName,
                                            "idlead": api.getViewCache("idLead"),
                                            "adminToolUrl": pipelineGroup == "SIR" ? "" : adminToolUrl
                                        };
                                        console.log(paramData);
                                        ///TODO: add waiting icon...
                                        api.completeBetaSiteSetup(paramData, function (response) {
                                            console.log(response);
                                            if (response.Status) {
                                                oButton.removeClass("btn-green").addClass("btn-gray").prop("disabled", "disabled");
                                                oButton.find("i").addClass("icon-check").removeClass("icon-check-empty");
                                                $("#step4").find("button").addClass("btn-green").removeClass("btn-gray").prop("disabled", "");
                                            } else {
                                                //todo:error...
                                            }
                                        }, $("#step3_loading"), $("<i class='icon-spinner icon-spin'></i>"));
                                        break;
                                    }
                                case "step4":
                                    {
                                        var paramData = {
                                            "siteUrl": siteUrl,
                                            "idWebsite": idWebsite,
                                            "idlead": api.getViewCache("idLead")
                                        };
                                        console.log(paramData);
                                        ///TODO: add waiting icon...
                                        api.completeBetaSiteCMSSetup(paramData, function (response) {
                                            console.log(response);
                                            if (response.Status) {
                                                oButton.removeClass("btn-green").addClass("btn-gray").prop("disabled", "disabled");
                                                oButton.find("i").addClass("icon-check").removeClass("icon-check-empty");
                                            } else {
                                                //todo:error...
                                            }
                                        }, $("#step4_loading"), $("<i class='icon-spinner icon-spin'></i>"));
                                        break;
                                    }


                            }

                        });

                        if (status + 2 <= steps.length) {
                            for (var ind = status + 1; ind < steps.length; ind++) {
                                $("#" + steps[ind].step).find("button").removeClass("btn-green").addClass("btn-gray").prop("disabled", "disabled");
                            }
                        }

                        modal.find(".uniform").uniform();
                        modal.modal("show");
                    }

                });
            },
            setCustomerInfo: function () {
                api.getCustomerInfo({ idlead: api.getViewCache("idLead"), forcerefresh: true }, function (info) {
                    var terms = [{ Value: 10, Key: "Standard 2 Yr Auto Renewal" }, { Value: 20, Key: "Standard 3 Yr Auto Renewal"}]; //api call later...
                    var types = [{ Value: 10, Key: "Affinity Home Page Template" }, { Value: 20, Key: "Custom Home Page Template (Existing Functionality)" }, { Value: 30, Key: "Semi-Custom" }, { Value: 40, Key: "Full Custom"}]; //api call later...
                    api.getBrokerAgents(function (result) {
                        var modal = UIManager.loadModal('modal-customer-info',
                            { "title": "Set Customer Info", "agents": result, terms: terms, implementationTypes: types, customerTier: [1, 2, 3, 4, 5, 6, 7] },
                            { "idAgentSales": info["IdAgentSales"],
                                "idAgentSim": info["IdAgentSim"],
                                "idAgentCsm": info["IdAgentCsm"],
                                "idContractTerm": info["IdContractTerm"], //question what is the values?
                                "idWebsite": info["IdWebsite"],
                                "ImplementationCycle": info["ImplementationCycle"],
                                "ImplementationType": info["ImplementationType"],
                                "Monthly_AdvanceAgentWebsite": info["Monthly_AdvanceAgentWebsite"],
                                "Powering_Xcelerate": info["Powering_Xcelerate"],
                                "Powering_Affinity": info["Powering_Affinity"],
                                "Implementation_Xcelerate": info["Implementation_Xcelerate"],
                                "Implementation_Affinity": info["Implementation_Affinity"],
                                "BetaSiteUrl": info["BetaSiteUrl"],
                                "ProductionLaunchUrl": info["ProductionLaunchUrl"],
                                "CustomerTier": info["CustomerTier"],
                                "EstimatedLaunchDate": info["EstimatedLaunchDate"]
                            }, function (formData, modalComplete) {
                                var params = $.extend(formData, { IdLead: api.getViewCache("idLead") });
                                api.updateCustomerInfo(formData, function (data) {
                                    modalComplete(data);
                                });
                            }, true);

                        if (!modal.loaded) {
                            modal.find("input[name='EstimatedLaunchDate']").datetimepicker({
                                format: "m/d/yyyy",
                                autoclose: true,
                                startView: "month",
                                minView: "month",
                                maxView: "month",
                                todayBtn: true,
                                minuteStep: 15,
                                startDate: getTodayDate("yyyy-mm-dd"),
                                pickerPosition: "bottom-right"
                            });

                        }
                        modal.modal("show");
                    });
                });
            },

            manageBilling: function () {
                window.location.href = "/billing/billingmanager.aspx?id=" + api.getViewCache("idLead");
            },

            updateLaunchStatus: function () {
                var adminMode = (api.getUserType() == "Broker");
                if (!adminMode) return;
                if ($(".js-color-table").attr("state") == "preview") {

                    //get id of the launch statuses
                    api.getLaunchAllStatus(function (response) {
                        if (response.Status) {
                            var data = response.Data.lauchAllStatus;
                            for (i = 0; i < data.length; i++) {
                                $($(".js-datetime")[i]).attr("status", data[i].Value);
                            }
                            //change to editing state
                            $(".js-color-table").attr("state", "edit");
                        }
                    });

                    //activate remove buttons for inputs with values
                    $(".js-datetime").each(function () {
                        if ($(this).val() != '') $(this).next().attr("active", "true");
                    });

                    //set date picker
                    var dateTime = $('.form_datetime');
                    dateTime.datetimepicker('setEndDate', $.fullCalendar.formatDate(new Date(), "M/d/yyyy"));
                    dateTime.datetimepicker('setStartDate', null);

                    // add/remove the "remove button"
                    dateTime.on('changeDate', function (e) {
                        $(this).parent().find($(".js-remove-date")).attr("active", "true");
                    }).on("focusout", function () {
                        if ($(this).val() === "") {
                            $(this).parent().find($(".js-remove-date")).attr("active", "false");
                        } else {
                            $(this).parent().find($(".js-remove-date")).attr("active", "true");
                        }
                    });

                    $(".js-edit-chart").text("Editing");

                    //empty input value and remove the "remove button"
                    $(".js-remove-date").bind("click", function () {
                        $(this).prev().val("");
                        $(this).attr("active", "false");
                    });
                }
            },

            updateStatus: function () {
                var showLaunchStatus = this.showLaunchStatus;
                var i = 0; // the counter 'i' is used to perform the callback only once
                //add spinner
                $(".js-update-status").before("<div class='color-legend__spinner js-spinner'>" +
                                            "<i class='icon-spinner icon-spin'></i>" +
                                            "<span> Loading ...</span>" +
                                          "</div>");
                $(".js-datetime").each(function () {
                    var data = { IdLaunchStatus: $(this).attr("status"), date: $(this).val() };
                    var params = $.extend({ IdLead: api.getViewCache("idLead") }, data);
                    api.updateLaunchStatus(params, function (result) {
                        i++;
                        if (i == $(".js-datetime").length) {
                            showLaunchStatus(true);
                            $(".js-color-table").attr("state", "preview");
                            $(".js-spinner").remove();
                        }
                    });
                })
            },

            cancelUpdatingStatus: function () {
                //change to preview state
                $(".js-color-table").attr("state", "preview");
                $(".js-edit-chart").html('<i class="icon-edit"></i>Edit');
                $(".color-legend__date").each(function () {
                    if ($(this).text() != $(this).next().val()) {
                        if ($(this).text() == "Date") {
                            $(this).next().val("");
                            $(this).parent().find($(".js-remove-date")).attr("active", "false");
                        } else {
                            $(this).next().datetimepicker('update', new Date($(this).text()));
                        }
                    }
                });
            },

            showLaunchStatus: function (save) {
                var colorArr = api.getViewCache("colorArr");

                $('.form_datetime').datetimepicker({
                    format: "m/d/yyyy",
                    autoclose: true,
                    startView: "month",
                    minView: "month",
                    maxView: "month",
                    todayBtn: true,
                    minuteStep: 15,
                    startDate: getTodayDate("yyyy-mm-dd"),
                    pickerPosition: "bottom-left",
                    clearBtn: false
                });

                api.getLaunchStatusById({ "IdLead": api.getViewCache("idLead") }, function (response) {
                    if (response.Status) {
                        var result = response.Data.customerStatus;
                        if (result.length > 0) {
                            var values = result.map(function (ele) {
                                return ele.Duration;
                            });

                            var total = values.reduce(function (a, b) {
                                return a + b;
                            });

                            var tooltipLookup = {};
                            values.forEach(function (ele) {
                                for (var i = 0; i < result.length; i++) {
                                    if (ele == result[i].Duration) tooltipLookup[ele] = result[i].Status + " since " + result[i].Date;

                                    //update each date for available statuses
                                    $.each($(".js-status"), function () {
                                        if (this.textContent.replace(/\s/g, "") == result[i].Status.replace(/\s/g, "")) {
                                            this.nextElementSibling.textContent = result[i].Date;
                                        }
                                    })
                                }
                            });

                            var colors = result.map(function (ele) {
                                for (var i = 0; i < colorArr.length; i++) {
                                    if ($.trim(ele.Status) == $.trim(colorArr[i].Key)) return colorArr[i].Value;
                                }
                            });

                            $(".js-current-status").text(result[result.length - 1].Status);
                            $(".js-total-days").text(total);
                        };

                        $("#countDown").sparkline(values, {
                            type: 'pie',
                            offset: -90,
                            width: 150,
                            height: 150,
                            sliceColors: colors,
                            tooltipFormat: '<span style="color: {{color}}">&#9679;</span> {{value}} days for {{value:names}} ({{percent.0}}%)',
                            tooltipValueLookups: { names: tooltipLookup }
                        });

                        if (save) {
                            //update preview state, populate dates with the new updated values
                            $(".color-legend__date").each(function () {
                                if ($(this).next().val() === "") {
                                    $(this).text("Date");
                                } else {
                                    $(this).text($(this).next().val());
                                }
                            });
                        } else {
                            //update edit state, populate inputs with values
                            $(".color-legend__date").each(function () {
                                if ($(this).text() != "Date") {
                                    $(this).next().datetimepicker('update', new Date($(this).text()));
                                    $(this).parent().find($(".js-remove-date")).attr("active", "true");
                                }
                            });
                        };

                        //add Edit button - admin login only
                        var adminMode = (api.getUserType() == "Broker");
                        if (adminMode) {
                            $("#countDown").append('<a class="js-edit-chart edit-chart"><i class="icon-edit"></i>Edit</a>');
                        }
                        $(".js-done-editing").on("click", function () {
                            $(".js-color-table").attr("state", "preview");
                            $(".js-edit-chart").html('<i class="icon-edit"></i>Edit');
                        });
                    };
                });
            },

            addContact: function (e) {
                var loadLeadData = this.loadLeadData;

                contactManager.showAddContactEditor({ idParentContact: $(e.currentTarget).data("id"), enableGTS: true }, loadLeadData);
            },

            editContact: function (e) {
                if (contactManager.getState() != null) return;
                contactManager.open($(e.currentTarget).find("span"), true);
                var loadLeadData = $.proxy(this.loadLeadData, this);
                var callback = function () {
                    $(".arrow").removeClass("arrow-up").addClass("arrow-down");
                    $("#extraInfo").hide();
                    loadLeadData();
                };
                contactManager.showEditContactEditor({ enableGTS: config.enableGTS, idContact: $(e.currentTarget).data("id") }, callback);

            },

            convertToCustomer: function () {
                //we will update the lead status to convert to customer
                //and redirect to customer detail page
                var idLead = api.getViewCache("idLead");
                var status = getValueByKey(api.getLeadStatus(2), "Active Customer");
                var name = api.getViewCache("leadContext").Name;
                var email = api.getViewCache("leadContext").Email;
                var phone = api.getViewCache("leadContext").Phone;

                modal = UIManager.loadModal('modal-convert-customer', { "title": "Convert To Customer" }, {}, function (formData, modalComplete) {
                    api.updateLeadStatus(idLead,
                    $.extend({
                        "LeadStatus": status,
                        "LeadType": "10"
                    }, formData),
                    function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            setTimeout(function () { UIManager.navigateTo("customerdetail", { id: idLead }); }, 500);
                        }
                    });
                });
                modal.modal("show");
            },

            dripEmailWizzard: function () {

                if (!this.wizardDripEmail)
                    this.wizardDripEmail = new dripEmail(
                                            { recipientType: "contact",
                                                childcontacts: (config.allowChildContactsPerAccount) ? api.getViewCache("leadContext").ChildContacts : [],
                                                recipient: api.getViewCache("leadContext").IdContact,
                                                type: EmailTemplateTypeEnum.CUSTOMIZED,
                                                childContactsOnly: false,
                                                comments: "",
                                                idlead: api.getViewCache("idLead")
                                            });


                this.wizardDripEmail.showWizard({ callback: this.loadLeadData }, $("#btn_drip > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));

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
                    $("#activityHistory table").find('tr.datarow:gt(10)').hide();
                    ele.html("Show All <i class='icon-sort-down'></i>");
                    ele.data("action", "show");
                }
            },

            makeCall: function () {
                var phone = api.getViewCache("leadContext").Phone;
                var idLead = api.getViewCache("idLead");
                var idAgent = api.getViewCache("leadContext").IdAgent;
                var me = this;

                api.logCall(idLead, idAgent, function (result) {
                    UIManager.promptResult(result, "Add Acctivity", function () { me.loadLeadData(); });
                });

                mobile.makeCall(phone);
            },

            deleteLead: function () {
                var viewpath = (api.getViewCache("type") == "Vendor") ? "vendormanager" : "customermanager";
                modal = UIManager.loadModal('modal-delete-lead', { "title": "Delete Lead", idcontact: api.getViewCache("leadContext").IdContact }, {},
                function (formData, modalComplete) {
                    api.deleteLead($.extend({}, formData, { idlead: api.getViewCache("idLead") }), function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            setTimeout(function () { UIManager.navigateTo(viewpath); }, 500);
                        }
                    });
                });
                modal.modal("show");
            },

            loadLeadData: function () {

                var idLead = api.getViewCache("idLead");

                api.getLeadDetail({ idLead: idLead }, function (responsedata) {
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

                                api.setViewCache("leadContext", result);

                                if (result.LeadStatus) {
                                    result.LeadStatus = getKeyByValue(api.getLeadStatus(2), result.LeadStatus);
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
                                        ele.Active = (ele.Active) ? 'Active' : 'Inactive';
                                        ele.Ratio = ((ele.EmailSentValidated / (ele.EmailSentValidated + ele.EmailSentPending)) * 100).toFixed();
                                        ele.EmailsSent = ele.EmailSentValidated + ele.EmailSentPending;
                                        ele.Frequency = getValueByKey([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], ele.Frequency);
                                        camp.push(ele);
                                    });
                                }
                                result.ListingSearchCampaigns = camp;
                                result.LeadListingSearchCampaignCount = camp.length;
                                result.ActivityCount = result.Activities.length;

                                result.ActivitiesFiltered = result.Activities.filter(function (item) {
                                    return item.Type != ActivityTypeEnum.STATUSCHANGED;
                                });
                                result.ContactsCount = result.ChildContacts.length;



                                camp = [];
                                if (result.DripMarketingCampaigns.length > 0) {
                                    $.each(result.DripMarketingCampaigns, function (ind, ele) {
                                        ele.Active = (ele.Active) ? 'Active' : 'Inactive';
                                        camp.push(ele);
                                    });
                                }
                                result.DripMarketingCampaigns = camp;
                                result.LeadDripMarketingCampaignCount = camp.length;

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
                                                if ((ele.ExtraInfo[i].control == "other") && (ele.ExtraInfo[i].othername.toLowerCase() == "title"))
                                                    ele.Title = ele.ExtraInfo[i].othervalue;
                                            }
                                        } catch (err) {
                                            console.log("ExtraInfo Parse Error.");
                                            console.log(err);
                                        }
                                    }
                                    if (ele.Tag) {
                                        ele.Tag = ele.Tag.split(",").filter(function (ele) {
                                            //return ele != "" && api.getViewCache("contactContext").PredefinedTagValues.indexOf(ele) > -1;
                                            return ele != "" && api.getPredefinedTagValues().indexOf(ele) > -1;
                                        });
                                    }

                                    return ele;
                                });

                                result.CalendarEventsCount = result.CalendarEvents.length;
                                result.showCalendarEvents = config.enableGTS;
                                if (result) {

                                    result = $.extend({}, result, config,
                            { wrapped: function () {
                                return function (text, render) {
                                    var text = render(text);
                                    if (text === "") return text;
                                    var comments = text.split("--");
                                    if (comments.length > 1) {
                                        var rendered = '';
                                        comments.forEach(function (v, i, arr) {
                                            v = v.split(":");
                                            if (i == (arr.length - 1)) rendered += ($.trim(v[0]) + ":<span class='space'>" + $.trim(v[1]) + "</span>");
                                            else rendered += ($.trim(v[0]) + ":<span class='space'>" + $.trim(v[1]) + "</span><br />");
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
                                                            temp.push(ele.state + " " + ele.zip);
                                                            temp.push(ele.country);
                                                            //remove empty or undefined
                                                            temp = temp.filter(function (e) {
                                                                return e.trim();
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

                                    var leadhtml = UIManager.getTemplate({ path: "misc/", template: "customer", data: $.extend({}, result, { enableGTS: config.enableGTS, isVendor: api.getViewCache("type") == "Vendor" }) });

                                    $("#dataLead").html(leadhtml).find(".tip").tooltip();

                                    if ($("#leadChart").length > 0) {
                                        /* draw lead activity chart */
                                        var leadChart = new leadchart(result, "#leadChart");
                                        leadChart.drawChart();
                                    }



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
                                    if (result.ActivitiesFiltered.length <= 10) {
                                        $("#showall").closest("tr").hide();
                                    }
                                    $("#leadChart").hide();

                                    $("#activityHistory table").find('tr.datarow:gt(9)').hide(); //gt is jquery selector that counts from 0
                                    $("#leadCampaigns table").find(".tip").tooltip("destroy").tooltip();

                                }
                                else {
                                    $("#dataLead").html("Invalid Lead");
                                }
                            }

                        });

                    } //end responsedata.Status

                });
            },
            addContact: function (e) {
                var loadLeadData = $.proxy(this.loadLeadData, this);
                contactManager.showAddContactEditor({ idParentContact: $(e.currentTarget).data("id"), enableGTS: config.enableGTS }, loadLeadData);
            },
            editChildContact: function (e) {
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

                contactManager.showEditLeadEditor({ idlead: api.getViewCache("leadContext").IdLead, adminMode: adminMode, enableGTS: true },callback);

            },

            addToContacts: function () {

                //TODO:Ask Brian about btn-submit and modal.load
                var modal = UIManager.loadModal('modal-add-contact', { "title": "Add To PhoneBook",
                    "name": api.getViewCache("leadContext").Name,
                    "phone": api.getViewCache("leadContext").Phone,
                    "email": api.getViewCache("leadContext").Email
                }, {}, null);

                modal.on("click.modalManager", ".btn-submit", function () {
                    modal.modal('hide');
                    mobile.addToContact(params);
                });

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
                        api.getBrokerAgents(function (result) {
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
                                    ((activity.Value <= 3000 && activity.Value >= 2000) || (activity.Value < 1000)));
                            })
                            }
                        };

                        if (api.getViewCache("leadContext").ChildContacts.length > 0) {
                            context = $.extend(context, { childContacts: api.getViewCache("leadContext").ChildContacts, showChildContacts: config.enableGTS });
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
                var leadname = event[0].LeadName;
                var isprivate = event[0].IsPrivate;
                var isallday = event[0].IsAllDay;
                var allowUpdate = event[0].AllowUpdate;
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
                    "leadName": leadname
                };

                var modal = calendarManager.editEvent(event, modalOptions, loadLeadData);
            }

        });
    });