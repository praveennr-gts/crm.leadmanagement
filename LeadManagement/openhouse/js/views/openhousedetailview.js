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
                listing["showCarousel"] = (listing.Photos) && (listing.Photos.length > 0);
                $.each(listing.Photos, function (ind, ele) {
                    if (ind == 0)
                        ele["ItemClass"] = "item active"; //space is important
                    else {
                        ele["ItemClass"] = "item";
                    }
                });
                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listingdetail", data: { Listing: listing} });
                console.log(listinghtml);
                $("#dataListing").html(listinghtml);
                $('.carousel').carousel({ interval: false });
            });

            $('body').on("click", ".carousel", function (e) {
                console.log($(e.currentTarget));
                $(".carousel").carousel($(e.currentTarget).data("slide"));
            });
            return this;
        },
        checkinUser: function () {

            UIManager.navigateTo("checkin", { id: api.getViewCache("idListing") });

        }
    });
});