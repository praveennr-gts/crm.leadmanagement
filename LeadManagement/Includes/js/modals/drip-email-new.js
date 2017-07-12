define(["uimanager", "api", "config", "ckeditor-jquery"], function (UIManager, api, config) {
    /* IRINA - short notes of usage
    Initializing Wizard options 
    {
    recipientType:  "contact",
    recipient:      [valid id lead],
    templates:      [the array of [{id:..., name:...}] to load into templates dropdown],
    template:       [id of the selected template],
    type:           EmailTemplateTypeEnum.CUSTOMIZED or EmailTemplateTypeEnum.LISTINGS (at the moment),
     
    Recipients -  leads, leadgroups, statusgroups - are loaded when wizard is initialized - that part is not customizable
    
    showWizard (options)
    
    { callback:            [function to call after wizard is closed], 
    selectedListings:    [used on listingManager view to pass selected listings each time user used the drip email button]}   
    */

    return function (defaults) {
        var wizard = null; //wizard object return from either loadWizard or getWizard
        var wizardContext = null; //contains ajax filters to load initialy into dropdowns
        var initContacts = []; //array of contacts showed in the search result list.
        var myEditor = null; //ckeditor instance
        var wizardDefaults = $.extend({},
            {
                idlead: null,
                contacts: [],
                childcontacts: [],
                groups: [],
                statusgroups: [],
                templates: [{ id: 0, name: "Default", groupname: ""}],
                template: null,
                selectedListings: null,
                listingType: 'Listing',
                recipientType: null,
                recipient: null,
                body: null,
                title: "Send Email",
                type: 0,
                childContactsOnly: false,
                enableGTS: config.enableGTS,
                listingtype: ListingTypeEnum.ACTIVE,
                adminMode: (api.getUserType() == "Broker")
            }, defaults);
        var templateType = wizardDefaults.type;
        console.log(wizardDefaults);
        //data returned from preview - we will keep it for the last step and submit for .net processing
        //no render will be needed on .net 
        api.setViewCache("body", null);
        api.setViewCache("bodyNoContactRender", null);
        api.setViewCache("idRecords", null);
        api.setViewCache("totalRecipientsCount", null);
        this.showWizard = function (options, spinnerTarget, spinnerEle) {

            if (wizard) {

                if (wizard != {}) {
                    wizard.selectedListings = options ? options.selectedListings : null;
                    wizard.listingType = options ? options.listingType : null;
                    wizard.childcontacts = wizardContext.childcontacts;
                    wizard.recipientType = wizardContext.recipientType;
                    wizard.recipient = wizardContext.recipient;
                    wizard.show();
                    wizard.setCard(getActiveCardIndex());
                }
            }
            else { //first time initializing wizard

                wizard = {}; //prevent user double-click 
                api.getWizardContext({ "mode": 0, type: wizardDefaults.type, IdLead: wizardDefaults.idlead}, function (result) {
                    if (result.Status) {
                        wizardContext = {};
                        wizardContext.showGroups = (wizardDefaults.idlead) ? false : true;
                        wizardContext.contacts = result.Data.contacts;
                        wizardContext.groups = result.Data.groups;
                        result.Data.groups.forEach(function (group) {
                            if (group.Name == "Agent Private Group") {
                                group.Name = wizardDefaults.adminMode ? group.Name : group.Name.replace("Agent", api.getUserName() + "'s");
                            }                            
                        });
                        console.log(result.Data.groups);
                        wizardContext.statusgroups = result.Data.statusgroups;
                        wizardContext.agents = result.Data.agents;
                        wizardContext.taggroups = result.Data.taggroups;
                        wizardContext.predefinedtaggroups = result.Data.predefinedtaggroups;
                        wizardContext.leadtypegroups = result.Data.leadtypegroups;
                        wizardContext.tempgroups = result.Data.tempgroups;
                        wizardContext.templates = result.Data.templates;
                        wizardContext = $.extend({}, wizardDefaults, wizardContext);
                        wizard = initDripEmailWizard(options ? options.callback : null);
                        wizard.el.find(".modal-dialog").addClass("dripemail");
                        wizard.show();
                        wizard.setCard(getActiveCardIndex());
                    }
                }, spinnerTarget, spinnerEle);
            }
        };

        /* Utility functions */
        function getActiveCardIndex() {
            var ind = 0;
            if (wizardContext.recipientType) {
                ind = 0;
                //2. moving to recipients if the recipients set
                if (wizardContext.recipient) {
                    ind = 1;
                    //3. moving to selected template if one is selected
                    if (wizardContext.template) {
                        ind = 1;
                        //4. confirmation
                        if (wizardContext.body) {
                            ind = 2;
                        }
                    }

                }
            }
            return ind;
        }

        function addMoreTags(contactsArr) {
            var ele = "";
            for (var i = 0; i < contactsArr.length; i++) {
                ele += "<span data-id='" + contactsArr[i].IdContact + "' class='tag contact'><span>" + contactsArr[i].Name + "</span><a class='add' title='Adding tag'><i class='icon-circle-arrow-right'></i></a></span>";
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
            console.log(wizardContext);
            var wizardModal = UIManager.loadWizard("wizard-drip-email-new", wizardContext, { buttons: { submitText: "Send", submittingText: "Sending" } });
            //initialize the editor as soon as possible - even though we are not using it on the type card...
            myEditor = CKEDITOR.replace("body", {
                customConfig: '../ckeditor/config_simple.js'
            });
            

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
            wizardModal.templates = wizardContext.templates;
            wizardModal.selectedListings = wizardContext.selectedListings;

            var objTemplate = wizardModal.el.find("select[name='idtemplate']");           
            objTemplate.val(wizardContext.template || 0);
            objTemplate.uniform.update();

            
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

                var idlistings = null;
                if (wizardModal.selectedListings) { //should we use here this.selectedListings or wizardModal.selectedListings ?
                    idlistings = wizardModal.selectedListings.map(function (listing) {
                        return listing.IdListing;
                    });
                }

                if (idlistings) {
                    data = $.extend(data, { "idlistings": idlistings.join(",") });
                }

                var idcontacts;
                idcontacts = $.map(wizardModal.el.find(".contacts .tag.contact"), function (ele) {
                    return $(ele).data("id");
                });

                data = $.extend(data, { "idcontacts": idcontacts.join(",") });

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

                //data = $.extend(data, { "body": myEditor.getData() });
                //data = $.extend(data, { "body": api.getViewCache("body") });
                data = $.extend(data, { "body": api.getViewCache("bodyNoContactRender") });
                data = $.extend(data, { "idRecords": api.getViewCache("idRecords") });
                return data;
            };


            /* pre-select contact as recipients */
            wizardModal.preselectContact = function () {
                var allcontacts = [];
                if (wizardContext.childcontacts.length > 0) {
                    for (var i = 0; i < wizardContext.childcontacts.length; i++) {
                        allcontacts.push(wizardContext.childcontacts[i].IdContact);
                    }
                }
                allcontacts.push(wizardContext.recipient);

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
            wizardModal.el.find("#agents").hide();

            if (wizardContext.recipient) wizardModal.preselectContact();

            wizardModal.cards["type"].on("loaded", function (card) {
                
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
                            card.el.find("select[name=idagent]").select2();
                            card.el.find("#agents").show();
                        }
                    } else {
                        card.el.find("select[name=idagent]").val("");
                        $.uniform.update();
                        card.el.find("#agents").hide();
                    }


                };

                card.el.find("#addcontact-inline > button").on("click", function () {
                    //add growl for empty names?

                    var newContactContainer = card.el.find("#addcontact-inline > div");
                    newContactContainer.show();
                    $(this).hide();
                });
                card.el.find("#addcontact-inline .btn-add-contact").on("click", function () {
                    //add growl for empty names?
                    var name = card.el.find("#addcontact-inline .contact-name");
                    var email = card.el.find("#addcontact-inline .contact-email");

                    if (name.val() != "" && email.val()) {
                        api.addContact({ Email: email.val(), Name: name.val() }, function (response) {
                            if (response.Data.contact) {
                                var contactsContainer = $('div[id="' + recipientType + '"]').find(".contacts");
                                var contact = response.Data.contact;
                                var newContactEle = $("<span data-id='" + contact.IdContact + "' class='tag contact'><span>" + contact.Name + "</span><a class='remove' title='Adding tag'><i class='icon-remove-sign'></i></a></span>");
                                newContactEle.appendTo(contactsContainer);
                                card.el.find("#addcontact-inline > button").show();
                                name.val("");
                                email.val("");
                                card.el.find(".popover").remove();
                                card.el.find("#addcontact-inline > div").hide();
                                $(".wizard-modal-footer").find(".wizard-next").removeClass("disabled");
                            }
                        });
                    }

                });
                card.el.find("#childContacts .icheck").on("ifChanged", function () {
                    if ($(this).prop("checked")) {
                        wizardDefaults.childContactsOnly = true;
                    } else {
                        wizardDefaults.childContactsOnly = false;
                    }
                });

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
                card.el.find("#selectAll").click(function () {
                    console.log(wizardContext.adminMode);
                    if (wizardContext.adminMode) { return; }
                       
                    card.el.find(".reci-type .icheck[value='group']").trigger("ifClicked");
                    card.el.find("#group .contact").trigger("click");
                    
                    $.each(card.el.find("#idgroups .allowautoselect"),function (ind, group) {
                        $(group).trigger("click");
                    });
                    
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

            wizardModal.cards["templates"].on("selected", function (card) {
                
                //we will enable next button because we are not catching the event on the ckeditor ...
                wizard.enableNextButton();
            });

            wizardModal.cards["templates"].on("loaded", function (card) {
                
                //$(".wizard-modal-footer").find(".wizard-next").addClass("disabled");
                var objTemplate = card.el.find("select[name='idtemplate']");                
                objTemplate.on("change", function () {                    
                    
                    card.el.find(".popover").remove();
                    if ($(this).val() == 0) {
                        myEditor.setData("");
                        myEditor.updateElement();
                        wizard.el.find("input[name='campaignname']").val("[Blank] - " + getTodayDate().replace(/\//g, ""));
                        card.el.find("input[name='Subject']").val("");
                        card.el.find("input[name='DefaultCC']").val("");
                        card.el.find("input[name='DefaultBCC']").val("");
                        card.el.find("input[name='DefaultFrom']").val("");
                        wizardDefaults.type = templateType;
                        
                    } else {                        
                        api.getTemplate({ IdEmailTemplate: $(this).val() }, function (response) {
                            if (response.Status) {
                                var result = response.Data.template;
                                myEditor.setData(result.Body);
                                myEditor.updateElement();
                                wizard.el.find("input[name='campaignname']").val(result.Name + " - " + getTodayDate().replace(/\//g, ""));
                                card.el.find("input[name='Subject']").val(result.Subject);
                                card.el.find("input[name='DefaultCC']").val(result.DefaultCC);
                                card.el.find("input[name='DefaultBCC']").val(result.DefaultBCC);
                                card.el.find("input[name='DefaultFrom']").val(result.DefaultFrom);
                                wizardDefaults.type = result.IdEmailTemplateType;
                                
                                //--- we can add all the properties of the saved template 
                            }
                        });
                    }
                });

                objTemplate.trigger("change");                
               
                card.el.find("#advanced").click(function () {
                    card.el.find(".popover").remove();
                    if ($(this).hasClass("btn-hide")) {
                        card.el.find(".message").hide();
                        $(this).text("Show Editor").removeClass("btn-hide");
                    } else {
                        card.el.find(".message").show();
                        $(this).text("Hide").addClass("btn-hide");
                    }
                });

            });
            wizardModal.cards["templates"].on("validate", function (card) {

                var valid = true;
                card.el.find(".popover").remove();

                if (myEditor.getData() == "") {
                    //$(".wizard-modal-footer").find(".wizard-next").addClass("disabled");
                    card.wizard.errorPopover($("#advanced"), "Template content is empty. Please use  editor to update the template or choose another template.");
                    valid = false;
                }
                if (card.el.find(" input[name='Subject']").val() == "") {

                    card.wizard.errorPopover($("#subject"), "Subject is empty. Please update subject field.");
                    valid = false;
                }

                return valid;
            });
            wizardModal.cards["confirm"].on("loaded", function (card) {

                card.el.find(" input[name='calendardate'], select[name='calendartime']").val("");
                //card.el.find("input[name='campaignname'], input[name='calendardate'], select[name='calendartime']").val("");
                card.el.find("#campaign .col-sm-6, #calendar .col-sm-4").hide();
                $.uniform.update();

                card.el.find("input.icheck").on("ifChanged", function () {
                    var id = $(this).closest(".row").attr("id");

                    if ($(this).prop("checked")) {
                        if (id == "campaign") card.el.find("#campaign .col-sm-6").show();
                        else card.el.find("#calendar .col-sm-4").show();
                    } else {
                        if (id == "campaign") {
                            //card.el.find("input[name='campaignname']").val("");
                            card.el.find("#campaign .col-sm-6").hide();
                        } else {
                            card.el.find("input[name='calendardate'], select[name='calendartime']").val("");
                            card.el.find("#calendar .col-sm-4").hide();
                            $.uniform.update();
                        }
                    }
                });

                card.el.on("click", ".popover", function () {
                    $(this).remove();
                });

            });

            wizardModal.cards["preview"].on("selected", function (card) {

                var data = wizardModal.getWizardFormData();
                document.getElementById('previewer').contentWindow.document.body.innerHTML = "";
                wizard.disableNextButton();
                $("#preview-loader").html("<h3>Generating Preview <i class='icon-spinner icon-spin icon-large'></i></h3>");
                $("#preview-loader").show();
                api.previewTemplate($.extend({ "listingtype": wizardDefaults.listingtype, "type": wizardDefaults.type, "idlead":wizardDefaults.idlead,
                    "childContactsOnly": wizardDefaults.childContactsOnly
                }, data, { "body": myEditor.getData() }), null, null, function (result) {

                    if (result.Status) {
                        $("#preview-loader").fadeOut();
                        document.getElementById('previewer').contentWindow.document.body.innerHTML = result.Data.header + result.Data.body;

                        api.setViewCache("bodyNoContactRender", result.Data.bodyNoContactRender);
                        api.setViewCache("body", result.Data.body);
                        api.setViewCache("idRecords", result.Data.idRecords);
                        api.setViewCache("totalRecipientsCount", result.Data.totalRecipientsCount);
                        wizard.enableNextButton();

                    } else {
                        $("#preview-loader").html("<h3 style='color:red'>Error generating preview. Please contact technical support.</h3>");
                    }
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
                var selectedTemplate = $.grep(wizardModal.templates, function (item) { return item.id == $("select[name='idtemplate']").val(); });


                /*api.getEmailRecipientsCount({ "idcontacts": selectedIds.join(","),
                    "idstatusgroups": selectedStatusIds.join(","),
                    "idgroups": selectedGroupIds.join(","),
                    "idtaggroups": selectedTagIds.join(","),
                    "idleadtypegroups": selectedLeadTypesIds.join(","),
                    "idagent": wizardModal.el.find("select[name=idagent]").val(),
                    "childContactsOnly": wizardDefaults.childContactsOnly,
                    "idlead": wizardDefaults.idlead
                }, function (response) {
                    //other controls on the wizard ui
                    if (response.Status) {*/
                        wizard.enableNextButton();

                        var confirmation = {
                            "showListings": (wizardModal.selectedListings) ? "show" : "",
                            "listings": wizardModal.selectedListings,
                            "contacts": selectedContacts,
                            "groups": selectedGroups,
                            "leadtypegroups": selectedLeadTypes,
                            "statusgroups": selectedStatusGroups,
                            "taggroups": selectedTagGroups,
                            "title": arrTitle[recipientType],
                            "templates": selectedTemplate,
                            "type": wizardModal.Type,
                            "numberofrecipients": api.getViewCache("totalRecipientsCount")
                        };
                        if (api.getViewCache("totalRecipientsCount") > 5) {
                            $("#campaign .icheck").prop('checked', true);
                            $("#campaign .icheck").iCheck('update');
                            $("#campaign .icheck").trigger("ifChanged");

                        }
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
                    /*}

                });*/


            });

            wizardModal.cards["confirm"].on("validate", function (card) {

                var valid = true;
                var campaignname = card.el.find("input[name=campaignname]");
                var calendardate = card.el.find("input[name=calendardate]");
                var calendartime = card.el.find("select[name=calendartime]");

                card.el.find(".popover").remove();

                if (card.el.find("input[name=savecampaign]").prop("checked") && !campaignname.val()) {
                    card.wizard.errorPopover(campaignname, "Campaign name is required.");
                    valid = false;
                }

                if (card.el.find("input[name=schedulecalendar]").prop("checked")) {
                    if (!calendardate.val()) {
                        card.wizard.errorPopover(calendardate, "Calendar date is required.");
                        valid = false;
                    }

                    if (!calendartime.val()) {
                        card.wizard.errorPopover(card.el.find(".fixedWidth"), "Calendar time is required.");
                        valid = false;
                    }
                }

                return valid;
            });

            wizardModal.on("submit", function (w) {
                if (w.cards["confirm"].validate()) {
                    var data = wizardModal.getWizardFormData();
                    wizardModal.templatePreviewer = null;

                    api.emailLeads($.extend({ "type": wizardDefaults.type,
                        "childContactsOnly": wizardDefaults.childContactsOnly
                    }, data), function (oResult) {
                        if (oResult.Status) {
                            w.submitSuccess();
                            w.hideButtons();
                            w.updateProgressBar(0);
                        } else {
                            w.submitFailure();
                            w.hideButtons();
                        }
                        UIManager.promptResult(oResult, "send email");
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
                    w.changeNextButton("Send", "btn wizard-next btn-green");
                }
            });

            wizardModal.on("reset", function (wizard) {
                console.log("reset is triggered");
                $(".wizard-modal-footer").find(".wizard-next").removeClass("disabled");
                wizard.changeNextButton("Next", "btn wizard-next btn-green");
                $("#confirm").html("");
                $("#campaign .icheck, #calendar .icheck, #childContacts .icheck").prop('checked', false);

                wizard.el.find("input[name='campaignname'], input[name='calendardate'], select[name='calendartime']").val("");
                wizard.el.find("#campaign .col-sm-9, #calendar .col-sm-5").hide();
                $("#campaign .icheck, #calendar .icheck, #childContacts .icheck").iCheck('update');
                $('input[name=recipients]:first-child').trigger('click');

                wizard.el.deserializeJSON({
                    idcontacts: (wizardContext.recipientType == 'contact') ? wizardContext.recipient || "" : "",
                    idgroups: (wizardContext.recipientType == 'group') ? wizardContext.recipient || "" : "",
                    idstatusgroups: (wizardContext.recipientType == 'statusgroup') ? wizardContext.recipient || "" : "",
                    idtaggroups: (wizardContext.recipientType == 'idtaggroups') ? wizardContext.recipient || "" : "",
                    idleadtypegroups: (wizardContext.recipientType == 'idleadtypegroups') ? wizardContext.recipient || "" : "",
                    idtemplate: wizardContext.template || 0,
                    idagent: ""
                });

                $.uniform.update();

                $("select[name='idtemplate']").trigger("change");
                //$("select[name='idagent']").trigger("change");

                myEditor.setData(wizardContext.body || "");
                if (wizardContext.recipient) wizardModal.preselectContact();

            });

            return wizardModal;

        }

    };

});
