define(["uimanager", "api", "backbone"], function (UIManager, api) {

    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            api.setViewCache("idListing", options["id"]);
        },
        events: {
            "click .btn-checking": "checkinUser",
            "click .btn-close": "backToListingDetail"
        },
        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "checkin", data: options }));
            UIManager.formatView(this);
            return this;
        },
        checkinUser: function () {

            var params = $.extend({}, { idrecord: api.getViewCache("idListing") }, $("#user").serializeObject());
           
            console.log(params);

            api.createOpenHouseLead(params, function (data) {
                if (data.Status) {
                    Growl.success({ title: "Success", text: "Your info is submitted." });
                    window.setTimeout(function () { UIManager.navigateTo("openhousedetail", { id: api.getViewCache("idListing") }); }, 3000);
                } else
                    Growl.error({ title: "Error", text: "There was a problem submitting your info. Please try again." });
            });

        },
        backToListingDetail: function () {
            UIManager.navigateTo("openhousedetail", { id: api.getViewCache("idListing") });
        }
    });
});