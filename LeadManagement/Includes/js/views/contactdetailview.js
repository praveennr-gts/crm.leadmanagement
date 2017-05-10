define(["mustache", "uimanager",  "config", "addonmanager", "modals/contact-manager", "api", "backbone"], function (Mustache, UIManager, config, AddonManager, contactManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("contactContext", null);
                api.setViewCache("idContact", options.id);
                api.setViewCache("addon", addon);
                me.render(options);
            });


        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "contactdetail", data: options }));

            this.init();
            this.loadContactData();
            UIManager.formatView(this);

            return this;
        },

        events: {
            "click #toolBar #btn_edit": "editContact",
            "click #btn_delete": "deleteContact",
            "click #btn_convertToLead": "convertToLead",
            "click #btn_leadDetails": "navigateToLead"
        },

        init: function () {
            $("#btn_delete").parent().hide();
            $("#btn_convertToLead").parent().hide();
            $("#btn_leadDetails").parent().hide();
        },

        deleteContact: function () {
            var params = $.extend({}, { idcontact: api.getViewCache("idContact") });
            var modal = UIManager.loadModal('modal-delete', { "title": "Delete Contact", prompt: "Delete user contact?" }, {},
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
                console.log(response);
                if (response.Status) {
                    var result = response.Data.contact;
                    //we keep the original data for lookup
                    try {
                         if (result.Tag) {
                            result.Tag = result.Tag.split(",").filter(function (t) {
                                return t != "";
                            }).join(",");
                        }   
                    }catch (ex) {
                        //do nothing
                    }
                    result.EmailVerified = result.Email && result.ContactFlag.indexOf("EmailVerified") > -1;
                    result.PhoneVerified = result.Phone && result.ContactFlag.indexOf("PhoneVerified") > -1;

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

                                        if (control.othername.toLowerCase() == "referralpercentage") {
                                            result.ReferralPercentage = control.othervalue;
                                        }
                                        result.ExtraInfoOther = $.grep(extraInfo, function (o) {
                                            return o.control == "other" && o.control.othername.toLowerCase() != "referralpercentage";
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
            //check if Phone or Email created
            if (api.getViewCache("contactContext")["Phone"] == "" && api.getViewCache("contactContext")["Email"] == "") {
                Growl.error({ title: "Error", text: "To Convert To Lead we require either phone or email. Please edit contact first." });
                return;
            }
            api.convertContactToLead({ IdContact: api.getViewCache("idContact") }, function (result) {
                if (result.Status) {
                    Growl.success({ title: "Success", text: "Success converting to lead. " });
                    window.setTimeout(function () { UIManager.navigateTo("LeadDetail", { id: result.Data.idLead }); }, 2000);
                } else {
                    Growl.error({ title: "Error", text: result.Message });
                }
            });
        },
        editContact: function (e) {
            if (contactManager.getState() != null) return;
            contactManager.open($(e.currentTarget).find("span"), true);
            var callback = $.proxy(this.loadContactData, this);
            api.getTags(function (tags) {               
                contactManager.showEditContactEditor({ enableGTS: config.enableGTS, idContact: api.getViewCache("idContact") }, callback);
            });           

        }

    });
});