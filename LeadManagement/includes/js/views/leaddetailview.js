define(["mustache", "uimanager", "api", "mobile", "config", "modals/lead-chart", "modals/drip-email-new", "modals/calendar-manager", "backbone", "ckeditor-jquery"], function (Mustache, UIManager, api, mobile, config, leadchart, dripEmail, calendarManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("contactContext", null);
            api.setViewCache("leadContext", null);
            api.setViewCache("CustomerStatusLookup", {});
            api.setViewCache("idLead", options.id);
            this.initLeadAction();

            this.initContactGroups();
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "leaddetail", data: options }));
            if (options.UserDetail.UserType == "Agent") $(".activity[data-type='1']").hide();
            UIManager.formatView(this);
            this.loadLeadData();

            //init Add Event Modal
            //@Yan, TODO: Move this init function into module init, refactor this page and calendarmanager page.
            var startDate = getTodayDate("yyyy-mm-dd");

            api.getLeads({ "mode": 0 }, function (result) {
                var modal = UIManager.loadModal('modal-add-event', { "leads": result });
                modal.find(".modal-footer .btn").show().end().find("[data-submittype='delete']").hide();

                $(".form_datetime").datetimepicker({
                    format: "m/d/yyyy",
                    autoclose: true,
                    startView: "month",
                    minView: "month",
                    maxView: "month",
                    todayBtn: true,
                    minuteStep: 15,
                    startDate: startDate,
                    pickerPosition: "bottom-left"
                });

            });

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

            //var extraShow = false;

            $("body").on("click", ".arrow", function () {
                if ($(this).hasClass("arrow-down")) {
                    $(this).removeClass("arrow-down").addClass("arrow-up");
                    $("#extraInfo").show();
                } else {
                    $(this).removeClass("arrow-up").addClass("arrow-down");
                    $("#extraInfo").hide();
                }
            });

            var show = true;
            $("body").on("click.setAllDay", ".all-day", function () {
                if (show) {
                    $(this).find(".icheck").iCheck("check");
                    $("#frm_activity").find(".ev-time").hide().find("#Start").val("12:00 AM").end().find("#End").val("11:30 PM");
                    $.uniform.update(".uniform");
                    show = false;
                } else {
                    $(this).find(".icheck").iCheck("uncheck");
                    $("#frm_activity").find(".ev-time").show();
                    show = true;
                }
            });
            $("body").on("ifChanged.setAllDay", ".icheck", function () {
                if (show) {
                    $(this).iCheck("check");
                    $("#frm_activity").find(".ev-time").hide().find("#Start").val("12:00 AM").end().find("#End").val("11:30 PM");
                    $.uniform.update(".uniform");
                    show = false;
                } else {
                    $(this).iCheck("uncheck");
                    $("#frm_activity").find(".ev-time").show();
                    show = true;
                }
            });

            $("body").on("change", "#Start", function () {
                var value = $(this).val();
                calendarManager.validateTime(value);
            });

            return this;
        },

        events: {
            "click #toolBar #btn_edit": "processLead",
            "click #toolBar .activity": "processActivity",
            "click .navLink": "onNavLink",
            "click #btn_addContact": "addToContacts",
            "click #btn_call": "makeCall",
            "click #btn_delete": "deleteLead",
            "click #btn_add_contact": "processContact",
            "click .listing-picker": "showListingPicker",
            "click #showall": "toggleShowAll",
            "click .btn_detailCampaign": "navigateToCampaignDetail",
            "click #btn_drip": "dripEmailWizzard",
            "click #btn_toCustomer": "convertToCustomer",
            "click .toContactDetail, .extra-info": "navigageToContactDetail",
            "click #btn_addEvent": "addEvent",
            "click .edit-event": "editEvent",
            "click .edit-contact": "editContact"
        },

        editContact: function (e) {
            var id = $(e.currentTarget).data("id");
            var extraInfo = [];

            try {
                if (api.getViewCache("contactContext").ExtraInfo)
                    extraInfo = JSON.parse(api.getViewCache("contactContext").ExtraInfo);
            } catch (err) {
                // potential ExtraInfo serialization bug
                // ignore all Extrainfo.
            }

            var loadLeadData = $.proxy(this.loadLeadData, this);
            var getContactInfo = $.proxy(this.getContactInfo, this);
            var modal = UIManager.getModal(
                'modal-contact',
                { title: "Edit Contact", "Name": api.getViewCache("contactContext").Name, "Tag": api.getViewCache("contactContext").Tag, "Email": api.getViewCache("contactContext").Email, "Phone": api.getViewCache("contactContext").Phone, "IdContactGroup": api.getViewCache("contactContext").IdContactGroup },
                function (formData, modalComplete) {
                    var contact = $("#contactDetails");
                    var info = getContactInfo(contact);

                    formData = $.extend(formData, { "idcontact": id, "extraInfo": JSON.stringify(info) });
                    api.updateContact(formData, function (result) {
                        if (result.Status) {
                            //reload the lead data... 
                            $(".arrow").removeClass("arrow-up").addClass("arrow-down");
                            $("#extraInfo").hide();
                            loadLeadData();
                        }
                        modalComplete(result);
                    });

                });
            this.configContactModal(modal, extraInfo);
            modal.modal("show");
        },

        convertToCustomer: function () {
            //we will update the lead status to convert to customer
            //and redirect to customer detail page
            var idLead = api.getViewCache("idLead");
            var status = getValueByKey(api.getViewCache("CustomerStatusLookup"), "Active Customer");
            var name = api.getViewCache("leadContext").Name;
            var email = api.getViewCache("leadContext").Email;
            var phone = api.getViewCache("leadContext").Phone;

            modal = UIManager.loadModal('modal-convert-customer', { "title": "Convert To Customer" }, {}, function (formData, modalComplete) {
                api.updateLead(idLead,
                    $.extend({
                        "LeadStatus": status,
                        "LeadType": "10",
                        "Name": name,
                        "Email": email,
                        "Phone": phone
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
                                                comments: ""
                                            });


            this.wizardDripEmail.showWizard({ callback: this.loadLeadData });

        },

        initContactGroups: function () {
            api.getContactGroups({}, function (data) {
                $(".modal[data-type='contact']").remove();
                UIManager.loadModal('modal-contact', { "title": "Add Contact", "contactgroup": data });
            });
        },

        processContact: function () {
            var loadLeadData = $.proxy(this.loadLeadData, this);
            var getContactInfo = $.proxy(this.getContactInfo, this);
            var idParentContact = api.getViewCache("leadContext").IdContact;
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
            console.log("info");
            console.log(info);
            return info;
        },

        configContactModal: function (modal, extraInfo) {
            // Reset Logic
            modal.find(".btn-green").removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");
            modal.find(".deleting").removeClass("deleting").end().find(".btn-delete").hide();
            modal.find(".extra").remove();
            try {
                $.each(extraInfo, function (ind, ele) {
                    ele.ptSelected = function () {
                        return function (val) {
                            return (ele.phonetype == val) ? "selected" : "";
                        };
                    };
                    var template = $("#tpl_" + ele.control).text();
                    var html = Mustache.render(template, ele);

                    modal.find(".btn-add[data-field='" + ele.control + "']").closest(".form-group").append(html).find(".uniform").uniform().end().find(".btn-delete").show();

                });

            }
            catch (err) {
                console.log(err);
            }
            // Apply Values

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
                UIManager.promptResult(result, "Add Acctivity", function (result) { me.loadLeadData(); });
            });

            mobile.makeCall(phone);
        },

        deleteLead: function () {
            modal = UIManager.loadModal('modal-delete-lead', { "title": "Delete Lead", idcontact: api.getViewCache("leadContext").IdContact }, {},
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
            api.setViewCache("CustomerStatusLookup", api.getLeadStatus(2));
            UIManager.loadModal('modal-lead', { "title": "Edit Details", "leadstatus": api.getLeadStatus(), "leadtype": api.getLeadType() });

        },

        loadLeadData: function () {
            var idLead = api.getViewCache("idLead");
            api.getLeadDetail(idLead, function (result) {
                api.getContact({ idcontact: result.IdContact }, function (data) {
                    //we keep the original data for lookup
                    api.setViewCache("contactContext", data);
                });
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
                console.log(result.Activities);
                result.ActivitiesFiltered = result.Activities.filter(function (item) {
                    return item.Type != 40;
                });
                result.ContactsCount = result.ChildContacts.length;
                result.ChildContacts.map(function (i, el) {
                    if (el.Phone) {
                        if (regexPhoneUsa.test(el.Phone)) {
                            el.Phone = el.Phone.replace(regexPhoneUsa, "($1) $2-$3");
                        }
                    }
                    return el;
                });

                result.CalendarEventsCount = result.CalendarEvents.length;
                result.showCalendarEvents = config.enableGTS;
                if (result.Valid) {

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
                                //                            ,
                                //                            showMarkAsCompleted: function () {
                                //                                return function (text, render) {
                                //                                    var status = render(text);
                                //                                    if (status == 10) {
                                //                                        return "<button class='btn btn-gray completed'>Mark As Completed</button>";
                                //                                    } else {
                                //                                        return "";
                                //                                    }
                                //                                };
                                //                            }
                            });



                    //console.log(result);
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
                                        result.ExtraInfoOther = $.grep(extraInfo, function (o) {
                                            return o.control == "other";
                                        });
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



                    var leadhtml = UIManager.getTemplate({ path: "misc/", template: "lead", data: result });
                    $("#dataLead").html(leadhtml).find(".tip").tooltip();

                    UIManager.loadModal('modal-add-contact', { "title": "Add To PhoneBook", "name": api.getViewCache("leadContext").Name, "phone": api.getViewCache("leadContext").Phone, "email": api.getViewCache("leadContext").Email });

                    /* draw lead activity chart */
                    var leadChart = new leadchart(result, "#leadChart");
                    leadChart.drawChart();

                    //                    $("#dataLead").on("click", ".completed", function () {
                    //                        var ele = $(this).closest("tr");
                    //                        var idCalendarEvent = ele.data("id");

                    //                        var butContainer = ele.find("td:last");
                    //                        var statusDisplay = ele.find("td:nth-last-child(2)");

                    //                        api.markCalendarEventAsCompleted({ idevent: idCalendarEvent }, function (result) {
                    //                            UIManager.promptResult(result, "Mark calendar event as completed", function () {
                    //                                butContainer.html(""); //remove button from the td
                    //                                statusDisplay.html("Completed");
                    //                            });
                    //                        });
                    //                    });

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
            var leadStatus = getValueByKey(api.getLeadStatus(), api.getViewCache("leadContext").LeadStatus);
            var leadType = getValueByKey(api.getLeadType(), api.getViewCache("leadContext").LeadType);
            //console.log("leadstatus : " + leadStatus);
            loadLeadData = $.proxy(this.loadLeadData, this);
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
            modal = UIManager.getModal("modal-add-contact");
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
            loadLeadData = $.proxy(this.loadLeadData, this);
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
                    context = { title: 'Add Activity', commentsLabel: "Comments", showActivityTypeDropdown: true };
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
        },

        addEvent: function () {
            calendarManager.addEvent(
                $.proxy(this.loadLeadData, this),
                { idLead: api.getViewCache("idLead") }
            );

        },

        editEvent: function (e) {
            var idevent = $(e.currentTarget).closest(".datarow").data("id");
            var event = api.getViewCache("leadContext").CalendarEvents.filter(function (ele) { return ele.IdCalendarEvent == idevent });
            console.log(event[0]);
            var title = event[0].Title;
            var status = event[0].IdEventStatus;
            var description = event[0].Description;
            var idlead = event[0].IdLead;
            var isprivate = event[0].IsPrivate;
            var isallday = event[0].IsAllDay;
            var date = event[0].StartDate.split(" ")[0];
            var starttime = calendarManager.formatTime(event[0].StartDate);
            var endtime = calendarManager.formatTime(event[0].EndDate);
            //console.log(date + ", " + starttime + ", " + endtime);
            var loadLeadData = $.proxy(this.loadLeadData, this);

            var modal = UIManager.getModal(
                            'modal-add-event',
                            { "title": "Edit/Delete Event", "eventTitle": title, "description": description, "date": date, "idLead": idlead, "isPrivate": isprivate, "startTime": starttime, "endTime": endtime },
                            function (formData, modalComplete) {
                                if (!formData.isAllDay) formData.isAllDay = "N";
                                formData = $.extend({}, formData, { "title": formData.eventTitle, "startDate": formData.date + " " + formData.startTime, "endDate": formData.date + " " + formData.endTime, "idevent": idevent, "IdEventStatus": status });
                                //console.log(formData);

                                if (formData.submittype == "delete") {
                                    api.deleteCalendarEvent({ "idevent": idevent }, function (result) {
                                        //TODO: should we change the title to Edit/Delete - this way the prompt will say success Edit/Delete...?
                                        modalComplete(result);
                                        if (result.Status) loadLeadData();
                                    });

                                } else if (formData.submittype == "completed") {
                                    api.markCalendarEventAsCompleted({ "idevent": idevent }, function (result) {
                                        modalComplete(result);
                                        if (result.Status) loadLeadData();
                                    });
                                } else {
                                    api.editCalendarEvent(formData, function (result) {
                                        modalComplete(result);
                                        if (result.Status) loadLeadData();
                                    });
                                }
                            });

            if (status == 10) modal.find(".modal-footer .btn").show();
            if (status == 100) modal.find(".modal-footer .btn").hide().end().find(".btn[data-submittype='delete'], .btn[data-dismiss='modal']").show();

            if (isallday == "Y") {
                modal.find(".icheck").iCheck("check");
                $("#frm_activity").find(".ev-time").hide();
            }

            modal.modal("show");

        }

    });
});