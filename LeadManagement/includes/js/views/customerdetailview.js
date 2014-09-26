define(["mustache", "uimanager", "api", "mobile", "config", "modals/lead-chart", "modals/drip-email-new", "modals/upload-protected-manager", "backbone"], function (Mustache, UIManager, api, mobile, config, leadchart, dripEmail, protectedUpload) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("leadConfusLookup", api.getLeadStatus(2));
            api.setViewCache("idLead", options.id);
            api.setViewCache("leadContext", null);
            api.setViewCache("colorArr", [{ Key: "Contract Signed", Value: "#E8EEF1" }, { Key: "Questionnaire Receipt", Value: "#C6DBEF" }, { Key: "Kick Off Call", Value: "#9ECAE1" }, { Key: "Beta Site Delivery", Value: "#6BAED6" }, { Key: "Soft Launch", Value: "#3182BD" }, { Key: "Launch", Value: "#A1D99B"}]);

            this.initLeadAction();
            this.initContactGroups();
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "customerdetail", data: options }));

            api.getLaunchAllStatus(function (data) {
                UIManager.loadModal('modal-launch-status', { "title": "Edit Status", "status": data });
                //should we set up calendar?
                $(".form_datetime").datetimepicker({
                    format: "m/d/yyyy",
                    autoclose: true,
                    startView: "month",
                    minView: "month",
                    maxView: "month",
                    todayBtn: true,
                    minuteStep: 15,
                    endDate: $.fullCalendar.formatDate(new Date(), "M/d/yyyy"),
                    pickerPosition: "bottom-left"
                });

            });

            UIManager.formatView(this);
            this.showLaunchStatus();

            var file = new protectedUpload({ IdSource: api.getViewCache("idLead"), IdFileType: FileTypeEnum.LEAD, displayFilesEle: $("#Docs"), colNum: 3 });
            api.setViewCache("file", file);
            api.getViewCache("file").getFiles();

            this.loadLeadData();

            $("body").on("click.addMode", ".btn-add", function () {
                var form = $(this).closest(".form-group");
                var template = "#tpl_" + $(this).data("field");
                form.append(Mustache.render($(template).html(), {})).find(".uniform").uniform();
                if (form.find(".extra").length > 0) form.find(".btn-delete").show();
                if (form.hasClass("deleting")) {
                    form.find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                }
            });

            $("body").on("click.deleteMode", ".btn-delete", function () {
                var form = $(this).closest(".form-group");
                if (!form.hasClass("deleting")) {
                    $(this).removeClass("btn-red").addClass("btn-green").find("i").removeClass("icon-pencil").addClass("icon-ok");
                    form.addClass("deleting").find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                } else {
                    $(this).removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");
                    form.removeClass("deleting").find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
                }
            });

            $("body").on("click.deleteCell", ".icon-remove-sign", function () {
                var form = $(this).closest(".form-group");
                if (form.find(".extra").length == 1)
                    form.removeClass("deleting").find(".btn-delete").hide().removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");

                $(this).closest(".extra").remove();
            });

            $("body").on("mouseover", ".doc", function () {
                $(this).find(".download").show();
            }).on("mouseout", ".doc", function () {
                $(this).find(".download").hide();
            }).on("click", ".doc", function () {
                var idlistingfile = $(this).data("id");
                var passwordProtected = $(this).data("protected");
                api.getViewCache("file").getFile(idlistingfile, passwordProtected);
            });

            $("body").on("click", ".btn-addDoc", function () {
                api.getViewCache("file").showFileUpload();
            });

            $("body").on("refresh.protectedUpload", function (e) {
                api.getViewCache("file").getFiles();
            });

            return this;
        },

        events: {
            "click #toolBar #btn_edit": "processLead",
            "click #toolBar .activity": "processActivity",
            "click #toolBar #btn_managebilling": "manageBilling",
            "click .navLink": "onNavLink",
            "click #btn_addContact": "addToContacts",
            "click #btn_call": "makeCall",
            "click #btn_delete": "deleteLead",
            "click #btn_add_contact": "processContact",
            "click .listing-picker": "showListingPicker",
            "click #showall": "toggleShowAll",
            "click .btn_detailCampaign": "navigateToCampaignDetail",
            "click #btn_drip": "dripEmailWizzard",
            "click .btn-status": "updateLaunchStatus"


        },

        manageBilling: function () {
            window.location.href = "/billing/billingmanager.aspx?id=" + api.getViewCache("idLead");
        },

        showLaunchStatus: function () {
            var colorArr = api.getViewCache("colorArr");

            api.getLaunchStatusById({ "IdLead": api.getViewCache("idLead") }, function (result) {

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
                        }
                    });
                    //console.log(tooltipLookup);

                    var colors = result.map(function (ele) {
                        for (var i = 0; i < colorArr.length; i++) {
                            if ($.trim(ele.Status) == $.trim(colorArr[i].Key)) return colorArr[i].Value;
                        }
                    });
                    //console.log(colors);

                    $("#statusDocs").find("#colorLegend").before('<div id="countDown"></div><ul id="statusSum"><li class="status-label">Current Status</li><li class="label label-green current-status">' + result[result.length - 1].Status + '</li><li class="status-label">Total Days</li><li class="label label-green total-days">' + total + '</li></ul>');

                    $("#countDown").sparkline(values, {
                        type: 'pie',
                        offset: -90,
                        width: 150,
                        height: 150,
                        sliceColors: colors,
                        tooltipFormat: '<span style="color: {{color}}">&#9679;</span> {{value}} days for {{value:names}} ({{percent.0}}%)',
                        tooltipValueLookups: { names: tooltipLookup }
                    });
                }
            });

            $(".btn-status.tip").tooltip("destroy").tooltip();

        },
        updateLaunchStatus: function () {
            var showLaunchStatus = this.showLaunchStatus;
            var modal = UIManager.getModal(
                            'modal-launch-status',
                            { "title": "Edit Status", "date": "", IdLaunchStatus: 100 },
                            function (formData, modalComplete) {
                                var params = $.extend({ IdLead: api.getViewCache("idLead") }, formData);
                                api.updateLaunchStatus(params, function (result) {
                                    modalComplete(result);
                                    if (result.Status) {
                                        showLaunchStatus();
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
                                                comments: ""
                                            });


            this.wizardDripEmail.showWizard({ callback: this.loadLeadData });

        },
       
        initContactGroups: function () {
            if (!config.allowChildContactsPerAccount) return;
            api.getContactGroups({}, function (data) {
                $(".modal[data-type='contact']").remove();
                UIManager.loadModal('modal-contact', { "title": "Add Contact", "contactgroup": data });
            });
        },

        processContact: function () {
            var loadLeadData = $.proxy(this.loadLeadData, this);
            var getContactInfo = $.proxy(this.getContactInfo, this);
            var idParentContact = api.getViewCache("leadContext").IdContact; //this.leadContext.IdContact;
            var modal = UIManager.getModal(
                'modal-contact',
                { "Name": "", "Email": "", "Phone": "", "IdContactGroup": 0, "title": "Add Contact", "Tag": "" },
                function (formData, modalComplete) {
                    var newContact = $("#contactDetails");
                    var info = getContactInfo(newContact);
                    formData = $.extend(formData, { "extraInfo": JSON.stringify(info), "idparentcontact": idParentContact });
                    api.addContact(formData, function (result) {
                        modalComplete(result);
                        loadLeadData();
                    });

                });
            this.configContactModal(modal, []);
            modal.modal("show");
        },

        getContactInfo: function (newContact) {
            var info = [];

            newContact.find(".phone").each(function () {
                var control = $.extend($(this).serializeObjectById(), { "control": "phone" });
                if (control.phonenumber)
                    info.push(control);
            });

            newContact.find(".email").each(function () {
                var control = $.extend($(this).serializeObjectById(), { "control": "email" });
                if (control.email)
                    info.push(control);
            });

            newContact.find(".address").each(function () {
                var address = $.extend($(this).serializeObjectById(), { "control": "address" });
                //Save address only if there is at least one address field set
                if (address.address1 || address.address2 || address.city || address.state || address.zip) {
                    info.push(address);
                }
            });

            newContact.find(".other").each(function () {
                var other = $.extend($(this).serializeObjectById(), { "control": "other" });
                //do not save any of the empty controls
                if (other.othervalue !== '') {
                    other.othername = other.othername || "Other";
                    info.push(other);
                }
            });

            return info;
        },

        configContactModal: function (modal, extraInfo) {
            // Reset Logic
            modal.find(".btn-green").removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");
            modal.find(".deleting").removeClass("deleting").end().find(".btn-delete").hide();
            modal.find(".extra").remove();

            // Apply Values
            $.each(extraInfo, function (ind, ele) {
                ele.ptSelected = function () {
                    return function (val, render) {
                        return (ele.phonetype == val) ? "selected" : "";
                    };
                };
                var template = $("#tpl_" + ele.control).text();
                var html = Mustache.render(template, ele);

                modal.find(".btn-add[data-field='" + ele.control + "']").closest(".form-group").append(html).find(".uniform").uniform().end().find(".btn-delete").show();

            });

            // PlaceHolder Logic
            if (modal.find(".address").length === 0) {
                modal.find(".btn-add[data-field='address']").trigger("click");
                modal.find(".btn-add[data-field='address']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
            }

            if (modal.find(".other").length === 0) {
                modal.find(".btn-add[data-field='other']").trigger("click");
                modal.find(".btn-add[data-field='other']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
            }
        },

        navigateToCampaignDetail: function (e) {
            var idCampaign = $(e.currentTarget).data("id");
            UIManager.navigateTo("CampaignDetail", { id: idCampaign });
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
            var phone = api.getViewCache("leadContext").Phone;  //this.leadContext.Phone;
            var idLead = api.getViewCache("idLead"); // this.idLead;
            var idAgent = api.getViewCache("leadContext").IdAgent;  //this.leadContext.IdAgent;
            var loadLeadData = $.proxy(this.loadLeadData, this);

            api.logCall(idLead, idAgent, function (result) {
                UIManager.promptResult(result, "Add Acctivity", function () { loadLeadData(); });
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

        initLeadAction: function () {
            api.getAgents(function (result) {
                UIManager.loadModal('modal-reassign', { "title": "Reassign Leads", "agents": result });
            });

            //save in cache and return - one sync call will be made to get leadstatus
            UIManager.loadModal('modal-lead', { "title": "Edit Details", "leadstatus": api.getViewCache("LeadStatusLookup"), "leadtype": api.getLeadType() });

        },

        loadLeadData: function () {
            api.getLeadDetail(api.getViewCache("idLead"), function (result) {

                api.setViewCache("leadContext", result);

                if (result.LeadStatus) {
                    result.LeadStatus = getKeyByValue(api.getViewCache("LeadStatusLookup"), result.LeadStatus);

                }

                if (result.LeadType) {
                    result.LeadType = getKeyByValue(api.getLeadType(), result.LeadType);
                }

                if (result.Phone) {
                    var regexPhoneUsa = /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/;
                    if (regexPhoneUsa.test(result.Phone)) {
                        result.PhoneDisplay = result.Phone.replace(regexPhoneUsa, "($1) $2-$3");
                    } else
                        result.PhoneDisplay = result.Phone;
                }

                var camp = [];
                if (result.Campaigns.length > 0) {
                    $.each(result.Campaigns, function (ind, ele) {
                        ele.Active = (ele.Active) ? 'Active' : 'Inactive';
                        ele.Ratio = ((ele.EmailSentValidated / (ele.EmailSentValidated + ele.EmailSentPending)) * 100).toFixed();
                        ele.EmailsSent = ele.EmailSentValidated + ele.EmailSentPending;
                        ele.Frequency = getValueByKey([{ Key: 0, Value: "Daily" }, { Key: 1, Value: "Weekly" }, { Key: 2, Value: "Monthly"}], ele.Frequency);
                        camp.push(ele);
                    });
                }
                result.Campaigns = camp;
                result.LeadCampaignCount = camp.length;
                result.ActivityCount = result.Activities.length;
                result.ActivitiesFiltered = result.Activities.filter(function (item) {
                    return item.Type != 40;
                });
                result.ContactsCount = result.ChildContacts.length;

                if (result.Valid) {
                    result = $.extend({}, result, config,
                            { wrapped: function () {
                                return function (text, render) {
                                    var text = render(text);
                                    if (text == "") return text;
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
                            }
                            });

                    var leadhtml = UIManager.getTemplate({ path: "misc/", template: "customer", data: result });
                    $("#dataLead").html(leadhtml).find(".tip").tooltip();




                    UIManager.loadModal('modal-add-contact', { "title": "Add To PhoneBook", "name": api.getViewCache("leadContext").Name, "phone": api.getViewCache("leadContext").Phone, "email": api.getViewCache("leadContext").Email });

                    /* draw lead activity chart */
                    if ($("#leadChart").length > 0) {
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
                            }
                            else {
                                $("#activityHistory").hide();
                                $("#leadChart").show();
                                leadChart.drawChart();
                            }
                        }
                    });

                    if (result.Activities.length <= 10) {
                        $("#showall").closest("tr").hide();
                        $(".iButton-icons").iButton("toggle");
                        $("#activityHistory").show();
                        $("#leadChart").hide();
                    }

                    $("#activityHistory table").find('tr.datarow:gt(10)').hide();
                    $("#leadCampaigns table").find(".tip").tooltip("destroy").tooltip();

                }
                else {
                    $("#dataLead").html("Invalid Lead");
                }

            });
        },

        processLead: function () {
            var name = api.getViewCache("leadContext").Name;
            var email = api.getViewCache("leadContext").Email;
            var phone = api.getViewCache("leadContext").Phone;
            var lastActive = api.getViewCache("leadContext").LastActive;
            var leadStatus = getValueByKey(api.getViewCache("LeadStatusLookup"), api.getViewCache("leadContext").LeadStatus);
            var leadType = getValueByKey(api.getViewCache("LeadTypeLookup"), api.getViewCache("leadContext").LeadType);
            var loadLeadData = $.proxy(this.loadLeadData, this);
            var modal = UIManager.getModal(
                    'modal-lead',
                    { "Name": name, "Email": email, "Phone": phone, "Comments": "", "LastActive": lastActive, "LeadStatus": leadStatus, "LeadType": leadType },
                    function (formData, modalComplete) {
                        api.updateLead(api.getViewCache("idLead"), formData, function (result) {
                            modalComplete(result);
                            loadLeadData();
                        });
                    }
            );
            modal.modal("show");
        },

        addToContacts: function () {
            var params = { "name": api.getViewCache("leadContext").Name, "phone": api.getViewCache("leadContext").Phone, "email": api.getViewCache("leadContext").Email };
            var modal = UIManager.getModal("modal-add-contact");
            modal.modal("show");
            modal.on("click.modalManager", ".btn-submit", function () {
                modal.modal('hide');
                mobile.addToContact(params);
            });
        },

        processActivity: function (e) {
            var context = {};
            var modal = null;
            var activitytype = $(e.currentTarget).closest(".activity").data("type");
            var idLead = api.getViewCache("idLead");
            var idAgent = api.getViewCache("leadContext").IdAgent;
            var loadLeadData = $.proxy(this.loadLeadData, this);

            switch (activitytype) {
                case ActivityTypeEnum.REASSIGNLEAD:
                    modal = UIManager.getModal(
                        "modal-reassign",
                        { "idagent": idAgent, Comments: "" },
                        function (formData, modalComplete) {
                            api.reassignLead(idLead, formData, function (result) {
                                modalComplete(result);
                                loadLeadData();
                            });
                        });
                    break;
                case ActivityTypeEnum.ADDNOTE:
                    context = { title: 'Add Notes', commentsLabel: "Notes", showActivityTypeDropdown: false };
                    break;
                default:
                    context = { title: 'Add Activity', commentsLabel: "Comments", 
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

                    break;
            }
            modal = modal || UIManager.loadModal(
                    'modal-activity',
                    context,
                    { "activitytype": activitytype },
                    function (formData, modalComplete) {
                        api.addLeadActivity(idLead, idAgent, formData, function (result) {
                            modalComplete(result);
                            loadLeadData();
                        });
                    });

            modal.modal("show");

        },

        onNavLink: function (e) {
            var view = $(e.currentTarget).data("ref");
            UIManager.navigateTo(view);
        }
    });
});