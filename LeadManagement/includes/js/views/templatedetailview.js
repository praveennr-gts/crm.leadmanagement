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
            "click .btn-submit": "updateTemplate"
        },

        renderBrowser: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "templatedetail", data: options }));
            //$("#myEditor").ckeditor({ extraPlugins: 'divarea' });
            $("#myEditor").ckeditor();

            api.getTemplate({ IdEmailTemplate: options.id }, function (result) {
                $("#templateDetails").deserializeJSON(result);
                $("#templateDetails").find(".btn-group .btn input[type='radio']:checked").closest('.btn').addClass("active");
                $("#myEditor").val(result.Body);

            });

        },

        renderMobile: function (options) {
            //TODO
        },

        updateTemplate: function () {
            var templateDetails = $("#templateDetails");
            if (templateDetails.validationEngine("validate")) {
                var params = $.extend({}, { IdEmailTemplate: this.id, Body: $("#myEditor").val() }, templateDetails.serializeObject());
                api.updateTemplate(params, function (response) {
                    if (response.Status) {
                        UIManager.promptResult({ Status: true }, "Success updating template");
                    } else {
                        UIManager.promptResult({ Status: false }, "Error Updating Template active");
                    }
                });            
            }
        }

    });
});