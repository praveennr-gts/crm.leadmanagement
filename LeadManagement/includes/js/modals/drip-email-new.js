define(["uimanager", "api", "config"], function (UIManager, api, config) {
    /* IRINA - short notes of usage

    Initializing Wizard options 
    {
    recipientType:  "contact",
    recipient:      [valid id lead],
    templates:      [the array of [{id:..., name:...}] to load into templates dropdown],
    template:       [id of the selected template],
    type:           EmailTemplateTypeEnum.CUSTOMIZED or EmailTemplateTypeEnum.LISTINGS (at the moment),
    comments:       "If  custom template contains {{MESSAGE}} token the text in this box will be replaced with this token"
    } 
    Recipients -  leads, leadgroups, statusgroups - are loaded when wizard is initialized - that part is not customizable
    
    showWizard (options)
    
    { callback:            [function to call after wizard is closed], 
    selectedListings:    [used on listingManager view to pass selected listings each time user used the drip email button]} 
   
    */
    return function (defaults) {
        var wizardContext = null; //contains ajax filters to load initialy into dropdowns

        var wizardDefaults = $.extend({},
            {
                contacts: [],
                groups: [],
                statusgroups: [],
                templates: [{ id: 0, name: "Default"}],
                template: null,
                selectedListings: null,
                recipientType: null,
                recipient: null,
                comments: null,
                title: "Drip Email",
                type: 0
            }, defaults);

        this.showWizard = function (options) {
            var wizard;
            if (wizardContext) {

                wizard = UIManager.getWizard("wizard-drip-email-new");
                //pass all settings to the wizard
                wizardContext.selectedListings = options ? options.selectedListings : null;
                wizardContext = $.extend({}, wizardDefaults, wizardContext);
                wizard.contacts = wizardContext.contacts;
                wizard.groups = wizardContext.groups;
                wizard.statusgroups = wizardContext.statusgroups;
                wizard.templates = wizardContext.templates;
                wizard.selectedListings = wizardContext.selectedListings;
                wizard.recipientType = wizardContext.recipientType;
                wizard.recipient = wizardContext.recipient;
                wizard.show();

                //wizard.setCard(getActiveCardIndex(wizard));

            } else { //first time initializing wizard

                api.getLeadsGroupsContacts({ "mode": 0 }, function (result) {
                    if (result.Status) {
                        wizardContext = {};
                        wizardContext.contacts = result.Data.contacts;
                        wizardContext.groups = result.Data.groups;
                        wizardContext.statusgroups = result.Data.statusgroups;
                        wizardContext = $.extend({}, wizardDefaults, wizardContext);
                        wizard = initDripEmailWizard(options ? options.callback : null);
                        wizard.el.find(".modal-dialog").addClass("dripemail");
                        wizard.show();
                        var ind = getActiveCardIndex(wizard);
                        wizard.setCard(ind);
                    }
                });
            }
        };
        function getActiveCardIndex(wizard) {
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
                        if (wizardContext.comments) {
                            ind = 2;
                        }
                    }

                }
            }
            return ind;
        }
        function initDripEmailWizard(callback) {

            var wizardModal = UIManager.loadWizard("wizard-drip-email-new", wizardContext);
            wizardContext = $.extend({}, wizardDefaults, wizardContext);
            wizardModal.contacts = wizardContext.contacts;
            wizardModal.groups = wizardContext.groups;
            wizardModal.statusgroups = wizardContext.statusgroups;
            wizardModal.templates = wizardContext.templates;
            wizardModal.selectedListings = wizardContext.selectedListings;
            wizardModal.previewWindow = null;
            wizardModal.getWizardFormData = function () {
                //returns form data for submission or for preview template
                var form = $(".wizard-modal form");
                var data = form.serializeObject();
                var temp = data;
                $.each(temp, function (key, value) {
                    if (typeof (value) == "object")
                        data[key] = value.join(",");
                });
                //data = $.extend(data, { "idlistings": wizardModal.selectedListingIds.join(",") });
                var idlistings = null;
                console.log(wizardModal);
                console.log(this);
                console.log($(this));
                if (wizardModal.selectedListings) {
                    idlistings = wizardModal.selectedListings.map(function (listing) {
                        return listing.IdListing;
                    });
                }

                if (idlistings) {
                    data = $.extend(data, { "idlistings": idlistings.join(",") });
                }

                return data;
            };

            var recipientType = wizardContext.recipientType || 'contact';

            var arrTitle = { "contact": "Contacts", "group": "Groups" };

            wizardModal.on("submit", function (wizard) {

                var data = wizardModal.getWizardFormData();

                wizardModal.templatePreviewer = null;
                api.emailLeads($.extend({ "type": wizardDefaults.type }, data), function (oResult) {
                    if (oResult.Status) {
                        wizard.submitSuccess();
                        wizard.hideButtons();
                        wizard.updateProgressBar(0);
                    } else {
                        wizard.submitFailure();
                        wizard.hideButtons();
                    }
                    UIManager.promptResult(oResult, "drip email");
                    wizard.reset();
                    wizard.hide();
                    if (callback) callback();
                });
            });


            $.each(wizardModal.cards, function (ind, card) {
                //return;
                var errorlabel = card.el.find(".error");

                card.on("validate", function (elecard) {
                    //ok validation is here

                    var result = true;
                    var select;

                    if (elecard.name == "type") {
                        select = elecard.el.find("#" + recipientType).find("select");
                    } else {
                        select = elecard.el.find("select");
                    }
                    //for elements of the card that will not require validation
                    if (select.length === 0 && errorlabel.length === 0) return true;

                    var values = select.val();
                    if (!values) {
                        elecard.wizard.errorPopover($(errorlabel), $(errorlabel).data("prompt"));
                        result = false;
                    }

                    return result;
                });

                card.el.find("select").on("change", function () {
                    errorlabel.popover("destroy");
                });


            });

            wizardModal.cards["type"].on("selected", function (card) {
                card.wizard.el.find("input.icheck[value=" + wizardContext.recipientType + "]").iCheck("check");
                card.el.find('.recipient').hide();
                card.el.find('div[id="' + recipientType + '"]').show();
            });
            wizardModal.cards["type"].on("loaded", function (card) {

                var cb = function (e) {
                    //reset the scrolling on ."source contacts"

                    var inputRadio = $(this).find("input[type='radio']");

                    if (e.type != "ifChanged") {
                        card.el.find("input").iCheck('uncheck');
                        input.iCheck('check');
                    }

                    recipientType = inputRadio.val();
                    card.el.find('.recipient').hide();
                    card.el.find('div[id="' + recipientType + '"]').show();
                };

                card.el.on("click", ".reci-type", cb);
                card.el.on("ifChanged", ".reci-type", cb);


                //set the filter and endless (continous) scroll bar...?
                var txtFilter = card.el.find("#filter");
                card.el.find("#search").click(function () {
                    var source = card.el.find(".source.contacts");

                    var tags = source.children(".tag").map(function () {
                        var text = $(this).text().toLowerCase();
                        if (text.indexOf(txtFilter.val().toLowerCase()) > -1) {
                            $(this).show();
                        } else {
                            $(this).hide();
                        }
                    });
                });

            });

            wizardModal.cards["templates"].on("loaded", function (card) {
                console.log("templages card is loaded");
                var objTemplate = card.el.find("select[name='idtemplate']");
                objTemplate.val(wizardContext.template || "");
                objTemplate.uniform.update();

                card.el.find("textarea[name='comments']").val(wizardContext.comments || "");

                card.el.find("#preview").click(function () {
                    var data = wizardModal.getWizardFormData();
                    api.previewTemplate($.extend({ "type": wizardDefaults.type }, data), function (result) {
                        window.open('', 'Previwer', "width=800, height=900, scrollbars=yes").document.body.innerHTML = result;
                    });

                });

            });

            wizardModal.on("reset", function (wizard) {
                $.each(wizard.cards, function (ind, card) {
                    card.el.find(".error").popover("destroy");
                });

                $("#confirm").html("");

                $('input[name=recipients]:first-child').trigger('click');
                wizard.el.deserializeJSON({ idcontacts: (wizardContext.recipientType == 'contact') ? wizardContext.recipient || "" : "",
                    idgroups: (wizardContext.recipientType == 'group') ? wizardContext.recipient || "" : "", idstatusgroups: (wizardContext.recipientType == 'statusgroup') ? wizardContext.recipient || "" : "", idtemplate: wizardContext.template ? wizardContext.template : 0
                });
                if (config.isMobile) {
                    $.uniform.update();
                } else
                    $(this).select2("val", (wizardContext.recipient || "")).change();

                $("textarea[name='comments']").val(wizardContext.comments || "");

            });

            wizardModal.cards["confirm"].on("selected", function () {
                //TODO: discuss if we need to make sure we are looking for controls in context of card.wizard
                //TODO: removed card from event params as it is not used.
                var selectedIds = $("select[name='idcontacts']").val();

                var selectedContacts = $.grep(wizardModal.contacts, function (contact) {
                    return (config.isMobile) ? (contact.IdContact.toString() == selectedIds) :
                    ($.inArray(contact.IdContact.toString(), selectedIds) > -1);
                });
                var selectedGroupIds = $("select[name='idgroups']").val();
                var selectedGroups = $.grep(wizardModal.groups, function (group) {
                    return (config.isMobile) ? (group.IdGroup.toString() == selectedGroupIds) :
                         ($.inArray(group.IdGroup.toString(), selectedGroupIds) > -1);
                });

                var selectedStatusIds = $("select[name='idstatusgroups']").val();
                var selectedStatusGroups = $.grep(wizardModal.statusgroups, function (group) {
                    return (config.isMobile) ? (group.IdStatusGroup.toString() == selectedStatusIds) :
                         ($.inArray(group.IdStatusGroup.toString(), selectedStatusIds) > -1);
                });

                var selectedTemplate = $.grep(wizardModal.templates, function (item) { return item.id == $("select[name='idtemplate']").val(); });

                var message = $.trim($("textarea[name='comments']").val());
                //TODO: check if the comments are set to default comments then do not pass them... or maybe there is some
                //property on the text area I can use?
                $("#confirm").html(UIManager.getTemplate({ path: "misc/", template: "confirmselected",
                    data: {
                        "showListings": (wizardModal.selectedListings) ? "show" : "",
                        "listings": wizardModal.selectedListings,
                        "contacts": selectedContacts,
                        "groups": selectedGroups,
                        "statusgroups": selectedStatusGroups,
                        "title": arrTitle[recipientType],
                        "templates": selectedTemplate,
                        "message": message,
                        "type": wizardModal.Type
                    }
                }));
            });

            return wizardModal;

        }

    };

});
