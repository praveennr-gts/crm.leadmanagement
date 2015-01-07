define(["mustache","uimanager", "api"], function (Mustache, UIManager, api) {
    return function(defaults) {
        //defaults?
        
        api.getContactGroups({ }, function(data) {
            $(".modal[data-type='contact']").remove();
            var modal = UIManager.loadModal('modal-contact', { "title": "Add Contact", "contactgroup": data });
        });
        
        //BRIAN - questions how can we insure that templates are appended only once?
        if($("body").find('#tpl_*').length==0) {
            console.log("only once");
            var templates = UIManager.getTemplate({ path: "misc/", template: "extrainfo" });
            $("body").append(templates);
        }
       
        this.showAddContactEditor = function(options) {
            var idParentContact = options.idParentContact;
            var modal = UIManager.getModal(
                'modal-contact',
                { "Name": "", "Email": "", "Phone": "", "IdContactGroup": 0, "title": "Add Contact", "Tag": "", IdEmailPreference:1 },
                function (formData, modalComplete) {
                    var newContact = $("#contactDetails");
                    var info = getContactInfo(newContact);
                    formData = $.extend(formData, { "extraInfo": JSON.stringify(info), "idparentcontact": idParentContact });
                    api.addContact(formData, function (result) {
                        modalComplete(result);
                        if(options.callback) options.callback(formData, result);
                    });

                });
                configContactModal(modal, []);
                if (contact.IdEmailPreference == -1) modal.find(".unsubscribed").show();
                else modal.find(".unsubscribed").hide();
            modal.modal("show");
        };
        this.showEditContactEditor = function(options) {
            //to edit existing contact pass idcontact
            
            api.getContact({ idcontact: options.IdContact }, function (contact) {
                    try {
                        if (contact.ExtraInfo)
                        extraInfo = JSON.parse(contact.ExtraInfo);
                    } catch (err) {
                        // potential ExtraInfo serialization bug
                        // ignore all Extrainfo.
                    }
                    var modal = UIManager.getModal(
                        'modal-contact',
                        { title: "Edit Contact", 
                            "Name": contact.Name,
                            "Tag": contact.Tag, 
                            "Email": contact.Email,
                            "Phone": contact.Phone, 
                            "IdContactGroup": contact.IdContactGroup,
                            "IdEmailPreference": contact.IdEmailPreference
                        },
                        function (formData, modalComplete) {
                            var contactDetails = $("#contactDetails");
                            var info = getContactInfo(contactDetails);

                            formData = $.extend(formData, { "idcontact":  options.IdContact, "extraInfo": JSON.stringify(info) });
                            api.updateContact(formData, function (result) {
                                if (result.Status) {
                                    if(options.callback) options.callback(formData, result);
                                }
                                modalComplete(result);
                            });

                        });
                        configContactModal(modal, extraInfo);
                        if (contact.IdEmailPreference == -1) modal.find(".unsubscribed").show();
                        else modal.find(".unsubscribed").hide();
                    modal.modal("show");
                    
            });
        };
    
    function getContactInfo  (newContact) {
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
        };
       

    };
});


