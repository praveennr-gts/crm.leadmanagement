define(["mustache", "uimanager", "api", "backbone"], function (Mustache, UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("idListing", options["id"]);
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "openhousedetail", data: options }));
            UIManager.formatView(this);

            api.getListing({ "idlisting": api.getViewCache("idListing") }, function (listingResult) {
                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: { Listings: listingResult} });
                console.log(listinghtml);
                $("#dataListing").html(listinghtml);
            });

            return this;
        }

    });
});