define(["mustache", "uimanager", "api", "mobile", "backbone"], function (Mustache, UIManager, api, mobile) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.contactContext = null;
            this.idContact = options.idContact;

            this.init();
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "contactdetail", data: options }));

            UIManager.formatView(this);
            this.loadContactData();
            return this;
        },

        events: {
            "click #toolBar #btn_edit": "processContact",
            "click #btn_delete": "deleteContact"
        },
        init: function () {
            api.getContactGroups({}, function (data) {
                UIManager.loadModal('modal-contact', { "title": "Edit Contact", "contactgroup": data });

                $("#contactGroups").find(".btn-group").empty();
                $("#moveGroup").find(".btn-group").empty();

                var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="title">All</span><i class="icon-group"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
                $.each(data, function (ind, ele) {
                    r += '<li><a data-status="' + ele.Key + '"><i class="icon-check-empty"></i>' + ele.Value + '</a></li>';
                });
                r += '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li></ul></div>';

                var s = '<div class="btn-group"><button class="btn btn-default dropdown-toggle disabled" data-toggle="dropdown"><i class="icon-folder-open"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
                $.each(data, function (ind, ele) {
                    s += '<li><a data-status="' + ele.Key + '">' + ele.Value + '</a></li>';
                });

                $("#contactGroups").append(r).find(".title").hide();
                $("#moveGroup").append(s);
                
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

            });
        },
       
        deleteContact: function () {
            var params = $.extend({}, { idcontact: this.idContact });
            api.deleteContact(params, function (result) {
                if (result.Status) {
                    UIManager.promptResult(result, "Contact has been deleted");
                    setTimeout(function () { UIManager.navigateTo("contactmanager"); }, 500);
                } else {
                    UIManager.promptResult(result, "Error deleting contact.");
                }
            });
        },

        loadContactData: function () {
            api.getContact({ idcontact: this.idContact }, $.proxy(function (result) {
                //we keep the original data for lookup
                this.contactContext = result;
                var extraInfo = [];
                if (result.ExtraInfo)
                    extraInfo = JSON.parse(result.ExtraInfo);

                $.each(extraInfo, function (ind, ele) {
                    switch (ele.control) {
                        case "phone":
                            {
                                result.ExtraInfoPhones = $.grep(extraInfo, function (o) {
                                    return o.control == "phone";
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
                        case "address":
                            {
                                //TODO: add function to render the address nicely 
                                //if some of the address values are missed 
                                result.ExtraInfoAddresses = $.grep(extraInfo, function (o) {
                                    return o.control == "address";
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
                var contacthtml = UIManager.getTemplate({ path: "misc/", template: "contact", data: result });
                $("#dataContact").html(contacthtml);
            }, this));
        },
        processContact: function (e) {
            var id = this.idContact;
            var extraInfo = [];
            if (this.contactContext.ExtraInfo)
                extraInfo = JSON.parse(this.contactContext.ExtraInfo);

            var loadContactData = $.proxy(this.loadContactData, this);
            var getContactInfo = $.proxy(this.getContactInfo, this);
            var modal = UIManager.getModal(
                'modal-contact',
                { "Name": this.contactContext.Name, "Email": this.contactContext.Email, "Phone": this.contactContext.Phone, "IdContactGroup": this.contactContext.IdContactGroup },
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
            modal.modal("show");
        },
        getContactInfo: function (newContact) {
            var info = [];

            newContact.find(".phone").each(function () {
                var control = $.extend($(this).serializeObjectById(), { "control": "phone" });
                if (control.phone)
                    info.push(control);
            });

            newContact.find(".email").each(function () {
                var control = $.extend($.extend($(this).serializeObjectById(), { "control": "email" }));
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
                if (other.othervalue != '') {
                    other.othername = other.othername || "Other";
                    info.push(other);
                }
            });

            return info;
        },
        configContactModal: function (modal, extraInfo) {
            modal.find(".icon-remove-sign").remove().end().find(".address").removeClass("extra").end().find(".edit").removeClass("edit").addClass("firstadd");

            modal.find(".btn-delete").hide();

            // Reset Logic
            modal.find(".phone").remove();
            modal.find(".email").remove();
            modal.find(".other").remove();
            modal.find(".address").remove();

            // Apply Values
            $.each(extraInfo, function (ind, ele) {
                ele.ptSelected = function () {
                    return function (val, render) {
                        return (ele.phonetype == val) ? "selected" : "";
                    };
                };
                var template = $("#tpl_" + ele.control).text();
                var html = Mustache.render(template, ele);

                modal.find(".btn-add[data-field='" + ele.control + "']").closest(".form-group").append(html).find(".uniform").uniform();
                modal.find(".btn-add[data-field='" + ele.control + "']").closest(".form-group").find(".btn-delete").show();

            });

            // PlaceHolder Logic
            if (modal.find(".address").length == 0) {
                modal.find(".btn-add[data-field='address']").trigger("click");
                modal.find(".btn-add[data-field='address']").closest(".form-group").find(".btn-delete").hide();
            }

            if (modal.find(".other").length == 0) {
                modal.find(".btn-add[data-field='other']").trigger("click");
                modal.find(".btn-add[data-field='other']").closest(".form-group").find(".btn-delete").hide();
            }
        },
    });
});