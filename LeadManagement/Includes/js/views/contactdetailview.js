define(["mustache", "uimanager", "api", "backbone"], function (Mustache, UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("contactContext", null);
            api.setViewCache("idContact", options.id);
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "contactdetail", data: options }));

            this.init();
            this.loadContactData();
            UIManager.formatView(this);

            return this;
        },

        events: {
            "click #toolBar #btn_edit": "processContact",
            "click #btn_delete": "deleteContact",
            "click #btn_convertToLead": "convertToLead",
            "click #btn_leadDetails": "navigateToLead"
        },

        init: function () {
            $("#btn_delete").parent().hide();
            $("#btn_convertToLead").parent().hide();
            $("#btn_leadDetails").parent().hide();

            api.getContactGroups({}, function (data) {
                UIManager.loadModal('modal-contact', { "title": "Edit Contact", "contactgroup": data });
            });

            /* Add & Delete Contact Fields */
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
            /* End of Add & Delete Contact Fields */
        },

        deleteContact: function () {
            var params = $.extend({}, { idcontact: api.getViewCache("idContact") });
            var modal = UIManager.loadModal('modal-delete-contact', { "title": "Delete Contact" }, {},
                function (formData, modalComplete) {
                    api.deleteContact(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            setTimeout(function () { UIManager.navigateTo("contactmanager"); }, 500);
                        }
                    });
                }
            );
            modal.modal("show");
        },
        navigateToLead: function () {
            var idlead = api.getViewCache("contactContext").IdLead;
            UIManager.navigateTo("LeadDetail", { id: idlead });
        },
        loadContactData: function () {
            api.getContact({ idcontact: api.getViewCache("idContact") }, function (response) {
                if (response.Status) {
                    var result = response.Data.contact;
                    console.log(result);
                    //we keep the original data for lookup
                    api.setViewCache("contactContext", result);
                    if (result.IdLead != -1) {
                        $("#btn_leadDetails").parent().show();
                    } else {
                        $("#btn_delete").parent().show();
                        $("#btn_convertToLead").parent().show();
                    }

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
                                                                return "Mobile";
                                                            }
                                                        case "1":
                                                            {
                                                                return "Home";
                                                            }
                                                        case "2":
                                                            {
                                                                return "Work";
                                                            }
                                                        default:
                                                            return "Phone";
                                                    }
                                                };
                                            };
                                        });
                                    }
                                case "email":
                                    {
                                        result.ExtraInfoEmails = $.grep(extraInfo, function (o) {
                                            return o.control == "email";
                                        });

                                        break;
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

                    result.EmailPreference = (result.IdEmailPreference == -1) ? true : false;
                    result.displayName = function () {
                        return function (val, render) {
                            return render(val) ? render(val) : "[no name]";
                        };
                    };
                    var contacthtml = UIManager.getTemplate({ path: "misc/", template: "contact", data: result });
                    $("#dataContact").html(contacthtml).find(".tip").tooltip();
                }


            });
        },
        convertToLead: function () {
            api.convertContactToLead({ IdContact: api.getViewCache("idContact") }, function (result) {
                if (result.Status) {
                    Growl.success({ title: "Success", text: "Success converting to lead. " });
                    window.setTimeout(function () { UIManager.navigateTo("LeadDetail", { id: result.Data.idLead }); }, 2000);
                } else {
                    Growl.error({ title: "Error", text: result.Message });
                }
            });
        },
        processContact: function () {
            var id = api.getViewCache("idContact");
            var extraInfo = [];
            var loadContactData = $.proxy(this.loadContactData, this);
            var getContactInfo = $.proxy(this.getContactInfo, this);

            try {
                if (api.getViewCache("contactContext").ExtraInfo)
                    extraInfo = JSON.parse(api.getViewCache("contactContext").ExtraInfo);
            } catch (err) {
                // potential ExtraInfo serialization bug
                // ignore all Extrainfo.
            }

            var modal = UIManager.getModal(
                'modal-contact',
                { "Name": api.getViewCache("contactContext").Name, "Tag": api.getViewCache("contactContext").Tag, "Email": api.getViewCache("contactContext").Email, "Phone": api.getViewCache("contactContext").Phone, "IdContactGroup": api.getViewCache("contactContext").IdContactGroup },
                function (formData, modalComplete) {
                    var contact = $("#contactDetails");
                    var info = getContactInfo(contact);
                    formData = $.extend(formData, { "idcontact": id, "extraInfo": JSON.stringify(info) });

                    api.updateContact(formData, function (result) {
                        if (result.Status) {
                            //reload the table 
                            loadContactData();
                        }
                        modalComplete(result);
                    });

                });

            this.configContactModal(modal, extraInfo);

            if (api.getViewCache("contactContext").IdEmailPreference == -1) modal.find(".unsubscribed").show();
            else modal.find(".unsubscribed").hide();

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
            try {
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
            } catch (err) {
                console.log(err);
            }

            // PlaceHolder Logic
            if (modal.find(".address").length === 0) {
                modal.find(".btn-add[data-field='address']").trigger("click");
                modal.find(".btn-add[data-field='address']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
            }

            if (modal.find(".other").length === 0) {
                modal.find(".btn-add[data-field='other']").trigger("click");
                modal.find(".btn-add[data-field='other']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
            }
        }

    });
});