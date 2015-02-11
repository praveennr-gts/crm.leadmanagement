define(["uimanager", "api", "modals/drip-email-new", "backbone", "ckeditor-jquery"], function (UIManager, api, dripEmail) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            this.id = options.id;
            api.setViewCache("ckeditor", null);

            this.wizardDripEmail = null;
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
            "click .btn-clone": "cloneTemplate",
            "click .btn-delete": "deleteTemplate",
            "click #btn_drip": "dripEmailWizard"
        },

        renderBrowser: function (options) {
            var loadTemplateDetail = $.proxy(function (response) {
                if (response.Status) {
                    var result = response.Data.template;
                    options = $.extend(options, { "update": (result.AllowUpdate != "N") });

                    this.$el.html(UIManager.getTemplate({ template: "templatedetail", data: options }));
                    $("#templateDetails").deserializeJSON(result);
                    $("#templateDetails").find(".btn-group .btn input[type='radio']:checked").closest('.btn').addClass("active");

                    api.setViewCache("ckeditor", CKEDITOR.replace("myEditor", {
                        customConfig: '../ckeditor/config_full.js'
                    }));

                    api.getViewCache("ckeditor").setData(result.Body);
                    return this;
                }
            }, this);
            api.getTemplate({ IdEmailTemplate: options.id }, loadTemplateDetail);

        },

        renderMobile: function (options) {
            //TODO
        },
        dripEmailWizard: function () {
            //if button doesnt exists the trigger event will not fire...
            $(".btn-update").trigger("click");
            
            var defaults = {
                type: EmailTemplateTypeEnum.CUSTOMIZED,
                template: this.id
            };
            //we will add more options maybe cards configuration title and so on 
            if (!this.wizardDripEmail) this.wizardDripEmail = new dripEmail(defaults);
            //do we need to pass callback?
            this.wizardDripEmail.showWizard({ template: this.id }, $("#btn_drip > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
        },
        updateTemplate: function () {
            var templateDetails = $("#templateDetails");
            console.log("in update...");
            if (templateDetails.validationEngine("validate")) {
                var params = $.extend({}, templateDetails.serializeObject(), { IdEmailTemplate: this.id, Body: api.getViewCache("ckeditor").getData() });

                api.updateTemplate(params, function (response) {
                    if (response.Status) {
                        UIManager.promptResult({ Status: true }, "Success updating template");
                    } else {
                        UIManager.promptResult({ Status: false }, "Error Updating Template active");
                    }
                });
            }
        },

        cloneTemplate: function () {
            var templateDetails = $("#templateDetails");
            if (templateDetails.validationEngine("validate")) {
                var params = templateDetails.serializeObject();
                var cloneName = params.Name + " - CLONE";
                params = $.extend({}, params, { Body: api.getViewCache("ckeditor").getData(), Name: cloneName });

                if (api.getUserType() == "Agent") {
                    params.IsShared = 'N';
                }
                console.log(params);
                api.addTemplate(params, function (response) {
                    if (response.Status) {
                        UIManager.promptResult({ Status: true }, "Cloning template");
                    } else {
                        UIManager.promptResult({ Status: false }, "Cloning Template");
                    }
                });
            }
        },

        previewTemplate: function () {
            // Initialize new window before ajax in order to fix the bug "window.open(...) is null" in firefox
            var previewWindow = window.open('', 'Previwer', "width=800, height=900, scrollbars=yes");
            api.previewTemplate({ "body": api.getViewCache("ckeditor").getData() }, function (result) {
                previewWindow.document.body.innerHTML = result;
            });
        },

        deleteTemplate: function () {
            api.deleteTemplate({ IdEmailTemplate: this.id }, function (result) {
                //redirect to template manager if success
                if (result.Status) {
                    console.log("redirecting");
                    setTimeout(function () { UIManager.navigateTo("templatemanager"); }, 500);
                }
            });
        }

    });
});