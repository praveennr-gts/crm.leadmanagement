define(["uimanager", "config", "backbone"], function (UIManager, config) {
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
            console.log(config);
            var template = "master";
            if (options.isMobile)
                template += "_" + options.platform;
            else {
                if (options["UserDetail"])
                    options = $.extend({}, options, { "enableMessageCenter": (config.enableMessageCenter && options.UserDetail.UserType == "Broker"), "AdminMode": (options.UserDetail.UserType == "Broker"), "TemplateHeaderLogo": options.UserDetail.TemplateHeaderLogo });
            }

            this.$el.html(UIManager.getTemplate({ template: template, data: options }));
            var myview = "views/" + options.view;

            require([myview], function (View) {
                console.log("in master..." + options.id);
                UIManager.setupNavbar(new View(options), options.view, options.id, options.RestrictedViews);
            });

            UIManager.formatView(this);

            return this;
        }
    });
});