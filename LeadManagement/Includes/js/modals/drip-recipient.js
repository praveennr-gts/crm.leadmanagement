define(["uimanager", "api", "config", "ckeditor-jquery"], function (UIManager, api, config) {
    return function (defaults) {
        var wizard = null; //wizard object return from either loadWizard or getWizard
        var wizardContext = null; //contains ajax filters to load initialy into dropdowns
        var initContacts = []; //array of contacts showed in the search result list.

        var wizardDefaults = $.extend({},
            {
                contacts: [],
                groups: [],
                statusgroups: [],
                template: null,
                recipientType: null,
                excluderecipient: null,
                title: "Add Recipient",
                type: 0,
                contactType: "leads",
                workflow: {}
            }, defaults);

        wizardDefaults.workflow["CalculatedDuration"] = wizardDefaults["FixedDate"] ? null:calculateDuration(wizardDefaults.workflow["Duration"]) ;
        

        this.showWizard = function (options, spinnerTarget, spinnerEle) {
            var excluderecipients = api.getViewCache("recipients").map(function (ele) { return ele.IdContacts[0]; });
            console.log(excluderecipients);
            if (wizard) {
                if (wizard != {}) {
                    wizard.recipientType = wizardContext.recipientType;
                    wizardContext.contacts = wizardContext.contacts.filter(function (ele) {
                        return $.inArray(ele.IdContact, excluderecipients)==-1;
                    });
                    wizard.show();
                    wizard.setCard(getActiveCardIndex());
                }
            }
            else { //first time initializing wizard

                wizard = {}; //prevent user double-click 
                api.getWizardContext({ "mode": 0, "contactType": wizardDefaults.contactType }, function (result) {
                    if (result.Status) {
                        wizardContext = {};
                        wizardContext.contacts = result.Data.contacts;
                        wizardContext.contacts = wizardContext.contacts.filter(function (ele) {
                            return $.inArray(ele.IdContact, excluderecipients)==-1;
                        });
                        wizardContext.groups = result.Data.groups;
                        wizardContext.statusgroups = result.Data.statusgroups;
                        wizardContext.agents = result.Data.agents;
                        wizardContext.taggroups = result.Data.taggroups;
                        wizardContext.predefinedtaggroups = result.Data.predefinedtaggroups;
                        wizardContext.leadtypegroups = result.Data.leadtypegroups;
                        wizardContext.tempgroups = result.Data.tempgroups;

                        wizardContext = $.extend({}, wizardDefaults, wizardContext);

                        wizard = initDripEmailWizard(options ? options.callback : null);
                        wizard.el.find(".modal-dialog").addClass("driprecipient");
                        wizard.show();
                        wizard.setCard(getActiveCardIndex());
                    }
                }, spinnerTarget, spinnerEle);
            }
        };


        //this function is to be used to adjust the end_date/start_date changes for non fixedDate Workflows
        //and depends on the value returned by Duration - expects NumberSpaceUnit(s). If returned value is changed in db - will break.
        //right now the end_date datetime control is not displayed. will prob. remove the logic ..
        function calculateDuration(duration) {
            calculatedDuration = 0;
            try{
                var value = parseInt(duration.split(" ")[0]);
                var unit = duration.split(" ")[1];
           
           
                switch (unit) {
                    case "Day(s)":
                        calculatedDuration = value;
                        break;
                    case "Week(s)":
                        calculatedDuration = value * 7;
                        break;
                    case "Month(s)":
                        var d = new Date();
                        var year = d.getFullYear();
                        var month = d.getMonth();
                        var day = d.getDate();
                        var newdate = new Date(year, month + value, day);
                        var currentdate = new Date(year, month, day);
                        calculatedDuration = Math.round((newdate - currentdate) / (1000 * 60 * 60 * 24));
                        break;
                    case "Year(s)":
                        var d = new Date();
                        var year = d.getFullYear();
                        var month = d.getMonth();
                        var day = d.getDate();
                        var newdate = new Date(year + value, month, day);
                        var currentdate = new Date(year, month, day);
                        calculatedDuration = Math.round((newdate - currentdate) / (1000 * 60 * 60 * 24));
                        break;
                    default:
                        break;
                }
            } catch (ex) {
                //do nothing - return 0;
            }            
            return calculatedDuration;

        }

        /* Utility functions */
        function getActiveCardIndex() {
            var ind = 0;
            return ind;
        }

        function addMoreTags(contactsArr) {
            var ele = "";
            for (var i = 0; i < contactsArr.length; i++) {
                ele += "<span data-id='" + contactsArr[i].IdContact + "' data-idlead='" + contactsArr[i].IdLead + "' class='tag contact'><span>" + contactsArr[i].Name + "</span><a class='add' title='Adding tag'><i class='icon-circle-arrow-right'></i></a></span>";
            }
            return ele;
        }

        function sortContacts(a, b) {
            var nameA = a.Name.toLowerCase().split(" ", 1);
            var nameB = b.Name.toLowerCase().split(" ", 1);

            if (nameA > nameB) return 1;
            else if (nameA < nameB) return -1;
            else return 0;
        }
        /* End of Utility functions */

        function initDripEmailWizard(callback) {
            if (wizardContext.contacts.length > 100) {
                initContacts = wizardContext.initcontacts = wizardContext.contacts.slice(0, 100);
            } else { initContacts = wizardContext.initcontacts = wizardContext.contacts; }

            var wizardModal = UIManager.loadWizard("wizard-drip-recipients", wizardContext, { buttons: { submitText: "Add", submittingText: "Adding"} });

            $(".wizard-modal-footer").on("click", ".wizard-back", function (e) {
                wizardModal.changeNextButton("Next", "btn wizard-next btn-blue");
            });
            $(".wizard-nav-container").on("click", ".already-visited", function (e) {
                wizardModal.changeNextButton("Next", "btn wizard-next btn-blue");
            });
            var recipientType = wizardContext.recipientType || 'contact';
            var arrTitle = { "contact": "Contacts", "group": "Groups" };

            wizardContext = $.extend({}, wizardDefaults, wizardContext);
            wizardModal.contacts = wizardContext.contacts;
            wizardModal.agents = wizardContext.agents;
            wizardModal.groups = wizardContext.groups;
            wizardModal.statusgroups = wizardContext.statusgroups;
            wizardModal.taggroups = wizardContext.taggroups;
            wizardModal.predefinedtaggroups = wizardContext.predefinedtaggroups;
            wizardModal.leadtypegroups = wizardContext.leadtypegroups;



            /* returns form data for submission or for preview template */
            wizardModal.getWizardFormData = function () {
                //TODO: Brian question - here in the context of the function "this" and "wizardModal" return the same object
                //TODO: what is the best way to reference 

                var form = $(".wizard-modal form");

                var data = form.serializeObject();
                var temp = data;
                $.each(temp, function (key, value) {
                    if (typeof (value) == "object")
                        data[key] = value.join(",");
                });


                var idcontacts;
                idcontacts = $.map(wizardModal.el.find(".contacts .tag.contact"), function (ele) {
                    return $(ele).data("id");
                });
                data = $.extend(data, { "idcontacts": idcontacts.join(",") });

                var idleads;
                idleads = $.map(wizardModal.el.find(".contacts .tag.contact"), function (ele) {
                    return $(ele).data("idlead");
                });
                data = $.extend(data, { "idleads": idleads.join(",") });

                var idstatusgroups;
                idstatusgroups = $.map(wizardModal.el.find(".contacts .tag.statusgroup"), function (ele) {
                    return $(ele).data("id");
                });

                data = $.extend(data, { "idstatusgroups": idstatusgroups.join(",") });

                var idgroups;
                idgroups = $.map(wizardModal.el.find(".contacts .tag.idgroup"), function (ele) {
                    return $(ele).data("id");
                });
                data = $.extend(data, { "idgroups": idgroups.join(",") });

                var taggroups;
                taggroups = $.map(wizardModal.el.find(".contacts .tag.taggroup"), function (ele) {
                    return $(ele).data("id");
                });
                data = $.extend(data, { "idtaggroups": taggroups.join(",") });


                var leadtypegroups;
                leadtypegroups = $.map(wizardModal.el.find(".contacts .tag.leadtype"), function (ele) {
                    return $(ele).data("id");
                });
                data = $.extend(data, { "idleadtypegroups": leadtypegroups.join(",") });


                return data;
            };


            /* pre-select contact as recipients */
            wizardModal.preselectContact = function () {
                var allcontacts = [];
                // create & append contacts to contact list
                var rec = wizardContext.contacts.filter(function (ele, ind) {
                    for (var i = 0; i < allcontacts.length; i++) {
                        if (ele.IdContact == allcontacts[i]) {
                            return true;
                        }
                    }
                    return false;
                });

                $(addMoreTags(rec)).find(".add").removeClass("add").addClass("remove").find("i").removeClass("icon-circle-arrow-right").addClass("icon-remove-sign").end().parent(".tag").appendTo("#contact .contacts");

                // update array contacts
                wizardContext.contacts = wizardContext.contacts.filter(function (ele, ind) {
                    for (var i = 0; i < allcontacts.length; i++) {
                        if (ele.IdContact == allcontacts[i]) {
                            return false;
                        }
                    }
                    return true;
                });

                // update ui contact list
                wizardModal.el.find("#idcontacts > .contact").each(function (ind) {
                    for (var i = 0; i < allcontacts.length; i++) {
                        if ($(this).data("id") == allcontacts[i]) {
                            $(this).remove();
                        }
                    }
                });
            };


            wizardModal.cards["type"].on("loaded", function (card) {
                //initialize the editor as soon as possible - even though we are not using it on the type card...

                var cb = function (e) {
                    var rec = card.el.find('div[id="' + recipientType + '"]');

                    if (rec.find(".contacts").children(".tag").length > 0) {
                        rec.find(".remove").trigger("click");
                        rec.find('#reset').trigger("click");
                        rec.find(".source").scrollTop(0);
                        rec.find(".groupsource").scrollTop(0);
                    }

                    $(this).find("input[type='radio']").iCheck('toggle');
                    recipientType = $(this).find("input[type='radio']").val();
                    card.el.find('.recipient').hide();
                    card.el.find('div[id="' + recipientType + '"]').show();
                    if (recipientType == "group") {
                        if (wizardModal.agents) {
                            card.el.find("#agents").show();
                        }
                    } else {
                        card.el.find("select[name=idagent]").val("");
                        $.uniform.update();
                        card.el.find("#agents").hide();
                    }


                };


                card.el.on("click", ".reci-type", cb);
                $(".reci-type .icheck").on("ifClicked", function () {
                    $(this).closest(".reci-type").trigger("click");
                });

                var txtFilter = card.el.find("#filter");
                txtFilter.keydown(function (e) {

                    if (e.keyCode == 13) {
                        e.preventDefault();
                        card.el.find("#search").click();
                    }
                });
                card.el.find("#search").click(function () {
                    if (txtFilter.val() == "") { card.el.find("#reset").trigger("click"); }
                    else {
                        wizardContext.contacts.sort(sortContacts);

                        var filter = " " + $.trim(txtFilter.val().toLowerCase());
                        var filteredContacts = $.grep(wizardContext.contacts, function (n, i) {
                            n = " " + n.Name.toLowerCase();
                            return n.indexOf(filter) > -1;
                        });

                        var result;
                        if (filteredContacts.length == 0) { result = "No name found."; }
                        else { result = addMoreTags(filteredContacts); }
                        card.el.find(".source").scrollTop(0).empty().append(result);
                    }
                });

                card.el.find("#reset").click(function () {
                    wizardContext.contacts.sort(sortContacts);

                    initContacts = wizardContext.contacts.slice(0, 100);
                    txtFilter.val("");
                    card.el.find(".source").scrollTop(0).empty().append(addMoreTags(initContacts));
                });

                card.el.find(".source").on("scroll", function () {
                    var div = $(this);

                    if (div[0].scrollHeight - div[0].scrollTop == div[0].clientHeight && txtFilter.val() == "") {
                        var index = initContacts.length;
                        var sumIndex = wizardContext.contacts.length;
                        var newContacts;

                        if ((sumIndex - index) > 0) {
                            newContacts = wizardContext.contacts.slice(index, index + 100);
                            initContacts = initContacts.concat(newContacts);
                        } else return;

                        div.append(addMoreTags(newContacts));
                    }
                });
                //here 

                card.el.on("click", ".add", function () {
                    var ele = $(this);
                    var tagsinput = ele.closest(".tab-pane").attr("id");
                    var id = ele.parent(".tag").data("id");
                    var contacts = $('div[id="' + recipientType + '"]').find(".contacts");

                    if (tagsinput == "idcontacts") {
                        wizardContext.contacts = $.grep(wizardContext.contacts, function (ele, ind) {
                            return ele.IdContact !== id;
                        });
                    } else if (tagsinput == "idstatusgroups") {
                        wizardContext.statusgroups = $.grep(wizardContext.statusgroups, function (ele, ind) {
                            return ele.IdStatusGroup !== id;
                        });
                    } else if (tagsinput == "idgroups") {
                        wizardContext.groups = $.grep(wizardContext.groups, function (ele, ind) {
                            return ele.IdGroup !== id;
                        });
                    } else if (tagsinput == "idtaggroups") {
                        wizardContext.taggroups = $.grep(wizardContext.taggroups, function (ele, ind) {
                            return ele.IdTag !== id;
                        });
                    } else if (tagsinput == "idleadtypegroups") {
                        wizardContext.taggroups = $.grep(wizardContext.leadtypegroups, function (ele, ind) {
                            return ele.IdLeadType !== id;
                        });
                    }


                    if (contacts.length > 0 && contacts.find(".tag").attr("class") !== ele.closest(".tag").attr("class"))
                        contacts.find(".remove").trigger("click");
                    ele.removeClass("add").addClass("remove").find("i").removeClass("icon-circle-arrow-right").addClass("icon-remove-sign").end().parent(".tag").appendTo(contacts);
                    $(".wizard-modal-footer").find(".wizard-next").removeClass("disabled");

                });

                card.el.on("click", ".remove", function () {
                    var ele = $(this);
                    var id = ele.parent(".tag").data("id");
                    var name = $.trim(ele.parent(".tag").text());
                    var filter = " " + $.trim(txtFilter.val().toLowerCase());
                    var contacts = $('div[id="' + recipientType + '"]').find(".contacts");
                    var groupsource;

                    if (ele.parent(".tag").hasClass("statusgroup")) {
                        wizardContext.statusgroups.push({ IdStatusGroup: id, Name: name });
                        groupsource = $("#idstatusgroups").find(".groupsource");
                    } else if (ele.parent(".tag").hasClass("idgroup")) {
                        wizardContext.groups.push({ IdGroup: id, Name: name });
                        groupsource = $("#idgroups").find(".groupsource");
                    } else if (ele.parent(".tag").hasClass("taggroup")) {
                        wizardContext.taggroups.push({ IdTag: id, Name: name });
                        groupsource = $("#idtaggroups").find(".groupsource");
                    } else if (ele.parent(".tag").hasClass("leadtype")) {
                        wizardContext.leadtypegroups.push({ IdLeadType: id, Name: name });
                        groupsource = $("#idleadtypegroups").find(".groupsource");
                    } else {
                        wizardContext.contacts.push({ IdContact: id, Name: name });
                    }



                    if (recipientType == "contact") {
                        name = " " + name.toLowerCase();
                        //If the deleted tag matches search keyword or the keyword is empty, the tag will be moved back to search result box and display, otherwise it will be removed directly.
                        if (txtFilter.val() == "" || name.indexOf(filter) > -1) {
                            if ($("#idcontacts").find(".contact").length == 0) { $("#idcontacts").empty(); }
                            ele.removeClass("remove").addClass("add").find("i").removeClass("icon-remove-sign").addClass("icon-circle-arrow-right").end().parent(".tag").appendTo(".source");
                        } else ele.parent(".tag").remove();
                    } else {
                        ele.removeClass("remove").addClass("add").find("i").removeClass("icon-remove-sign").addClass("icon-circle-arrow-right").end().parent(".tag").appendTo(groupsource);
                    }

                    if (contacts.children(".tag").length == 0) $(".wizard-modal-footer").find(".wizard-next").addClass("disabled");
                });

            });

            wizardModal.cards["type"].on("selected", function (card) {
                if (card.el.find(".contacts .tag").length) {
                    $(".wizard-modal-footer").find(".wizard-next").removeClass("disabled");
                } else {
                    $(".wizard-modal-footer").find(".wizard-next").addClass("disabled");
                }

                card.wizard.el.find("input.icheck[value=" + recipientType + "]").iCheck("check");
                card.el.find('.recipient').hide();
                card.el.find('div[id="' + recipientType + '"]').show();
            });

            wizardModal.cards["confirm"].on("loaded", function (card) {

                api.setViewCache("duration", 0);
                card.el.find(".form_datetime").datetimepicker({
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

               
                if (!wizardDefaults.workflow["FixedDate"]) {

                    card.el.find(".form_datetime[name='StartDate']").datetimepicker("setDate", new Date());
                    card.el.find(".form_datetime[name='EndDate']").datetimepicker("setDate", new Date());

                    var setEndDate = function (startDate, duration) {
                        var endDate = new Date(startDate);
                        var minDate = new Date();
                        endDate.setDate(endDate.getDate() + duration);
                        minDate.setDate(minDate.getDate() + duration);
                        card.el.find(".form_datetime[name='EndDate']").datetimepicker("setDate", endDate);
                        card.el.find(".form_datetime[name='EndDate']").datetimepicker("setStartDate", minDate);
                    };
                    var setStartDate = function (endDate, duration) {
                        var startDate = new Date(endDate);
                        startDate.setDate(startDate.getDate() - duration);
                        card.el.find(".form_datetime[name='StartDate']").datetimepicker("setDate", new Date(startDate));
                    };
                    api.setViewCache("duration", wizardDefaults.workflow["CalculatedDuration"]);
                    console.log("duration " + wizardDefaults.workflow["CalculatedDuration"]);
                    setEndDate(card.el.find(".form_datetime[name='StartDate']").val(), wizardDefaults.workflow["CalculatedDuration"]);

                    card.el.on("change", ".form_datetime[name='StartDate']", function (e) {
                        //console.log(api.getViewCache("duration"));
                        setEndDate(card.el.find(".form_datetime[name='StartDate']").val(), api.getViewCache("duration"));
                    });
                    card.el.on("change", ".form_datetime[name='EndDate']", function (e) {
                        //console.log(api.getViewCache("duration"));
                        setStartDate(card.el.find(".form_datetime[name='EndDate']").val(), api.getViewCache("duration"));
                    });
                } else {
                   //We have no logic for fixedDate workflow yet. Right now the end date is not shown, and enddate is not returned     
                }
                

                $.uniform.update();


                card.el.on("click", ".popover", function () {
                    $(this).remove();
                });

            });


            wizardModal.cards["confirm"].on("selected", function (card) {
                //TODO: discuss if we need to make sure we are looking for controls in context of card.wizard
                //TODO: removed card from event params as it is not used.
                //var selectedIds = $("select[name='idcontacts']").val();
                wizard.disableNextButton();
                card.el.find("#confirm").html("<i class='icon-spinner icon-spin'></i>");
                //card.el.find("input[name='campaignname'], input[name='calendardate'], select[name='calendartime']").val("");
                card.el.find("input[name='calendardate'], select[name='calendartime']").val("");
                card.el.find("#campaign .col-sm-6, #calendar .col-sm-4").hide();
                card.el.find(".icheck").iCheck('uncheck');
                card.el.find(".popover").remove();
                $.uniform.update();


                var selectedIds;
                selectedIds = $.map(wizardModal.el.find(".contacts .tag.contact"), function (ele) {
                    return $(ele).data("id");
                });

                var selectedContacts = $.grep(wizardModal.contacts, function (contact) {
                    return ($.inArray(parseInt(contact.IdContact), selectedIds) > -1);
                });

                var selectedGroupIds;
                selectedGroupIds = $.map(wizardModal.el.find(".contacts .tag.idgroup"), function (ele) {
                    return $(ele).data("id");
                });

                var selectedGroups = $.grep(wizardModal.groups, function (group) {
                    return ($.inArray(group.IdGroup, selectedGroupIds) > -1);
                });

                var selectedStatusIds;
                selectedStatusIds = $.map(wizardModal.el.find(".contacts .tag.statusgroup"), function (ele) {
                    return $(ele).data("id");
                });

                var selectedStatusGroups = $.grep(wizardModal.statusgroups, function (group) {
                    return ($.inArray(group.IdStatusGroup, selectedStatusIds) > -1);
                });

                var selectedTagIds;
                selectedTagIds = $.map(wizardModal.el.find(".contacts .tag.taggroup"), function (ele) {
                    return $(ele).data("id");
                });

                var selectedTagGroups = $.grep(wizardModal.taggroups, function (group) {
                    return ($.inArray(group.IdTag, selectedTagIds) > -1);
                }).concat($.grep(wizardModal.predefinedtaggroups, function (group) {
                    return ($.inArray(group.IdTag, selectedTagIds) > -1);
                }));

                //console.log(selectedTagGroups);

                var selectedLeadTypesIds;
                selectedLeadTypesIds = $.map(wizardModal.el.find(".contacts .tag.leadtype"), function (ele) {
                    return $(ele).data("id");
                });
                var selectedLeadTypes = $.grep(wizardModal.leadtypegroups, function (group) {
                    return ($.inArray(group.IdLeadType, selectedLeadTypesIds) > -1);
                });



                api.getEmailRecipientsCount({ "contactType": wizardDefaults.contactType,
                    "idcontacts": selectedIds.join(","),
                    "idstatusgroups": selectedStatusIds.join(","),
                    "idgroups": selectedGroupIds.join(","),
                    "idtaggroups": selectedTagIds.join(","),
                    "idleadtypegroups": selectedLeadTypesIds.join(","),
                    "idagent": wizardModal.el.find("select[name=idagent]").val()

                }, function (response) {
                    //other controls on the wizard ui
                    if (response.Status) {
                        wizard.enableNextButton();

                        var confirmation = {
                            "contacts": selectedContacts,
                            "groups": selectedGroups,
                            "leadtypegroups": selectedLeadTypes,
                            "statusgroups": selectedStatusGroups,
                            "taggroups": selectedTagGroups,
                            "title": arrTitle[recipientType],
                            "type": wizardModal.Type,
                            "numberofrecipients": response.Data.count
                        };

                        confirmation.recipientConfirmation = function () {
                            return function (val, render) {
                                if (render(val) == 0) {
                                    return "Warning <span class='error'>Total number of recipients is 0</span> ";
                                }
                                else {
                                    return "<span class='error'>Total number of recipients is " + render(val) + "</span>";
                                }
                            };
                        };

                        $("#confirm").html(UIManager.getTemplate({
                            path: "misc/",
                            template: "confirmselected",
                            data: confirmation
                        }));
                    }

                });


            });

            wizardModal.cards["confirm"].on("validate", function (card) {

                var valid = true;
                var startDate = card.el.find("input[name=StartDate]");
                var endDate = card.el.find("input[name=EndDate]");

                card.el.find(".popover").remove();


                if (!startDate.val()) {
                    card.wizard.errorPopover(endDate, "Start date is required.");
                    valid = false;
                }

                if (!endDate.val()) {
                    card.wizard.errorPopover(endDate, "End date is required.");
                    valid = false;
                }


                return valid;
            });

            wizardModal.on("submit", function (w) {

                if (w.cards["confirm"].validate()) {
                    var data = wizardModal.getWizardFormData();
                    data = $.extend({}, { "dripmarketingworkflow": wizardDefaults.workflow["IdDripMarketingWorkflow"] }, data)

                    api.addDripRecipients(data, function (oResult) {
                        if (oResult.Status) {
                            w.submitSuccess();
                            w.hideButtons();
                            w.updateProgressBar(0);
                        } else {
                            w.submitFailure();
                            w.hideButtons();
                        }
                        UIManager.promptResult(oResult, "add recipient");
                        w.reset();
                        w.hide();
                        wizard.el.remove();
                        wizard = null;
                        //wizardContext = null; //contains ajax filters to load initialy into dropdowns
                        //initContacts = []; //array of contacts showed in the search result list.
                        if (callback) callback();
                    });
                } else {
                    w._submitting = false;
                    w.showButtons();
                    w.enableNextButton();
                    w.changeNextButton("Add", "btn wizard-next btn-green");
                }
            });

            wizardModal.on("reset", function (wizard) {
                $(".wizard-modal-footer").find(".wizard-next").removeClass("disabled");
                wizard.changeNextButton("Next", "btn wizard-next btn-green");
                $("#confirm").html("");
                $('input[name=recipients]:first-child').trigger('click');

                wizard.el.deserializeJSON({
                    idcontacts: (wizardContext.recipientType == 'contact') ? (wizardContext.recipient || []).split(",") : "",
                    idgroups: (wizardContext.recipientType == 'group') ? wizardContext.recipient || "" : "",
                    idstatusgroups: (wizardContext.recipientType == 'statusgroup') ? wizardContext.recipient || "" : "",
                    idtaggroups: (wizardContext.recipientType == 'idtaggroups') ? wizardContext.recipient || "" : "",
                    idleadtypegroups: (wizardContext.recipientType == 'idleadtypegroups') ? wizardContext.recipient || "" : ""

                });

                $.uniform.update();


            });

            return wizardModal;

        }

    };

});
