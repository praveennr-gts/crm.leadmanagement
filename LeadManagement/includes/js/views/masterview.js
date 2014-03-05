define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#pageContent",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: (typeof device === 'undefined') ? "master" : "master_" + device.platform.toLowerCase(), data: options }));
            alert(device.platform);
            var myview = "views/" + options.view;

            require([myview], function (View) {
                UIManager.setupNavbar(new View(options), options.view);
            });

            UIManager.formatView(this);
            return this;
        }
    });
});