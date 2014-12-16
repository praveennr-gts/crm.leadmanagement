define(["uimanager", "mustache", "api", "backbone"], function (UIManager, Mustache, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            ///TODO: Brian this is easy test in browswer for select settings - remove after done
            //config.isMobile = false;
            if (options.isMobile) {
                this.renderMobile(options);
            }
            else {
                this.renderBrowser(options);
            }

            return this;
        },

        events: {
            "click #btn_add": "addNewListing"
        },

      
        renderBrowser: function (options) {

            this.$el.html(UIManager.getTemplate({ template: "pocketlistingmanager", data: options }));
            UIManager.formatView(this);


        },

        renderMobile: function (options) {

          
        },
        addNewListing: function () {
            UIManager.navigateTo("PocketListingDetail", { id: -1 });  
        }
    });


});