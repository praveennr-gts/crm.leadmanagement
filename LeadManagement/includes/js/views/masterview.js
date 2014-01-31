define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#pageContent",

        initialize: function (options) {

            this.render(options);
        },
        render: function (options) {
            
            this.$el.html(UIManager.getTemplate({ template: "master", data: options }));
            var myview = "views/" + options.view;
            require([myview, "uimanager"], function (View, UIManager) {
                UIManager.setupNavbar(new View(options));
            });

            UIManager.formatView(this);
            return this;
        }
    });
});