define(["mustache", "uimanager", "api", "config"], function (Mustache, UIManager, api, config) {
    var contactManager = {};
    var templatesLoaded = false;    
   
    var enableAgentContactGroup = (api.getUserType() == "Broker" || config.enableAgentContactGroup);
    var _modalstate = null;

    contactManager.open = function (target, addSpinner) { 
        _modalstate = target;
        if (addSpinner)
            target.append($("<span id='spinner'/>").append("<i class='icon-spinner icon-spin'></i>"));
    }
    contactManager.getState = function () { return _modalstate; }
    
    contactManager.showAddContactEditor = function (modalOptions, callback) {        
       
        loadExtraInfoTemplates();
        
        var leadMode = modalOptions["LeadMode"] || false;
        var vendor = modalOptions["Vendor"] || false;
        var adminMode = modalOptions["adminMode"] || false;
        var modalCallback = function (formData, modalComplete) {
            var newContact = $("#contactDetails");
            var info = getContactInfo(newContact);
            console.log(info);
            if (typeof (formData["LeadFlag"]) == "object") {
                formData["LeadFlag"] = formData["LeadFlag"].join(",");
            }
            var tempContactFlag = [];
            if (formData["EmailVerified"]) {
                tempContactFlag.push(formData["EmailVerified"])
            }
            if (formData["PhoneVerified"]) {
                tempContactFlag.push(formData["PhoneVerified"])
            }
            formData["ContactFlag"] = tempContactFlag.join(',');
            
            if (modalOptions.LeadMode) {
                if (formData["Email"] == "" || formData["Phone"] == "") {

                }
            }
            var tags = [];
            if (formData["Tag"].length > 0) {
                tags = formData["Tag"].split(",");
            }
            if (formData["LocationTag"]) {
                tags.push(formData["LocationTag"]);
            }
            console.log("tags" + tags.join(","));
            formData["Tag"] = tags.join(",");

            formData = $.extend(formData, { LeadMode: modalOptions.LeadMode, "extraInfo": JSON.stringify(info), "idparentcontact": modalOptions.idParentContact });
           
            api.addContact(formData, function (result) {
                modalComplete(result);
                if (callback) callback(formData, result);
            });
        };
        if (leadMode) {
            var flag = "";
            if (adminMode) {
                var temp = $.map(api.getLeadFlag(), function (ele) {
                    return ele.Value;
                });
                flag = temp.join();
            }
            var defaultLeadType = getValueByKey(api.getLeadType(), "Others") ||api.getLeadType()[0].Value;
            api.getAgents(function (result) {
                api.getReferralAgents({}, function (response) {
                    modalOptions = $.extend({}, modalOptions, {
                        "title": vendor ? "Add Vendor" : "Add Lead",
                        "showAgents": { agents: result },
                        "showReferralAgents": { referralAgents: response },
                        "LastActive": getTodayDate(),
                        "LeadStatus": vendor ? 2000 : api.getLeadStatus()[0].Value,
                        "LeadType": defaultLeadType,
                        "Flag": flag,
                        "idagent": "",
                        "showLeadFlag": adminMode ? { "leadflag": api.getLeadFlag(), "adminMode": true} : null
                    });
                    modalLoad(modalOptions, modalCallback, []);
                });

            });
        } else {
            api.getAgents(function (result) {
                var agents = $.extend(true, [], result);
                agents.unshift({ "Key": "", "Value": "[unassigned]" });
                modalOptions = $.extend({ }, modalOptions, {
                    "showAgents": { agents: agents },
                    "idagent": ""
                });
                
                modalLoad($.extend({ }, modalOptions), modalCallback, []);
            });

        }
    };


    contactManager.showEditLeadEditor = function (options, callback) {      
        var idLead = options["idlead"];
        var adminMode = options["adminMode"];
        var enableGTS = options["enableGTS"];

        loadExtraInfoTemplates();
        api.getLeadDetail({ idLead: idLead }, function (response) {
            api.getReferralAgents({}, function (result) {
                if (response.Status) {
                    var lead = response.Data.lead;
                    //console.log(lead);
                    var vendor = (lead.LeadStatus >= 2000);
                    var extraInfo = [];
                    try {
                        if (lead.ExtraInfo)
                            extraInfo = JSON.parse(lead.ExtraInfo);
                    } catch (err) {
                    }
                    var modalCallback = function (formData, modalComplete) {
                        var contactDetails = $("#contactDetails");
                        var info = getContactInfo(contactDetails);
                        //icheck multiple values are arrays, single value is string
                        var tags = [];
                        console.log(formData["Tag"]);
                        if (formData["Tag"].length > 0) {
                            tags = formData["Tag"].split(",");
                        }                       
                        if (formData["LocationTag"]) {
                            tags.push(formData["LocationTag"]);
                        }
                        console.log("tags" + tags.join(","));
                        formData["Tag"] = tags.join(",") ;
                        
                        if (typeof (formData["LeadFlag"]) == "object") {
                            formData["LeadFlag"] = formData["LeadFlag"].join(",");
                        }
                        var tempContactFlag = [];
                        if (formData["EmailVerified"]) {
                            tempContactFlag.push(formData["EmailVerified"])
                        }
                        if (formData["PhoneVerified"]) {
                            tempContactFlag.push(formData["PhoneVerified"])
                        }
                        formData["ContactFlag"] = tempContactFlag.join(',');

                        formData = $.extend({ "LeadFlag": "" }, formData, { "idcontact": lead.IdContact, "idlead": idLead, "LeadMode": true, "extraInfo": JSON.stringify(info) });
                        
                        api.updateContact(formData, function (result) {
                            if (result.Status) {
                                if (callback) callback(formData, result);
                            }
                            modalComplete(result);
                        });
                    };
                    
                    //GTS US_States locations tag
                                      
                    var modalOptions = $.extend({}, {
                        "title": vendor ? "Edit Vendor" : "Edit Lead",
                        "Name": lead.Name,
                        "Tag": lead.Tag,                        
                        "Email": lead.Email,
                        "Phone": lead.Phone,
                        "IdContactGroup": lead.IdContactGroup,
                        "IdEmailPreference": lead.IdEmailPreference,
                        "ChildContact": false,
                        "LeadMode": true,
                        "LeadType": lead.LeadType,
                        "LeadStatus": lead.LeadStatus,
                        "LeadStatusName": lead.LeadStatusName,
                        "Flag": lead.Flag,
                        "showAgents": null,
                        "showReferralAgents": { "referralAgents": result },
                        "showLeadFlag": { "leadflag": api.getLeadFlag(), "adminMode": adminMode },
                        "enableGTS": enableGTS,
                        "ContactFlag":lead.ContactFlag
                    });
                    //console.log("showEditLeadEditor");
                    //console.log(modalOptions);

                    modalLoad(modalOptions, modalCallback, extraInfo);
                }
            });
        });
    };
    contactManager.showEditContactEditor = function ( options, callback) {
        loadExtraInfoTemplates();
        var idContact = options["idContact"];
        api.getAgents(function (result) {
            var agents = $.extend(true, [], result);
            agents.unshift({ "Key": "", "Value": "[unassigned]" });
        
                api.getContact({ idcontact: idContact }, function (response) {
                    if (response.Status) {
                        var contact = response.Data.contact;
                        var extraInfo = [];
                        try {
                            if (contact.ExtraInfo)
                                extraInfo = JSON.parse(contact.ExtraInfo);
                        } catch (err) {
                        }

                        var modalCallback = function (formData, modalComplete) {
                            var contactDetails = $("#contactDetails");
                            var info = getContactInfo(contactDetails);
                            
                            
                            //console.log(formData.Tag);
                            if (formData.submittype == "delete") {
                                api.deleteContact({ "idcontact": idContact }, function (result) {
                                    modalComplete(result);
                                    if (result.Status)
                                        if (callback) callback(formData, event);
                                });
                            } else {
                                var tags = [];
                                if (formData["Tag"].length > 0) {
                                    tags = formData["Tag"].split(",");
                                }
                                if (formData["LocationTag"]) {
                                    tags.push(formData["LocationTag"]);
                                }
                                console.log("tags" + tags.join(","));
                                formData["Tag"] = tags.join(",");
                                
                                var tempContactFlag = [];
                                if (formData["EmailVerified"]) {
                                    tempContactFlag.push(formData["EmailVerified"])
                                }
                                if (formData["PhoneVerified"]) {
                                    tempContactFlag.push(formData["PhoneVerified"])
                                }
                                formData["ContactFlag"] = tempContactFlag.join(',');
                                formData = $.extend(formData, { "idcontact": idContact, "extraInfo": JSON.stringify(info) });
                                
                                api.updateContact(formData, function (result) {
                                    if (result.Status) {
                                        if (callback)
                                            callback(formData, result);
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
                            "ChildContact": contact.IdParentContact != 0,
                            "LeadMode": false,
                            "IdLead": -1,
                            "showAgents":  { agents: agents },
                            "idagent": contact.IdAgent,
                            "enableGTS": options["enableGTS"],
                            "ContactFlag":contact.ContactFlag
                            
                        });
                        

                        modalLoad(modalOptions, modalCallback, extraInfo);
                    }
                });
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
        
        
        var showTags = "";
        var locationTag = "";
        var tag = modalOptions["Tag"];
        if (tag && tag != "") {
            showTags = $.grep(tag.split(","), function (ele, ind) {
                return ele.indexOf("STATE:") == -1 && ele!=="";
            }).join(",");;

            var locationTag = $.grep(tag.split(","), function (ele, ind) {
                return ele.indexOf("STATE:") > -1;
            });

            locationTag = locationTag.length > 0 ? locationTag[0] : "";
        }
        modalOptions["LocationTag"] = locationTag;
        modalOptions["Tag"] = showTags;
       
        if(modalOptions["Email"] && modalOptions["ContactFlag"] && modalOptions["ContactFlag"].indexOf("EmailVerified")>-1 ){
            modalOptions['EmailVerified']="EmailVerified";
        }
        if (modalOptions["Phone"] && modalOptions["ContactFlag"] && modalOptions["ContactFlag"].indexOf("PhoneVerified") > -1) {
            modalOptions['PhoneVerified'] = "PhoneVerified";
        }
      
        modalOptions = $.extend({
            "Name": "",
            "Email": "",
            "Phone": "",
            "IdContactGroup": enableAgentContactGroup ? 0 : 5,
            "title": "Add Contact",
            "Tag": "",
            "LocationTag":"",
            "LeadMode": false,
            "showAgents": null,
            "PredefinedTagValues": api.getPredefinedTagValues(),
            "showLeadFlag": null,
            "enableGTS": false,
            "Flag": "",

        }, modalOptions);
        //console.log(modalOptions);

        api.getContactGroups({}, function (data) {
            var countries = $.extend([], COUNTRIES);
            countries.unshift({ "name": "Abidjan", "value": "ABIDJAN" });
            var gts_location_states = $.extend([], US_STATES);
            gts_location_states.push({ "name": "International", "value": "INT" });
            var modal = UIManager.loadModal('modal-contact',
                {
                    "contactgroup":  data,
                    "ChildContact": modalOptions.ChildContact,
                    "leadstatus": api.getLeadStatus(),
                    "enableGTS": modalOptions.enableGTS,
                    "LeadStatusName": modalOptions.LeadStatusName,
                    "leadtype": api.getLeadType(),
                    "LeadMode": modalOptions.LeadMode,
                    "showAgents": modalOptions.showAgents,
                    "showReferralAgents": modalOptions.showReferralAgents,
                    "showLeadFlag": modalOptions.showLeadFlag,
                    "showUnsubscribe": (modalOptions.IdEmailPreference != -1),
                    "countries": countries,
                    "US_STATES": gts_location_states,
                    "enableAgentContactGroup":enableAgentContactGroup
                }, modalOptions, modalCallback, true);

            modal.find(".otherpercentage").hide();
            modal.find(".unsubscribed").show();
            $("#unsubscribe").iCheck("uncheck");

            //console.log(api.getViewCache("tags"));
            if (!modal.loaded) {
                
                modal.on("change", "[name='Email']", function () {
                    $(".emailverified").iCheck("uncheck");
                });
                modal.on("change", "[name='Phone']", function () {
                    $(".phoneverified").iCheck("uncheck");
                });
                modal.on("ifChanged",".leadflag", function () {
                    if ($(this).prop("value") == "Company Lead" || $(this).prop("value") == "DBSIR" || $(this).prop("value") == "GGSIR") {
                        if($(this).prop("checked"))
                            $(".otherpercentage").show();
                        else 
                            $(".otherpercentage").hide();
                            $(".otherpercentage").find("[data-sid='othervalue']").val("");
                    } 
                });

                modal.on("ifChanged", "#Unsubscribe", function () {
                    if ($(this).prop("checked")) {
                        $("[name='IdEmailPreference']").val("-1");
                    } else {
                        $("[name='IdEmailPreference']").val("1");
                    }
                });
                modal.find(".btn-add").on("click.addMode", function (e) {
                   
                    var form = $(this).closest(".form-group");
                    var template = "#tpl_" + $(this).data("field");
                    form.append(Mustache.render($(template).html(), {})).find(".uniform").uniform();
                    if (form.find(".extra").length > 0) form.find(".btn-delete").show();
                    if (form.hasClass("deleting")) {
                        form.find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                    }
                    modal.find(".form_datetime").datetimepicker({
                    format: "yyyy-mm-dd",
                    autoclose: true,
                    startView: "month",
                    minView: "month",
                    maxView: "month",
                    todayBtn: true,
                    pickerPosition: "bottom-left"
                });
                    //e.preventDefault();
                    //e.stopPropagation();
                   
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

                var ajaxTagsSource = function (request, response) {
                    api.getTags(function (returndata) {
                        //lets not show

                        if (returndata.length > 0) {
                            //question - should we remove the assigned tags from suggest list?
                            
                            var temp = returndata.filter(function (ele) {
                               
                                return ele.Key.indexOf("STATE:") < 0 &&
                                       ele.Key != "" && $("input.tagsInput").val().split(",").indexOf(ele.Key.toUpperCase()) < 0 &&
                                       ele.Key.indexOf(request.term.toUpperCase()) > -1;
                            });
                          
                            
                            /* enter key fix
                            if (temp.length == 0) {
                                temp.push({ Value: request.term.toUpperCase(), Key: request.term.toUpperCase() });
                            }
                            */

                            response($.map(temp, function (item) {
                                return {
                                    label: item.Key,
                                    value: item.Key,
                                    id: item.Key
                                };
                            }));
                        }

                    }, modal.find("#loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
                };               
                modal.find(".autocomplete-tags").one("keydown", function (e) {
                    
                    modal.find(".autocomplete-tags").autocomplete({
                        source: ajaxTagsSource,
                        select: function (e, ui) {
                            $("input.tagsInput").addTag(ui.item.value, { focus: false, unique: true});
                            $(this).val(null);
                            return false;
                        },
                        appendTo: "#tagSuggest"
                    });
                    modal.find(".autocomplete-tags").one("autocompletesearch", function () {
                        modal.find(".autocomplete-tags").autocomplete("option", "source", ajaxTagsSource);
                    });
                    
                });
                modal.find("input").on("keydown", function (e) {

                    if ((e.which || e.keyCode) === 13) {

                        if ($(e.currentTarget).hasClass("autocomplete-tags")) {
                            $("input.tagsInput").addTag($(this).val(), { focus: false, unique: true });
                            $(this).val(null);
                            return false;
                        }
                        e.stopPropagation();

                    }
                });
            }
            //lead unsubscribe initialization

            if (modalOptions.showLeadFlag) {
                modal.find(".leadflag").iCheck("uncheck");
                var adminMode = modalOptions.showLeadFlag["adminMode"];
                var allflags = modalOptions.showLeadFlag["leadflag"]; //account all flags 
                var arrLeadFlags = modalOptions.Flag.split(","); //lead flag
                $.each(arrLeadFlags, function (ind, ele) {
                    var foundflag = allflags.filter(function (f) {
                        return f.Value == ele;
                    });
                    if (foundflag.length > 0) {
                        if (adminMode) {

                            modal.find("[value='" + foundflag[0].Value + "']").iCheck("check");
                            
                            if (foundflag[0].Value == "Company Lead") {
                                
                                if ($(".otherpercentage").length > 0) {
                                    $(".otherpercentage").show();                                    
                                }
                            }
                            
                        } else {
                            //var matches = foundflag[0].Value.match(/\b(\w)/g);
                            //var acronym = matches.join('');
                            modal.find("#LeadFlag").append("<label class='label " + foundflag[0].Key + "'>" + foundflag[0].Value + "</label>");
                        }
                    }
                });
            }

            modalInit(modal, extraInfo);

            //if (modalOptions.IdEmailPreference == -1) modal.find(".unsubscribed").show();
            //else modal.find(".unsubscribed").hide();

            modal.modal("show");            
            modal.find(".tagsinput input").attr("disabled", true);
            $("#spinner").remove();
            _modalstate = null;

        });

    }

    function modalInit(modal, extraInfo) {
        modal.find(".btn-green").removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");
        modal.find(".deleting").removeClass("deleting").end().find(".btn-delete").hide();
        modal.find(".extra").remove();

       
        //custom logic for mauritius idwebsite=487 countries 
        //$("#countries").val("MUS");
        //$.uniform.update();

        modal.find("[name='LeadType']").val()
        $.uniform.update();

        try {
            $.each(extraInfo, function (ind, ele) {
                ele.ptSelected = function () {
                    return function (val) {
                        return (ele.phonetype == val) ? "selected" : "";
                    };
                };

                //custom logic for custom modal idwebsite=513
                if (ele.control == "other" && (ele.othername == "salesdate" ||
                                                ele.othername == "startdate" ||
                                                  ele.othername == "enddate")) {
                    modal.find(".form-group-sales").find("input[value='" + ele.othername + "']").closest(".edit").find("[data-sid='othervalue']").val(ele.othervalue);
                }
                //custom logic for custom modal idwebsite = 288
                else if (ele.control == "other" && ele.othername == "referralpercentage") {
                    modal.find(".otherpercentage").find("input[value='" + ele.othername + "']").closest(".edit").find("[data-sid='othervalue']").val(ele.othervalue);

                    if (modal.find("#LeadFlag").length > 0) {
                        modal.find("#LeadFlag").append(" <label class='label label-red'>" + ele.othervalue + "%" + "</label>");
                    }

                }
                //custom logic for mauritius idwebsite=487 countries 
                else if (ele.control == "other" && ele.othername == "othercountry") {
                    $("#countries").val(ele.othervalue);
                    $.uniform.update();
                }
                //custom logic for mauritius idwebsite=487 referralAgent 
                else if (ele.control == "other" && ele.othername == "otherreferralagents") {
                    $("#referralagents").val(ele.othervalue);
                    $.uniform.update();
                }
                //common logic for othername
                else {

                    var template = $("#tpl_" + ele.control).text();
                    var html = Mustache.render(template, ele);
                    modal.find(".btn-add[data-field='" + ele.control + "']").closest(".form-group").append(html).find(".uniform").uniform().end().find(".btn-delete").show();

                }
            });

        }
        catch (err) {
            console.log(err);
        }

        if (modal.find(".address").length === 0) {
            modal.find(".btn-add[data-field='address']").trigger("click");
            modal.find(".btn-add[data-field='address']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
        }

        if (modal.find(".birthday").length === 0) {
            modal.find(".btn-add[data-field='birthday']").trigger("click");
            modal.find(".btn-add[data-field='birthday']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
            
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

        newContact.find(".birthday").each(function () {
            var control = $.extend($(this).serializeObjectById(), { "control": "birthday" });
            if (control.birthday)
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

        //custom logic for custom modal idwebsite=513
        //custom logic for custom modal idwebsite=288
        var customExtraInfos = [".othersales", ".otherpercentage", ".country", ".otheragent", ".otherReferralAgent"];

        for (var i = 0; i < customExtraInfos.length; i++) {
            var cl = customExtraInfos[i];
            newContact.find(cl).each(function () {
                var other = $.extend($(this).serializeObjectById(), { "control": "other" });
                if (other.othervalue !== '') {
                    other.othername = other.othername;
                    info.push(other);
                }
            });
        }
        return info;
    };

    return contactManager;
});
