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

            });

            /* Add & Delete Contact Fields */
            $("body").on("click.addMode", ".btn-add", function () {
                var form = $(this).closest(".form-group");
                var template = "#tpl_" + $(this).data("field");
                form.append(Mustache.render($(template).html(), {})).find(".uniform").uniform();
                if (form.hasClass("deleting")) {
                    form.find(".icon-remove-sign").show();
                    form.find(".edit").css("width", "90%");
                }
            });

            $("body").on("click.deleteMode", ".btn-delete", function () {
                var form = $(this).closest(".form-group");
                if (form.has(".extra").length > 0) {
                    if (!form.hasClass("deleting")) {
                        $(this).removeClass("btn-red").addClass("btn-green").find("i").removeClass("icon-minus").addClass("icon-ok");
                        form.addClass("deleting").find(".icon-remove-sign").show();
                        form.find(".edit").css("width", "90%");
                    } else {
                        $(this).removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-minus");
                        form.removeClass("deleting").find(".icon-remove-sign").hide();
                        form.find(".edit").css("width", "100%");
                    }
                }
            });

            $("body").on("click.deleteCell", ".icon-remove-sign", function () {
                var form = $(this).closest(".form-group");
                if (form.find(".extra").length == 1)
                    form.removeClass("deleting").find(".btn-delete").removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-minus");

                $(this).closest(".extra").remove();
            });
            /* End of Add & Delete Contact Fields */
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
                                result.ExtraInfoAddresses = $.grep(extraInfo, function (o) {
                                    return o.control == "address";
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
            var modal = UIManager.getModal(
                'modal-contact',
                { "Name": this.contactContext.Name, "Email": this.contactContext.Email, "Phone": this.contactContext.Phone, "IdContactGroup": this.contactContext.IdContactGroup },
                function (formData, modalComplete) {
                    var newContact = $("#contactDetails");
                    var info = [];
                    
                    newContact.find(".phone").each(function () {
                        info.push($.extend($(this).serializeObjectById(), { "control": "phone" }));
                    });
                    newContact.find(".email").each(function () {
                        info.push($.extend($(this).serializeObjectById(), { "control": "email" }));
                    });
                    newContact.find(".address").each(function () {
                        info.push($.extend($(this).serializeObjectById(), { "control": "address" }));
                    });
                    formData = $.extend(formData, { "idcontact": id, "extraInfo": JSON.stringify(info) });
                    api.updateContact(formData, function (result) {
                        if (result.Status) {
                            //reload the table 
                            loadContactData();
                        }
                        modalComplete(result);
                    });

                });

            $.each(extraInfo, function (ind, ele) {
                ele.ptSelected = function () {
                    return function (val, render) {
                        return (ele.phonetype == val) ? "selected" : "";
                    };
                };

                var template = $("#tpl_" + ele.control).text();
                var html = Mustache.render(template, ele);
                modal.find(".btn-add[data-field='" + ele.control + "']").closest(".form-group").append(html).find(".uniform").uniform();
                //$(".form-group-" + ele.control).append(html).find(".uniform").uniform();

            });
            //if address is not set lets display by default
            if(modal.find(".address").length == 0) {
                modal.find(".btn-add[data-field='address']").trigger("click");
            }
            
            modal.modal("show");


        }
    });
});