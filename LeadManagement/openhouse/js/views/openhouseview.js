define(["uimanager", "api", "backbone"], function (UIManager, api) {

    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            api.setViewCache("selectedListingIds", []);
        },
        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "openhouse", data: options }));
            UIManager.formatView(this);

            api.getOpenHouseListings({ }, function(result) {
                api.setViewCache("listingsLookup", result);
                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: { Listings: result } });
                $("#dataListing").html(listinghtml);
            });

            $("body").on("click", ".listingDetail", function(e) {
                var idlisting = $(e.currentTarget).data("id");
                console.log(idlisting);
                UIManager.navigateTo("openhousedetail", { id: idlisting });
            });
        }
    });
});