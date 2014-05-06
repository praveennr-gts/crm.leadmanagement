define(["uimanager", "api", "config", 'module'], function (UIManager, api, config, module) {
    return function (defaults) {
        var wizardContext = null; //contains ajax filters to load initialy into dropdowns

        var wizardDefaults = $.extend({},
            {
                leads: [],
                groups: [],
                statusgroups: [],
                templates: [{ id: 0, name: "Default"}],
                selectedListings: [],
                recipientType: 'lead',
                lead: "",
                title: "Drip Email"

            }, defaults);

        //Do we need callback? maybe customization for the callback? 
        this.showWizard = function (callback) {
            var wizard;


            if (wizardContext) {

                wizard = UIManager.getWizard("wizard-drip-email");
                //pass all settings to the wizard
                wizardContext = $.extend({}, wizardDefaults, wizardContext);
                wizard.leads = wizardContext.leads;
                wizard.groups = wizardContext.groups;
                wizard.statusgroups = wizardContext.statusgroups;
                wizard.templates = wizardContext.templates;
                wizard.selectedListings = wizardContext.selectedListings;
                wizard.recipientType = 'lead';

                wizard.show();

            } else { //first time initializing wizard

                api.getLeadsGroupsContacts({ "mode": 0 }, function (result) {
                    if (result.Status) {
                        wizardContext = {};
                        wizardContext.leads = result.Data.leads;
                        wizardContext.groups = result.Data.groups;
                        wizardContext.statusgroups = result.Data.statusgroups;
                        wizardContext = $.extend({}, wizardDefaults, wizardContext);
                        initDripEmailWizard(callback);
                    }
                });
            }



        };

        function initDripEmailWizard(callback) {

            var wizardModal = UIManager.loadWizard("wizard-drip-email", wizardContext);
            wizardContext = $.extend({}, wizardDefaults, wizardContext);
            wizardModal.leads = wizardContext.leads;
            wizardModal.groups = wizardContext.groups;
            wizardModal.statusgroups = wizardContext.statusgroups;
            wizardModal.templates = wizardContext.templates;
            wizardModal.selectedListings = wizardContext.selectedListings;
            var recipientType = wizardContext.recipientType;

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
                var idlistings = [];
                idlistings = wizardModal.selectedListings.map(function (listing) {
                    return listing.IdListing;
                });
                
                if (idlistings) {
                    data = $.extend(data, { "idlistings": idlistings.join(",") });
                }

                api.emailLeads(data, function (oResult) {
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
                    if (select.length == 0 && errorlabel.length == 0) return true;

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

            wizardModal.cards["type"].on("loaded", function (card) {
                var cb = function (e) {
                    $.each(card.wizard.el.find(".select-recipient"), function () {
                        if (config.isMobile) {
                            $(this).val("");
                            $(this).uniform.update();
                        } else
                            $(this).select2("val", "");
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
            });

            wizardModal.cards["recipients"].on("loaded", function (card) {
                $.each(card.el.find(".select-recipient"), function (ind, ele) {
                    $(ele).attr("multiple", (config.isMobile) ? false : true);
                    if (config.isMobile) {
                        $(ele).addClass("uniform").uniform();
                        $(ele).prepend($("<option value=''>" + $(ele).data("placeholder") + "</option>"));
                        $(ele).data("placeholder", "");
                        $(ele).val("");
                        $(this).uniform.update();
                    } else {
                        $(ele).select2({ placeholder: $(ele).data("placeholder") }).select2("val", "");
                    }

                });
            });

            wizardModal.cards["recipients"].on("selected", function (card) {
                card.el.find('.recipient').hide();
                card.el.find('h3.nav').text(arrTitle[recipientType]);
                card.el.find('div[id="' + recipientType + '"]').show();
            });

            wizardModal.on("reset", function (wizard) {
                $.each(wizard.cards, function (ind, card) {
                    card.el.find(".error").popover("destroy");
                });

                $("#confirm").html("");
                //this is to check the first radio button - why attr("checked", true); is not working ???
                $('input[name=recipients]:first-child').trigger('click');
                wizard.el.deserializeJSON({ idleads: "", idgroups: "", idstatusgroups: "", idtemplate: 0 });
                if (config.isMobile) {
                    $.uniform.update();
                } else
                    $(this).select2("val", "");

                $("textarea[name='Comments']").val("");

            });

            wizardModal.cards["confirm"].on("selected", function (card) {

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
                //var selectedListings = $.grep(wizardModal.listingsLookup, function (listing) { return ($.inArray(listing.IdListing, wizardModal.selectedListingIds) > -1); });

                var message = $.trim($("textarea[name='comments']").val());

                $("#confirm").html(UIManager.getTemplate({ path: "misc/", template: "confirmselected",
                    data: {
                        "showListings": (wizardModal.selectedListings) ? true : false,
                        "listings": wizardModal.selectedListings,
                        "leads": selectedLeads,
                        "groups": selectedGroups,
                        "statusgroups": selectedStatusGroups,
                        "title": arrTitle[recipientType],
                        "templates": selectedTemplate,
                        "message": message
                    }
                }));
            });

            wizardModal.show();
        }

    };

});
