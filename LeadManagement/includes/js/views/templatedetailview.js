define(["uimanager", "api", "backbone", "ckeditor-jquery"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            this.id = options.id;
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
            "click .btn-delete": "deleteTemplate"
        },

        deleteTemplate: function () {
            api.deleteTemplate({ IdEmailTemplate: this.id }, function (result) {
                //redirect to template manager if success
                console.log(result);
                if (result.Status) {
                    console.log("redirecting");
                    setTimeout(function () { UIManager.navigateTo("templatemanager"); }, 500);
                }
            });

        },

        renderBrowser: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "templatedetail", data: options }));

            api.getTemplate({ IdEmailTemplate: options.id }, function (result) {
                $("#templateDetails").deserializeJSON(result);
                $("#templateDetails").find(".btn-group .btn input[type='radio']:checked").closest('.btn').addClass("active");
                //$("#myEditor").val(result.Body);
               
                var myEditor = $("#myEditor").ckeditor().editor;                
                myEditor.config.allowedContent = true; /* disable Advanced Content Filter so that input data will not be filtered. */
                myEditor.config.enterMode = CKEDITOR.ENTER_BR; /* Set the behavior of the Enter key, lines are broken with <br> elements. */
                myEditor.config.removePlugins = "image";
                /* Add additional plugin. */
                myEditor.config.extraPlugins = "addmedia";
                myEditor.config.toolbar = [
                	{ name: 'clipboard', groups: ['clipboard', 'undo'], items: ['Cut', 'Copy', 'Paste', 'PasteText', 'PasteFromWord', '-', 'Undo', 'Redo'] },
                	{ name: 'editing', groups: ['find', 'selection', 'spellchecker'], items: ['Find', 'Replace', '-', 'SelectAll', '-', 'Scayt'] },
                	{ name: 'forms', items: ['Form', 'Checkbox', 'Radio', 'TextField', 'Textarea', 'Select', 'Button', 'ImageButton', 'HiddenField'] },
                	{ name: 'links', items: ['Link', 'Unlink', 'Anchor'] },
                	{ name: 'insert', items: ['AddMedia', 'Table', 'HorizontalRule', 'Smiley', 'SpecialChar', 'PageBreak', 'Iframe'] },
                    { name: 'tools', items: ['Maximize', 'ShowBlocks'] },
                    { name: 'document', groups: ['mode', 'document', 'doctools'], items: ['Source', '-', 'Save', 'NewPage', 'Preview', 'Print', '-', 'Templates'] },
                    '/',
                    { name: 'basicstyles', groups: ['basicstyles', 'cleanup'], items: ['Bold', 'Italic', 'Underline', 'Strike', 'Subscript', 'Superscript', '-', 'RemoveFormat'] },
                	{ name: 'paragraph', groups: ['list', 'indent', 'blocks', 'align', 'bidi'], items: ['NumberedList', 'BulletedList', '-', 'Outdent', 'Indent', '-', 'Blockquote', 'CreateDiv', '-', 'JustifyLeft', 'JustifyCenter', 'JustifyRight', 'JustifyBlock', '-', 'BidiLtr', 'BidiRtl', 'Language'] },
                	{ name: 'styles', items: ['Styles', 'Format', 'Font', 'FontSize'] },
                	{ name: 'colors', items: ['TextColor', 'BGColor'] },
                	{ name: 'others', items: ['-'] },
                	{ name: 'about', items: ['About'] }
                ];

                myEditor.setData(result.Body);

            });

            return this;
        },

        renderMobile: function (options) {
            //TODO
        },

        updateTemplate: function () {
            var templateDetails = $("#templateDetails");
            if (templateDetails.validationEngine("validate")) {
                var params = $.extend({}, templateDetails.serializeObject(), { IdEmailTemplate: this.id, Body: $("#myEditor").val() });
                api.updateTemplate(params, function (response) {
                    if (response.Status) {
                        UIManager.promptResult({ Status: true }, "Success updating template");
                    } else {
                        UIManager.promptResult({ Status: false }, "Error Updating Template active");
                    }
                });
            }
        },

        previewTemplate: function () {
            window.open('', 'myEditor').document.body.innerHTML = $("#myEditor").val();
        }

    });
});