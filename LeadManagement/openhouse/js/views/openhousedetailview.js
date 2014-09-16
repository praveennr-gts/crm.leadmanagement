define(["mustache", "uimanager", "api", "backbone"], function (Mustache, UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("idListing", options["id"]);
            this.render(options);
        },
        events: {
            "click #btn_Checkin": "checkinUser"
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "openhousedetail", data: options }));
            UIManager.formatView(this);

            api.getListing({ "idlisting": api.getViewCache("idListing") }, function (listing) {
                api.setViewCache("listing", listing);
                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listingdetail", data: { Listing: listing} });
                console.log(listinghtml);
                $("#dataListing").html(listinghtml);
            });
            return this;
        },
        checkinUser: function () {

            UIManager.navigateTo("checkin", { id: api.getViewCache("idListing") });
 
        }
    });
});