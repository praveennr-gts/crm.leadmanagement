define(["uimanager", "backbone"], function (UIManager) {
    return Backbone.View.extend({
        el: "#pageContent",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            // delete all modals & tooltips
            $(".modal.fade, .d3-tip, .ex-tooltip").remove();
            // remove all event handlers
            $("body").off();

            var template = "master";
            if (options.isMobile)
                template += "_" + options.platform;

            this.$el.html(UIManager.getTemplate({ template: template, data: options }));
            console.log(options);
            var myview = "views/" + options.view;

            require([myview], function (View) {
                UIManager.setupNavbar(new View(options), options.view);
            });

            UIManager.formatView(this);

            return this;
        }
    });
});