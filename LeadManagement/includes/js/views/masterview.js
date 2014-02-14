define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#pageContent",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "master", data: options }));
            var myview = "views/" + options.view;

            require([myview], function (View) {
                UIManager.setupNavbar(new View(options));
            });

            UIManager.formatView(this);
            return this;
        },

        events: {
            "click .go-back": "goBack"
        },

        goBack: function () {
            UIManager.navigateBack();
        }
    });
});