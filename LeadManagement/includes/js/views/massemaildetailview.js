define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("activeEmail", null);
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "massemaildetail", data: options }));
            UIManager.formatView(this);

            return this;
        },

        events: {
            "click .action-nav-button": "emailDetail",
            "click .btn-lead-detail": "navigateToDetail"
        },

        emailDetail: function (e) {
            var name = $(e.target).closest("a").attr("class");
            var num = $(e.target).closest(".action-nav-button");
            //console.log(name);
            if (api.getViewCache("activeEmail") == name) return false;
            else {
                $("#emailDetail .chat-box").find("li").hide().end().find("." + name).show();
                $("#massEmailInfo .action-nav-button").children("span").hide();
                num.children("span").show();
                api.setViewCache("activeEmail", name);
            }
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).closest("a").data("id");
            UIManager.navigateTo("LeadDetail", { id: id });
        }

    });
});