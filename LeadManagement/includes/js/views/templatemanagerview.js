define(["mustache", "uimanager", "config", "api", "modals/drip-email-new", "modals/upload-manager", "backbone"], function (Mustache, UIManager, config, api, dripEmail, publicUpload) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            api.setViewCache("upload", new publicUpload({ IdFileType: FileTypeEnum.MEDIA }));

        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            } else {
                this.renderBrowser(options);
            }
            return this;
        },

        events: {
            "click #toolBar #btnAdd": "addTemplate",
            "click .btn-edit-template": "editTemplate",
            "click .btn-clone-template": "cloneTemplate",
            //"click .btn-template-detail, .btn-edit-template": "navigateToDetail",
            "click .btn-template-detail": "navigateToDetail",
            "click #btn_drip": "dripEmailWizard",
            "keyup .search-temp": "searchTemplate",
            "change .filter-temp": "searchTemplate",
            "click #btn_associate": "setAssociation"
        },
        getTemplates: function () {
            var el = this.$el;
            api.getTemplates({}, function (response) {
                if (response.Status) {
                    var result = response.Data.templates;
                    api.setViewCache("tempatesLookup", result);
                    //console.log(result);

                    el.html(UIManager.getTemplate({
                        template: "templatemanager",
                        data: {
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
                                return function(text, render) {
                                    if (render(text) == "Y") return '<button class="btn-edit-template btn btn-blue">Quick Edit</button>';
                                    else return "";
                                };
                            }
                        }
                    }));
                    $(".uniform").uniform();
                }

            });
        },
        renderBrowser: function (options) {
            this.getTemplates();
            var modal = UIManager.loadModal('modal-template');
            UIManager.formatView(this);

            $("body").on("refresh.publicUpload", function (e) {
                api.getViewCache("upload").getFiles();
            });

        },

        dripEmailWizard: function () {

            if (!this.wizardDripEmail) {
                var tempTemplates = [];
                $.each(api.getViewCache("tempatesLookup"), function (ind, template) {
                    tempTemplates.push({ "id": template.IdEmailTemplate, "name": template.Name });
                });

                this.wizardDripEmail = new dripEmail(
                                            { templates: tempTemplates,
                                                type: EmailTemplateTypeEnum.CUSTOMIZED,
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
            UIManager.navigateTo("TemplateDetail", { id: id });
        },

        addTemplate: function () {
            var modal = UIManager.getModal(
                'modal-template',
                { "title": "Add Template", "Name": "", "DefaultCC": "", "DefaultBCC": "", "Subject": "", IsShared: api.getUserType() == "Broker" ? "Y" : "N" },
                function (formData, modalComplete) {
                    var params = $.extend({ "Body": "", IsShared: $('.isShared').prop('checked') ? "Y" : "N" }, formData);

                    //console.log(params);
                    api.addTemplate(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: result.Data.IdEmailTemplate }); }, 500);
                        }
                    });
                });

            modal.find('.icheck').prop('checked', (api.getUserType() == "Broker"));
            modal.find('.icheck').iCheck('update');
            modal.modal("show");


        },

        editTemplate: function (e) {
            var id = $(e.currentTarget).closest(".template").data("id");
            //get the template data from the template lookup
            var editTemplate = $.grep(api.getViewCache("tempatesLookup"), function (template) {
                return template.IdEmailTemplate == id;
            });

            var getTemplates = $.proxy(this.getTemplates, this);
            var modal = UIManager.getModal(
                'modal-template',
                $.extend({ title: "Edit Template" }, editTemplate[0]),
                function (formData, modalComplete) {
                    var params = $.extend({ IdEmailTemplate: id, IsShared: $('.isShared').prop('checked') ? "Y" : "N" }, formData);
                    //console.log(params);
                    api.updateTemplate(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            getTemplates();
                        }
                    });
                });
            modal.find('.icheck').prop('checked', editTemplate[0].IsShared == "Y");
            modal.find('.icheck').iCheck('update');
            modal.modal("show");
        },

        cloneTemplate: function (e) {
            var getTemplates = $.proxy(this.getTemplates, this);
            var id = $(e.currentTarget).closest(".template").data("id");
            //get the template data from the template lookup
            api.getTemplate({ IdEmailTemplate: id }, function (response) {
                if (response.Status) {
                    var data = response.Data.template;
                    //console.log(data);
                    data.Name = data.Name + " - CLONE";
                    delete data.IdEmailTemplate;
                    delete data.DateModified;
                    //when cloning the template by agent the template becomes private...
                    if (api.getUserType() == "Agent") {
                        data.IsShared = 'N';
                    }

                    api.addTemplate(data, function (result) {
                        if (result.Status) {
                            UIManager.promptResult({ Status: true }, "Cloning template");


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
                                }
                            });
                            $("#myTemplates").append(Mustache.render($("#tpl_template").html(), data));
                            // or we can simply reload the page and remove tpl_template processing 
                            // getTemplates();
                        } else {
                            UIManager.promptResult({ Status: false }, "Cloning Template");
                        }
                    });
                }

            });
        },

        searchTemplate: function () {
            var Name = $(".search-temp").val().toLowerCase();
            var IsShared = $(".filter-temp").val();
            //console.log(Name + "," + IsShared);

            api.getViewCache("tempatesLookup").forEach(function (ele, ind) {
                var name = ele.Name.toLowerCase();
                var isShared = (ele.IsShared == "Y") ? "Y" : "N";
                var id = ele.IdEmailTemplate;

                if (name.indexOf(Name) !== -1 && (isShared == IsShared || IsShared == "")) {
                    $("#myTemplates").find(".template[data-id=" + id + "]").parent().css("display", "inline-block");
                } else {
                    $("#myTemplates").find(".template[data-id=" + id + "]").parent().css("display", "none");
                }

            });

        },

        setAssociation: function () {
            api.getEventTemplateAssociations({}, function (response) {
                if (response.Status) {
                    var associations = response.Data.associations;
                    var defaults = {};
                    $.each(associations, function (ind, ele) {
                        defaults["association-" + ele.IdEventType] = ele.IdEmailTemplate;
                    });

                    var modal = UIManager.loadModal(
                    'modal-association',
                    { "associations": associations, templates: api.getViewCache("tempatesLookup") },
                    defaults,
                    function (formData, modalComplete) {
                        var selectedTemplates = modal.find(".template");
                        var params = [];
                        $.each(selectedTemplates, function (ind, ele) {
                            params.push({ IdEventType: $(ele).data("ideventtype"), IdEmailTemplate: $(ele).val(), Name: "", Description: "" });
                            //params.push($(ele).data("ideventtype") + "|" + $(ele).val());
                        });
                        api.addEventTemplateAssociation({ associations: JSON.stringify(params) }, function (result) {
                            modalComplete(result);
                        });
                    }, true);
                    modal.modal("show");
                }

            });
        }
    });
});