define(["uimanager", "addonmanager", "api", "modals/drip-email-new", "modals/generate-template", "config", "backbone", "ckeditor-jquery"], function (UIManager, AddonManager, api, dripEmail, generateTemplate, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            console.log(options);
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("ckeditor", null);
                api.setViewCache("iframe", null);
                api.setViewCache("IdEmailTemplateType", null);
                me.id = options.id;
                me.wizardDripEmail = null;
                me.render(options);
                //api.setViewCache("action", options["action"]);
                console.log(UIManager.getAction());
            });
            api.setViewCache("IdWebsite", null);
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
            "click .btn-update": "updateTemplate",
            "click .btn-preview": "previewTemplate",
            "click .btn-upload": "convertToImageAndUploadTemplate",
            "click .btn-clone": "cloneTemplate",
            "click .js-btn-clone": "promptClone",
            "click .btn-delete": "deleteTemplate",
            "click #btn_drip": "sendemail",
            "click #btn_email_settings": "emailSettings",
            "click .js-test-email": "sendTestEmail",
            "click .js-edit-template": "editTemplate"
        },
        promptClone: function () {
            var cloneTemplate = $.proxy(this.cloneTemplate, this);           
            var modal = UIManager.loadModal('modal-confirm',
            {
                title: "Edit Template",
                what: "This is a shared email template. You don't have permission to make changes to the shared version. Do you want to clone this email template and make the edits?", additional: "",
                buttonOK: "Clone", buttonCancel: "Cancel", buttonColor:"blue"
            },
            {},
            function (formData, modalComplete) {
                cloneTemplate();
            });
            modal.modal("show");
        },
        renderBrowser: function (options) {
            api.getEmailTemplateGroups({}, function (data) {
                if (data.Status) {
                    api.setViewCache("templateGroups", data.Data.templateGroups);
                }
            });
            api.setViewCache("IdWebsite", options.UserDetail.IdWebsite);

            var loadTemplateDetail = $.proxy(function (response) {
                if (response.Status) {
                    var result = response.Data.template;
                    if (!config.enableGTS) {
                        result.DefaultFromName = result.DefaultFromName.replace(" <crm@gabriels.net>", "");
                    }
                    api.setViewCache("IdEmailTemplateType", result.IdEmailTemplateType);
                    if (UIManager.getAction("sendemail")) {
                        this.sendemail();
                    }
                    var templateStudio = result.UseTemplateStudio == 'Y' ? true : false;
                    console.log(templateStudio);
                    if (UIManager.getAction("editsource")) {
                        templateStudio = false;
                    }
                    console.log(templateStudio);
                    options = $.extend(options, { "update": (result.AllowUpdate != "N"), "studio": templateStudio });

                    this.$el.html(UIManager.getTemplate({ template: "templatedetail", data: options }));
                    UIManager.formatView(this);

                    $("#templateDetails").deserializeJSON(result);
                    $("#templateDetails").find(".btn-group .btn input[type='radio']:checked").closest('.btn').addClass("active");
                    $("#templateName").html(result.Name);
                    //500 is for templates created with template studio
                    if (!templateStudio) {
                        this.$el.find('.js-template-details').attr('studio', false);
                        api.setViewCache("ckeditor", CKEDITOR.replace("myEditor", {
                            customConfig:api.getViewCache("addon").getCKEditorCustomConfig()
                        }));
                        //for some reason if you call setReadOnly not all objects are set (for example editable...)
                        CKEDITOR.on('instanceReady', function (ev) {
                            ev.editor.setReadOnly(result.AllowUpdate == "N");
                        });
                        api.getViewCache("ckeditor").setData(result.Body);
                    } else {
                        api.setViewCache("iframe", result.Body);
                        this.$el.find('.js-template-details').attr('studio', true);
                        // wanted to use iframe.contents().find('body').html(result.Body) but it does not work in FF
                        var d = this.$el.find('.js-iframe')[0].contentWindow.document;
                        d.open();
                        d.write(result.Body);
                        d.close();
                    };
                    api.setViewCache("defaultFrom", result.DefaultFrom);
                    return this;
                }
                else {
                   
                    this.$el.html("<div class='alert alert-error'></strong><button type=''button' class='close' data-dismiss='alert'>×</button>Something went wrong on this page. Please check if you have proper access permission.</div>");                    
                }
            }, this);
            api.getTemplate({ IdEmailTemplate: options.id }, loadTemplateDetail);

        },

        renderMobile: function (options) {
            //TODO
        },

        emailSettings: function (e) {
            var isAdminMode = api.getUserType() == "Broker";
            var id = this.id;
            api.getTemplate({ IdEmailTemplate: id }, function (response) {
                if (!config.enableGTS) {
                    var template = response.Data.template;
                    template.DefaultFromName = template.DefaultFromName.replace(" <crm@gabriels.net>", "");
                }
                var modal = UIManager.loadModal('modal-template-edit', { templateGroups: api.getViewCache("templateGroups"), isAdminMode: isAdminMode }, $.extend({ title: "Edit Template" }, response.Data.template),
                        function (formData, modalComplete) {
                            var params = $.extend({ IdEmailTemplate: id, IsShared: isAdminMode && $('.isShared').prop('checked') ? "Y" : "N" }, formData);
                            //validation on defaultfromname field
                            if (!config.enableGTS) {
                                if (!(params["DefaultFromName"] == "" || /^[0-9a-zA-Z\s]*$/.test(params["DefaultFromName"]))) {
                                    $("#defaultFrmName").validationEngine('showPrompt', 'Only letters and space for DefaultFrom field. ', 'load');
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
                                    var template = result.Data.template;

                                    api.setViewCache("defaultFrom", template.DefaultFrom);
                                    $("#templateName").html(params.Name);
                                    $("#templateDetails").find("input[name='Name']").val(params["Name"]);
                                    $("#templateDetails").find("input[name='Subject']").val(params["Subject"]);
                                    $("#templateDetails").find("input[name='DefaultCC']").val(params["DefaultCC"]);
                                    $("#templateDetails").find("input[name='DefaultBCC']").val(params["DefaultBCC"]);
                                    $("#templateDetails").find("input[name='DefaultFromName']").val(params["DefaultFromName"]);
                                    $("#templateDetails").find("input[name='IsShared']").val(params["IsShared"]);
                                    $("#templateDetails").find("#IdEmailTemplateGroup").val(params["IdEmailTemplateGroup"]);
                                }
                            });
                        }, true);
                if (!modal.loaded) {
                    modal.find(".uniform").uniform();
                }
                if (isAdminMode) {
                    modal.find('.icheck').prop('checked', response.Data.template.IsShared == "Y");
                    modal.find('.icheck').iCheck('update');
                }
                $.uniform.update();
                modal.modal("show");
            });
        },

        editTemplate: function () {
            var d = this.$el.find(".js-template-details");
            var params = {
                "title": "",
                "Name": d.find("input[name='Name']").val(),
                "IdEmailTemplateGroup": (d.find("#IdEmailTemplateGroup").val() == undefined ? 0 : d.find("#IdEmailTemplateGroup").val()),
                "DefaultCC": d.find("input[name='DefaultCC']").val(),
                "DefaultBCC": d.find("input[name='DefaultBCC']").val(),
                "Subject": d.find("input[name='Subject']").val(),
                IsShared: d.find("input[name='IsShared']").val()
            };
            var html = d.find('iframe.js-iframe').contents().find('html body').html();
            generateTemplate.render(api.getViewCache("IdWebsite"), "edit", params, html);

            return false;
        },

        sendemail: function () {
            //if button doesnt exists the trigger event will not fire...
            $(".btn-update").trigger("click");           
            var defaults = {
                type: api.getViewCache("IdEmailTemplateType"),
                template: this.id
            };
            //we will add more options maybe cards configuration title and so on 
            if (!this.wizardDripEmail) this.wizardDripEmail = new dripEmail(defaults);
            //do we need to pass callback?
            this.wizardDripEmail.showWizard({ template: this.id }, $("#btn_drip > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
        },

        sendTestEmail: function () {
            var modal = UIManager.loadModal('modal-test-email',
                $.extend({ title: "Send test email" }),
                {},
                function (formData, modalComplete) {

                    api.sendTestEmail(
                        {
                            "subject": $("#templateDetails").find("input[name='Subject']").val(),
                            "to": modal.find('input[name="Name"]').val(),
                            "defaultFrom": api.getViewCache("defaultFrom"),
                            "body": ($("#templateDetails").find("input[name='UseTemplateStudio']").val() == 'N' || UIManager.getAction("editsource")) ? api.getViewCache("ckeditor").getData(): api.getViewCache("iframe")
                        },
                        $(".btn-preview > span"),
                        $("<span/>").append("<i class='icon-spinner icon-spin'></i>"),
                        function (result) {
                            modalComplete(result);
                        }
                    );
                });

            modal.modal("show");


        },

        updateTemplate: function () {
            var templateDetails = $("#templateDetails");

            if (templateDetails.validationEngine("validate")) {
                
                var formData = templateDetails.serializeObject();
               
                var body = (formData["UseTemplateStudio"] == 'N' || UIManager.getAction("editsource")) ?  api.getViewCache("ckeditor").getData():api.getViewCache("iframe") ;
                var params = $.extend({}, formData, { IdEmailTemplate: this.id, Body: body });
                
                api.updateTemplate(params, function (response) {
                    if (response.Status) {
                        UIManager.promptResult({ Status: true }, "Success updating template");
                    } else {
                        UIManager.promptResult({ Status: false }, "Error Updating Template active");
                    }
                });
            }
        },

        getTemplate: function () {

        },

        cloneTemplate: function () {
            var templateDetails = $("#templateDetails");
            if (templateDetails.validationEngine("validate")) {
                var params = templateDetails.serializeObject();
                var idEmailTemplateType = params.IdEmailTemplateType;
                params.IdEmailTemplateType = idEmailTemplateType < 1000 ? params.IdEmailTemplateType : 20;

                var referer = (UIManager.getReferer() !== null && idEmailTemplateType < 1000) ? UIManager.getReferer() : "templatemanager/general";
                var cloneName = params.Name + " - CLONE";
                params = $.extend({}, params, { Body: ($("#templateDetails").find("input[name='UseTemplateStudio']").val() == 'N') ? api.getViewCache("ckeditor").getData() : api.getViewCache("iframe"), Name: cloneName });

                if (api.getUserType() == "Agent") {
                    params.IsShared = 'N';
                }

                api.addTemplate(params, function (response) {
                    if (response.Status) {
                        var idtemplate = response.Data.IdEmailTemplate;
                        UIManager.promptResult({ Status: true }, "Cloning template");
                        window.setTimeout(function () {                         
                            
                            UIManager.navigateTo("TemplateDetail", { id: idtemplate, referer: referer });
                        }, 500);
                    } else {
                        UIManager.promptResult({ Status: false }, "Cloning Template");
                    }
                });
            }
        },
        convertToImageAndUploadTemplate: function () {
            api.convertToImageAndUpload({ "data": api.getViewCache("ckeditor").getData() }, $(".btn-upload > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"), function (result) {
                if (result.Status && result.Data) {
                    var previewWindow = window.open(result.Data, 'Previwer', "width=800, height=900, scrollbars=yes");
                }
            });
        },
        previewTemplate: function () {
            // Initialize new window before ajax in order to fix the bug "window.open(...) is null" in firefox

            api.previewTemplate({ "body": api.getViewCache("ckeditor").getData() }, $(".btn-preview > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"), function (result) {
                if (result.Status && result.Data) {
                    var previewWindow = window.open('', 'Previwer', "width=800, height=900, scrollbars=yes");
                    //previewWindow.document.body.innerHTML = result.Data.html;
                    previewWindow.document.body.innerHTML = result.Data.header + result.Data.body;
                }
            });
        },

        deleteTemplate: function () {
           
            var type = api.getViewCache("IdEmailTemplateType");
            var url = "templatemanager";
            if (type < 1000) {
                for (t in IdEmailTemplateTypeEnum) {
                    if (IdEmailTemplateTypeEnum[t] == type) {
                        url = "templatemanager/" + t;
                        break;
                    }
                }
            }
          
            api.deleteTemplate({ IdEmailTemplate: this.id }, function (result) {
                //redirect to template manager if success
                if (result.Status) {

                    setTimeout(function () { UIManager.navigateTo(url); }, 500);
                }
            });
        }

    });
});