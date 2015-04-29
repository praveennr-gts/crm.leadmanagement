define(["mustache", "uimanager", "api"], function (Mustache, UIManager, api) {
    var contactManager = {};
    var templatesLoaded = false;


    contactManager.showAddContactEditor = function (modalOptions, callback) {
        loadExtraInfoTemplates();
        api.getPredefinedTagValues({}, function (predefinedTags) {

            var modalCallback = function (formData, modalComplete) {
                var newContact = $("#contactDetails");
                var info = getContactInfo(newContact);
                formData = $.extend(formData, { LeadMode: modalOptions.LeadMode, "extraInfo": JSON.stringify(info), "idparentcontact": modalOptions.idParentContact });
                api.addContact(formData, function (result) {
                    modalComplete(result);
                    console.log(result);
                    if (callback) callback(formData, result);
                });

            };
            if (modalOptions.LeadMode) {
                modalOptions.title = "Add Lead";
            }
            modalLoad($.extend({}, modalOptions, { "PredefinedTagValues": predefinedTags }), modalCallback, []);
        });

    };

    contactManager.showEditContactEditor = function (idContact, callback, options) {

        loadExtraInfoTemplates();

        api.getContact({ idcontact: idContact }, function (response) {
            if (response.Status) {
                var contact = response.Data.contact;
                var extraInfo = [];
                try {
                    if (contact.ExtraInfo)
                        extraInfo = JSON.parse(contact.ExtraInfo);
                } catch (err) {
                    // potential ExtraInfo serialization bug
                    // ignore all Extrainfo.
                }

                var modalCallback = function (formData, modalComplete) {
                    var contactDetails = $("#contactDetails");
                    var info = getContactInfo(contactDetails);
                    //TODO: Brian said to remove the delete button... let's see where this functionality is being used...
                    if (formData.submittype == "delete") {
                        api.deleteContact({ "idcontact": idContact }, function (result) {
                            modalComplete(result);
                            if (result.Status)
                                if (callback) callback(formData, event);
                        });
                    } else {
                        formData = $.extend(options, formData, { "idcontact": idContact, "extraInfo": JSON.stringify(info) });
                        //TODO: if IdLead is there then the module is in LeadMode - can we make that assumption?
                        api.updateContact(formData, function (result) {
                            if (result.Status) {
                                if (callback) callback(formData, result);
                            }
                            modalComplete(result);
                        });
                    }


                };

                var modalOptions = $.extend({}, {
                    "title": "Edit Contact",
                    "Name": contact.Name,
                    "Tag": contact.Tag,
                    "Email": contact.Email,
                    "Phone": contact.Phone,
                    "IdContactGroup": contact.IdContactGroup,
                    "IdEmailPreference": contact.IdEmailPreference,
                    "PredefinedTagValues": contact.PredefinedTagValues,
                    "ChildContact": contact.IdParentContact != 0,
                    "LeadMode": false,
                    "IdLead": -1
                }, options);
                if (modalOptions.LeadMode) {
                    modalOptions.title = "Edit Lead";
                }
                console.log(modalOptions);
                modalLoad(modalOptions, modalCallback, extraInfo);
            }


        });

    };

    //private 
    function loadExtraInfoTemplates() {
        //load only once
        if (!templatesLoaded) {
            var templates = UIManager.getTemplate({ path: "misc/", template: "extrainfo" });
            $("body").append(templates);
            templatesLoaded = true;
        }
    }

    function modalLoad(modalOptions, modalCallback, extraInfo) {

        modalOptions = $.extend({
            "Name": "",
            "Email": "",
            "Phone": "",
            "IdContactGroup": 0,
            "title": "Add Contact",
            "Tag": "",
            "LeadMode": false,
            "IdLead": -1,
            showAgents: null,
            idagent: ""
        }, modalOptions);

        console.log(modalOptions);


        api.getContactGroups({}, function (data) {
            var modal = UIManager.loadModal('modal-contact',
                { "contactgroup": data,
                    "ChildContact": modalOptions.ChildContact,
                    "leadstatus": api.getLeadStatus(),
                    "leadtype": api.getLeadType(),
                    "LeadMode": modalOptions.LeadMode,
                    "showAgents": modalOptions.showAgents
                }, modalOptions, modalCallback, true);
            if (!modal.loaded) {
                modal.on("click.addMode", ".btn-add", function () {
                    var form = $(this).closest(".form-group");
                    var template = "#tpl_" + $(this).data("field");
                    form.append(Mustache.render($(template).html(), {})).find(".uniform").uniform();
                    if (form.find(".extra").length > 0) form.find(".btn-delete").show();
                    if (form.hasClass("deleting")) {
                        form.find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                    }
                });

                modal.on("click.deleteMode", ".btn-delete", function () {
                    var form = $(this).closest(".form-group");
                    if (!form.hasClass("deleting")) {
                        $(this).removeClass("btn-red").addClass("btn-green").find("i").removeClass("icon-pencil").addClass("icon-ok");
                        form.addClass("deleting").find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                    } else {
                        $(this).removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");
                        form.removeClass("deleting").find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
                    }
                });

                modal.on("click.deleteCell", ".icon-remove-sign", function () {
                    var form = $(this).closest(".form-group");
                    if (form.find(".extra").length == 1)
                        form.removeClass("deleting").find(".btn-delete").hide().removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");

                    $(this).closest(".extra").remove();
                });
            }
            modalInit(modal, extraInfo);

            if (modalOptions.IdEmailPreference == -1) modal.find(".unsubscribed").show();
            else modal.find(".unsubscribed").hide();

            modal.modal("show");
        });

    }

    function modalInit(modal, extraInfo) {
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

        if (modal.find(".address").length === 0) {
            modal.find(".btn-add[data-field='address']").trigger("click");
            modal.find(".btn-add[data-field='address']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
        }

        if (modal.find(".other").length === 0) {
            modal.find(".btn-add[data-field='other']").trigger("click");
            modal.find(".btn-add[data-field='other']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
        }
    };

    function getContactInfo(newContact) {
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
            if (address.address1 || address.address2 || address.city || address.state || address.zip || address.country) {

                info.push(address);
                info.filter(function (a) {
                    return a;
                });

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
    };

    return contactManager;
});
