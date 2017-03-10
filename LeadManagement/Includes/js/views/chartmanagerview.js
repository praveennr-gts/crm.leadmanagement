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
            var charts = [{ id: 1, imgsource: "../Includes/images/charts/c1.png", title: "Market Snapshot", url: "" },
               { id: 2, imgsource: "../Includes/images/charts/c2.png", title: "Sale Price – Single Bar", url: "" },
               //{ id: 3, imgsource: "../Includes/images/charts/c3.png", title: "List Price vs. Sale Price", url: "" },
               { id: 4, imgsource: "../Includes/images/charts/c4.png", title: "Number of Homes Sold", url: "" },
               //{ id: 5, imgsource: "../Includes/images/charts/c5.png", title: "Number Listed Vs. Sold", url: "" },
               { id: 6, imgsource: "../Includes/images/charts/c6.png", title: "Percent in Contract", url: "" },
               { id: 7, imgsource: "../Includes/images/charts/c7.png", title: "Homes Sold by Area", url: "" },
               { id: 8, imgsource: "../Includes/images/charts/c8.png", title: "Homes Sold by Price", url: "" }];
            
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
