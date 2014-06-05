define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);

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

        },

        renderBrowser: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "templatedetail", data: options }));
            UIManager.formatView(this);

            //var editor = this.$el.find("#myEditor").ckeditor().editor;
            //console.log(editor);

        },

        renderMobile: function (options) {
            //TODO
        }

    });
});