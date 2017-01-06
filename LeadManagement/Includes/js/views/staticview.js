define(["uimanager", "addonmanager", "api", "backbone"], function (UIManager, AddonManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",
        initialize: function (options) {
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                var id = options["id"];
                if (options["id"] && options["id"].indexOf("/") > 0) {
                    api.setViewCache("id",id.split("/")[0])
                }
                me.render(options);
            });
        },
        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "static", data: options }));
            UIManager.formatView(this);
            this.loadStaticContent();
        },
        events: {            
        },
        loadStaticContent: function () {
            var idpage = api.getViewCache("id");            
            api.getStaticPage({ "id": idpage }, function (responsedata) {
                if (responsedata.Status) {
                    $("#pagecontent").html(responsedata.Data.PageContent);
                }
            });
        }
    });
});