define(["uimanager", "api", "config"], function (UIManager, api, config) {
    /* IRINA - short notes of usage

    Initializing Wizard options 
    {
        recipientType:  "lead",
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
                leads: [],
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

                wizard = UIManager.getWizard("wizard-drip-email");
                //pass all settings to the wizard
                wizardContext.selectedListings = options ? options.selectedListings : null;
                wizardContext = $.extend({}, wizardDefaults, wizardContext);
                wizard.leads = wizardContext.leads;
                wizard.groups = wizardContext.groups;
                wizard.statusgroups = wizardContext.statusgroups;
                wizard.templates = wizardContext.templates;
                wizard.selectedListings = wizardContext.selectedListings;
                wizard.recipientType = wizardContext.recipientType;
                wizard.recipient = wizardContext.recipient;
                wizard.show();
                wizard.setCard(getActiveCardIndex(wizard));

            } else { //first time initializing wizard

                api.getLeadsGroupsContacts({ "mode": 0 }, function (result) {
                    if (result.Status) {
                        wizardContext = {};
                        wizardContext.leads = result.Data.leads;
                        wizardContext.groups = result.Data.groups;
                        wizardContext.statusgroups = result.Data.statusgroups;
                        wizardContext = $.extend({}, wizardDefaults, wizardContext);
                        wizard = initDripEmailWizard(options ? options.callback:null);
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
                ind = 1;
                //2. moving to recipients if the recipients set
                if (wizardContext.recipient) {
                    ind = 2;
                    //3. moving to selected template if one is selected
                    if (wizardContext.template) {
                        ind = 3;
                        //4. confirmation
                        if (wizardContext.comments) {
                            ind = 4;
                        }
                    }

                }
            }
            return ind;
        }
        function initDripEmailWizard(callback) {

            var wizardModal = UIManager.loadWizard("wizard-drip-email", wizardContext);
            wizardContext = $.extend({}, wizardDefaults, wizardContext);
            wizardModal.leads = wizardContext.leads;
            wizardModal.groups = wizardContext.groups;
            wizardModal.statusgroups = wizardContext.statusgroups;
            wizardModal.templates = wizardContext.templates;
            wizardModal.selectedListings = wizardContext.selectedListings;
            var recipientType = wizardContext.recipientType || 'lead';

            var arrTitle = { "statusgroup": "Status Groups", "lead": "Leads", "group": "Contact Groups" };

            wizardModal.on("submit", function (wizard) {
                var form = $(".wizard-modal form");
                var data = form.serializeObject();
                var temp = data;
                $.each(temp, function (key, value) {
                    if (typeof (value) == "object")
                        data[key] = value.join(",");
                });
                //data = $.extend(data, { "idlistings": wizardModal.selectedListingIds.join(",") });
                var idlistings = null;
                if (wizardModal.selectedListings) {
                    idlistings = wizardModal.selectedListings.map(function (listing) {
                        return listing.IdListing;
                    });
                }

                if (idlistings) {
                    data = $.extend(data, { "idlistings": idlistings.join(",") });
                }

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

                    if (elecard.name == "recipients") {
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
                console.log(wizardContext.recipientType);
                card.wizard.el.find("input.icheck[value=" + wizardContext.recipientType + "]").iCheck("check");
            });

            wizardModal.cards["type"].on("loaded", function (card) {
                console.log(wizardContext.recipientType);
                console.log("type card is loaded");
                var cb = function (e) {
                    $.each(card.wizard.el.find(".select-recipient"), function () {
                        if (config.isMobile) {
                            $(this).val("");
                            $(this).uniform.update();
                        } else
                            $(this).select2("val", "").change();
                    });

                    var input = $(this).find("input");

                    if (e.type != "ifChanged") {
                        card.el.find("input").iCheck('uncheck');
                        input.iCheck('check');
                    }

                    recipientType = input.val();
                };

                card.el.on("click", ".reci-type", cb);
                card.el.on("ifChanged", ".reci-type", cb);

                //card.wizard.el.find("input.icheck[value=" + wizardContext.recipientType + "]").iCheck("check");

            });

            wizardModal.cards["recipients"].on("loaded", function (card) {
                console.log("recipients card is loaded");
                $.each(card.el.find(".select-recipient"), function (ind, ele) {
                    $(ele).attr("multiple", (config.isMobile) ? false : true);
                    var value = wizardContext.recipient || "";
                    if (config.isMobile) {
                        $(ele).addClass("uniform").uniform();
                        $(ele).prepend($("<option value=''>" + $(ele).data("placeholder") + "</option>"));
                        $(ele).data("placeholder", "");
                        $(ele).val(value);
                        $(this).uniform.update();
                    } else {
                        $(ele).select2({ placeholder: $(ele).data("placeholder") }).select2("val", value).change();
                    }

                });
            });

            wizardModal.cards["recipients"].on("selected", function (card) {
                console.log("recipients card is selected");
                card.el.find('.recipient').hide();
                card.el.find('h3.nav').text(arrTitle[recipientType]);
                card.el.find('div[id="' + recipientType + '"]').show();
            });

            wizardModal.cards["templates"].on("loaded", function (card) {
                console.log("templages card is loaded");
                var objTemplate = card.el.find("select[name='idtemplate']");
                objTemplate.val(wizardContext.template || "");
                objTemplate.uniform.update();
            });

            wizardModal.cards["message"].on("loaded", function (card) {
                console.log("message card is loaded");
                card.el.find("textarea[name='comments']").val(wizardContext.comments || "");
            });
            wizardModal.on("reset", function (wizard) {
                $.each(wizard.cards, function (ind, card) {
                    card.el.find(".error").popover("destroy");
                });

                $("#confirm").html("");

                $('input[name=recipients]:first-child').trigger('click');
                wizard.el.deserializeJSON({ idleads: (wizardContext.recipientType == 'lead') ? wizardContext.recipient || "" : "",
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
                var selectedLeadIds = $("select[name='idleads']").val();

                var selectedLeads = $.grep(wizardModal.leads, function (lead) {
                    return (config.isMobile) ? (lead.IdLead.toString() == selectedLeadIds) :
                    ($.inArray(lead.IdLead.toString(), selectedLeadIds) > -1);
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
                        "leads": selectedLeads,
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
