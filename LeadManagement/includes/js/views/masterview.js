define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#pageContent",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            //this.$el.html(UIManager.getTemplate({ template: (window.device) ? "master_" + window.device.platform.toLowerCase() : "master", data: options }));
            this.$el.html(UIManager.getTemplate({ template: (window.device) ? "master_" + window.device.platform.toLowerCase() : "master_ios", data: options }));
            var myview = "views/" + options.view;

            require([myview], function (View) {
                UIManager.setupNavbar(new View(options), options.view);
            });

            UIManager.formatView(this);
            return this;
        }
    });
});