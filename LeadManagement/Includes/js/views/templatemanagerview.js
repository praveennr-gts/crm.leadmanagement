define(["mustache", "uimanager", "addonmanager", "config", "api", "modals/drip-email-new", "modals/upload-manager", "modals/generate-template", "backbone", "templateStudio"], function (Mustache, UIManager, AddonManager, config, api, dripEmail, publicUpload, generateTemplate) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;
            
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("selectedTemplates", []);
                api.setViewCache("idEmailTemplateType", IdEmailTemplateTypeEnum[options["id"]]);
                api.setViewCache("referer", "templatemanager/" + options["id"]);
                api.setViewCache("upload", new publicUpload({ IdFileType: FileTypeEnum.MEDIA }));
                me.render(options);
            });
            api.setViewCache("IdWebsite", null);
        },

        render: function (options) {
            options.isMobile ? this.renderMobile(options) : this.renderBrowser(options);
            return this;
        },

        events: {
            "click #toolBar #btnAdd": "addTemplate",
            "click .btn-edit-template": "editTemplate",
            "click #groupAdd": "processTemplateGroup",
            "change .icheck": "inputCheck",
            "click .js-move-to": "moveGroup",
            "click .btn-clone-template": "cloneTemplate",
            //"click .btn-template-detail, .btn-edit-template": "navigateToDetail",
            "click .btn-template-detail": "navigateToDetail",
            "click #btn_drip": "dripEmailWizard",
            "keyup .search-temp": "searchTemplate",
            "keyup  .js-search-themes": "searchThemes",
            "click  .js-select-theme": "selectTheme" 
            //"click #btn_associate": "setAssociation"
        },

        getTemplates: function () {
            var el = this.$el;
            var me = this;
            var initGroups = $.proxy(this.initGroups, this);
            api.getTemplates({ Type: api.getViewCache("idEmailTemplateType") }, function (response) {
                var isAdminMode = (api.getUserType() == "Broker");
                if (response.Status) {
                    var result = response.Data.templates;                    
                    var i = 0;
                    if (!config.enableGTS) {
                        $.each(result, function (ind, template) {
                            template.DefaultFromName = template.DefaultFromName.replace("<crm@gabriels.net>", "");

                        });
                    } 
                    api.setViewCache("tempatesLookup", result);
                    var data = (api.getViewCache("referer") == "templatemanager/company_themes") ? {
                        "company": true
                    } : {
                        "company": false,
                        "showAddButton": (api.getViewCache("idEmailTemplateType")==20) && api.getViewCache("addon").showAddTemplateButton(isAdminMode),
                        "templates": result,
                        "wrapped": function () {
                            return function (text, render) {
                                return render(text).split(" ")[0];
                            };

                        },
                        "checked": function () {
                            return function (text, render) {
                                if (render(text) == "Y") return '<span class="label label-green">SHARED</span>';
                                else return "";
                            };
                        },
                        "showquickedit": function () {
                            return function (text, render) {
                                if (render(text) == "Y") return '<button class="btn-edit-template btn btn-blue">Quick Edit</button>';
                                else return "";
                            };
                        },
                        "studio": function () {
                            if (result[i].UseTemplateStudio == "Y") {
                                i += 1;
                                return true;
                            } else {
                                i += 1;
                                return false;
                            }
                        },
                        "referer": api.getViewCache("referer")
                    };

                    el.html(UIManager.getTemplate({
                        "template": "templatemanager",
                        "data": data
                    }));

                    templateStudio.getThemes(api.getViewCache("IdWebsite"), 'company', function(themes){
                        $(".js-themes-placeholder").replaceWith(Mustache.render($('.js-theme-thumbnail').html(), { "themes": themes }));
                        api.setViewCache("themes", themes);
                    });                   

                    if (api.getViewCache("idEmailTemplateType") > 20){
                        $(".js-filter-group").hide();
                        $(".js-filter-move").hide();
                    };

                    initGroups();
                    UIManager.formatView(me);

                    //trigger change event on the real input
                    $(".js-template-thumb .iCheck-helper").on('click', function () {
                        $(this).prev().trigger("change");
                    });
                }
            });
        },

        renderBrowser: function (options) {
            var me = this;
            this.getTemplates();
            
            var initGroups = $.proxy(this.initGroups, this);
            api.getEmailTemplateGroups({}, function (response) {
                if (response.Status) {
                    api.setViewCache("templateGroups", response.Data.templateGroups);
                    
                    if (api.getViewCache("idEmailTemplateType") == 20) {
                        initGroups();
                        api.getViewCache("addon").setDefaultTemplateGroup();
                    } 
                    UIManager.formatView(me);
                    var modal = UIManager.loadModal('modal-template-edit', { templateGroups: api.getViewCache("templateGroups") });
                    if (!modal.loaded) {
                        modal.find(".uniform").uniform();
                    };
                    var modal = UIManager.loadModal('modal-template', { templateGroups: api.getViewCache("templateGroups") });
                    //trigger change event on the real input
                    $(".js-template-thumb .iCheck-helper").on('click', function () {
                        $(this).prev().trigger("change");
                    });

                }
            });
            api.setViewCache("IdWebsite", options.UserDetail.IdWebsite);

            $("body").on("refresh.publicUpload", function (e) {
                api.getViewCache("upload").getFiles();
            });
            
            api.getAgentContactInfo({}, function (response) {
                if (response.Status) {
                    api.setViewCache('agentData', response.Data.agentContactInfo);
                }
            });
        },

        moveGroup: function (e) {
            var idEmailTemplateGroup = $(e.currentTarget).data("status");
            var data = api.getViewCache("selectedTemplates"); // ex [242, 292, 255]
            var params = $.extend({ "IdEmailTemplates": data.join(",") }, { "IdEmailTemplateGroup": idEmailTemplateGroup });
            var updateCount = $.proxy(this.updateCount, this);
            var getTemplates = $.proxy(this.getTemplates, this);

            api.moveEmailTemplateGroup(params, function (result) {

                if (result.Status) {
                    api.setViewCache("selectedTemplates", []);
                    updateCount();
                    getTemplates();
                    UIManager.promptResult({ Status: true }, "Templates move");
                }
            });
        },

        dripEmailWizard: function () {

            if (!this.wizardDripEmail) {
                var tempTemplates = [];
                $.each(api.getViewCache("tempatesLookup"), function (ind, template) {
                    tempTemplates.push({ "id": template.IdEmailTemplate, "name": template.Name });
                });
                console.log({
                    templates: tempTemplates,
                    type: api.getViewCache("idEmailTemplateType"),
                    comments: "",
                    childContactsOnly: false
                });
                this.wizardDripEmail = new dripEmail(
                                            { templates: tempTemplates,
                                                type: api.getViewCache("idEmailTemplateType"),
                                                comments: "",
                                                childContactsOnly: false
                                            });
               
            }
            this.wizardDripEmail.showWizard(null, $("#btn_drip > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
        },

        renderMobile: function (options) {
            //TODO
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).closest(".template").data("id");
            console.log(e.ctrlKey && !config.isMobile);
            if (e.ctrlKey && !config.isMobile) return;
            UIManager.navigateTo("TemplateDetail", { id: id, referer: api.getViewCache("referer") }, e.ctrlKey);
        },

        addTemplate: function () {
            generateTemplate.render(api.getViewCache("IdWebsite"), "create");
        },

        editTemplate: function (e) {
            var isAdminMode = (api.getUserType() == "Broker");
            var id = $(e.currentTarget).closest(".template").data("id");
            //get the template data from the template lookup
            var editTemplate = $.grep(api.getViewCache("tempatesLookup"), function (template) {
                return template.IdEmailTemplate == id;
            });

            var getTemplates = $.proxy(this.getTemplates, this);

            var modal = UIManager.getModal(
                'modal-template-edit',
                $.extend({ title: "Edit Template", isAdminMode: isAdminMode }, editTemplate[0]),
                function (formData, modalComplete) {
                    var params = $.extend({ IdEmailTemplate: id, IsShared: isAdminMode && $('.isShared').prop('checked') ? "Y" : "N" }, formData);
                    //validation on defaultfromname field
                    if (!config.enableGTS) {
                        if (!(params["DefaultFromName"] == "" || /^[0-9a-zA-Z\s]*$/.test(params["DefaultFromName"]))) {
                            $("#defaultFrmName").validationEngine('showPrompt', 'Only letters, numbers and space for DefaultFromName field. ', 'load');
                            return;
                        }

                        if (params["DefaultFromName"] != "") {
                            params["DefaultFromName"] += " <crm@gabriels.net>";
                        }

                    }
                    console.log(params);

                    api.updateTemplate(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            getTemplates();
                        }
                    });
                });
            if (isAdminMode) {
                modal.find('.icheck').prop('checked', editTemplate[0].IsShared == "Y");
                modal.find('.icheck').iCheck('update');
            }
            $.uniform.update();
            modal.modal("show");
        },

        cloneTemplate: function (e) {
            var getTemplates = $.proxy(this.getTemplates, this);
            var id = $(e.currentTarget).closest(".template").data("id");
            //get the template data from the template lookup
            api.getTemplate({ IdEmailTemplate: id }, function (response) {
                if (response.Status) {
                    var data = response.Data.template;

                    data.Name = data.Name + " - CLONE";
                    data.IdEmailTemplateType = api.getViewCache("idEmailTemplateType") < 1000 ? data.IdEmailTemplateType : 20;
                    var referer = api.getViewCache("idEmailTemplateType") < 1000 ? api.getViewCache("referer") : "templatemanager/general";

                    delete data.IdEmailTemplate;
                    delete data.DateModified;
                    //when cloning the template by agent the template becomes private...
                    if (api.getUserType() == "Agent") {
                        data.IsShared = 'N';
                    }
                    var view = this;
                    api.addTemplate(data, function (result) {
                        if (result.Status) {
                            UIManager.promptResult({ Status: true }, "Cloning template");
                            setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: result.Data.IdEmailTemplate, referer: referer }); }, 500);

                            /*  11/1/2016 - the logic for cloning has been changed - the template type for IdTemplateType >=1000 will be added under general...
                                data.IdEmailTemplate = result.Data.IdEmailTemplate;
                            
                                //adding to cached result so that we will be able to quick edit the template - the template data is returned from templatesLookup for editing...
                                var templates = api.getViewCache("tempatesLookup");
                                templates.push(data);
                                api.setViewCache("tempatesLookup", templates);
                            
                                data = $.extend({}, data, {
                                    "wrapped": function () {
                                        return function (text, render) {
                                            return render(text).split(" ")[0];
                                        };
                                    },
                                    "checked": function () {
                                        return function (text, render) {
                                            if (render(text) == "Y") return '<span class="label label-green">SHARED</span>';
                                            else return "";
                                        };
                                    },
                                    "referer": api.getViewCache("referer")
                                
                                });
                            
                                $("#myTemplates .col-md-12").prepend(Mustache.render($("#tpl_template").html(), data));
                                UIManager.formatView(view);  
                            */
                        } else {
                            UIManager.promptResult({ Status: false }, "Cloning Template");
                        }
                    });
                }

            });
            e.preventDefault();
        },

        selectTheme: function(e){
            var params = {
                'id': $(e.currentTarget).data('id'),
                'name': e.currentTarget.name + " - " + getShortDateString(new Date())
            };
            generateTemplate.render(api.getViewCache("IdWebsite"), "company", params);
        },

        searchThemes: function(e){
            var name = $(e.currentTarget).val().toLowerCase();
            $(".js-theme h5").each(function () {
                var id = $(this).data("id");
                ($(this).text().toLowerCase().indexOf(name) !== -1) ? $(".js-theme[data-id=" + id + "]").show() : $(".js-theme[data-id=" + id + "]").hide();
            });
        },

        searchTemplate: function () {
            var Name = $(".search-temp").val().toLowerCase();
            var IsShared = $(".js-filter-shared").find(".icon-check").attr("value");
            var GroupNumber = $(".js-filter-group").find(".icon-check").parent().data("status");

            api.getViewCache("tempatesLookup").forEach(function (ele, ind) {
                var name = ele.Name.toLowerCase();
                var isShared = (ele.IsShared == "Y") ? "Y" : "N";
                var id = ele.IdEmailTemplate;
                var element = $("#myTemplates").find(".template[data-id=" + id + "]").parent();

                // filter by share status
                element.attr("shared-visible", (name.indexOf(Name) !== -1 && (isShared == IsShared || IsShared == "")));

                // filter by group
                var group_visible = (GroupNumber !== "") && (ele.IdEmailTemplateGroup != GroupNumber);
                element.attr("group-visible", !group_visible);

                // show no results message
                $(".js-template-thumb:visible").length === 0 ? $(".js-no-result").show() : $(".js-no-result").hide();

            });
            $("img.lazy").lazyload();
            
        },

        //        setAssociation: function () {
        //            api.getEventTemplateAssociations({}, function (response) {
        //                if (response.Status) {
        //                    var associations = response.Data.associations;
        //                    var defaults = {};
        //                    $.each(associations, function (ind, ele) {
        //                        defaults["association-" + ele.IdEventType] = ele.IdEmailTemplate;
        //                    });

        //                    var modal = UIManager.loadModal(
        //                    'modal-association',
        //                    { "associations": associations, templates: api.getViewCache("tempatesLookup") },
        //                    defaults,
        //                    function (formData, modalComplete) {
        //                        var selectedTemplates = modal.find(".template");
        //                        var params = [];
        //                        $.each(selectedTemplates, function (ind, ele) {
        //                            params.push({ IdEventType: $(ele).data("ideventtype"), IdEmailTemplate: $(ele).val(), Name: "", Description: "" });
        //                            //params.push($(ele).data("ideventtype") + "|" + $(ele).val());
        //                        });
        //                        api.addEventTemplateAssociation({ associations: JSON.stringify(params) }, function (result) {
        //                            modalComplete(result);
        //                        });
        //                    }, true);
        //                    modal.modal("show");
        //                }

        //            });
        //        },

        inputCheck: function (e) {
            var eleCheck = e.currentTarget;
            var id = $(eleCheck).data("id");

            if (eleCheck.checked) {
                api.getViewCache("selectedTemplates").push(id);
            }
            else {
                api.setViewCache("selectedTemplates", $.grep(api.getViewCache("selectedTemplates"), function (value) {
                    return value != id;
                }));

            }
            this.updateCount();
        },

        updateCount: function () {
            var element = $(".js-filter-move");
            if (api.getViewCache("selectedTemplates").length > 0) {
                element.find(".disabled").removeClass("disabled");
            } else {
                element.children("label").addClass("disabled");
                element.find(".dropdown-toggle").addClass("disabled");
            }
        },

        initGroups: function () {
            var searchTemplate = $.proxy(this.searchTemplate, this);
            var data = api.getViewCache("templateGroups"),
                groupItems = '',
                moveToItems = '';

            if (data !== undefined) {
                $(".js-remove-groups").empty();

                $.each(data, function (ind, ele) {
                    groupItems += '<li><a data-statusdisplay= "' + ele.Key + '" data-status="' + ele.Value + '"><i class="icon-check-empty"></i>' + ele.Key + '</a></li>';
                    moveToItems += '<li><a class="js-move-to" data-status="' + ele.Value + '">' + ele.Key + '</a></li>';
                });

                groupItems += '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li>';

                //adding list items for "Group"
                $(".js-templates-group").append(groupItems);

                //adding list items for "Move to"
                $(".js-templates-move").append(moveToItems);

                //TODO:rdumitrescu see if both events functions can be written as one function
                //select template group
                $(".js-filter-group").on('click.filterGroup', 'li', function () {
                    var contactGroups = $(".js-filter-group");
                    var title = $.trim(contactGroups.find(".title").text());
                    var status = $(this).find("a").data("status");
                    var statusDisplay = $(this).find("a").data("statusdisplay");

                    if (statusDisplay !== title) {
                        contactGroups.find(".title").text(statusDisplay).show();
                        contactGroups.find(".icon-group").hide();
                        contactGroups.find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                        $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                        if (status === "") {
                            contactGroups.find(".title").text("All");
                        }
                    };

                    searchTemplate();
                });

                //select template shared status
                $(".js-filter-shared").on('click.filterGroup', 'li', function () {
                    var filterGroups = $(".js-filter-shared");
                    var title = $.trim(filterGroups.find(".title").text());
                    var status = $(this).text();

                    if (status !== title) {
                        filterGroups.find(".title").text(status);
                        filterGroups.find(".icon-group").hide();
                        filterGroups.find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                        $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");
                    };

                    searchTemplate();
                });

                $(".js-filter-group li:last").click();
                $(".js-filter-shared li:last").click();

            }
        }

    });
});