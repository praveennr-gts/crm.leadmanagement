define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/upload-manager", "backbone"], function (Mustache, UIManager, AddonManager, api, mobile, config, publicUpload) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {

            var me = this;
            api.setViewCache("bind", false);
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                me.render(options);
            });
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
           "click .chart":"chartDetails"
        },

        renderMobile: function (options) {
            //TODO
        },
        //UIManager.bindMessageEvents function (eventType, callback) 

        renderBrowser: function (options) {
            var $el = this.$el;
            var appUserId = api.getIdUser();
            var charts = api.getViewCache("addon").getCharts();
            
            var data = $.extend({}, options, { charts: charts });
            $el.html(UIManager.getTemplate({ template: "chartmanager", data: data }));
            UIManager.formatView(this);
          
        },
        chartDetails: function (e) {
            var title = $(e.currentTarget).data("title");
            var id = $(e.currentTarget).data("id");
            var url = api.getChartServiceUrl(id, api.getIdAppUser(), "Save Chart");
            console.log(url);
            var modal = UIManager.loadModal('modal-chart-details', { 'title': title, url: url }, null, null, true);
            modal.modal("show");
            if (!api.getViewCache("bind")) {
                UIManager.bindMessageEvents(10, function (message) {
                    if (message.status) {                        
                        Growl.success({ title: message.title, text: message.text });
                        window.setTimeout (function(){modal.modal("hide");}, 2000);
                    } else {
                        Growl.error({ title: message.title, text: message.text });
                    }
                });
                api.setViewCache("bind", true);

            }
        }

    });
});
