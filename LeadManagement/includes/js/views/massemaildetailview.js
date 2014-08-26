define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("activeEmail", null);
            api.setViewCache("totalEmail", null);

            this.render(options);
        },

        render: function (options) {
            //dummy data from api call
            var dummydata = { EmailSent: [{ IdLead: 21704, Name: "Ameni" }, { IdLead: 35317, Name: "Ashley" }, { IdLead: 68847, Name: "Caroline Clarke" }, { IdLead: 67256, Name: "Chiquita Davis" }, { IdLead: 24519, Name: "Chris Walton" }, { IdLead: 36025, Name: "Elaine Garcia"}], EmailOpened: [{ IdLead: 35317, Name: "Ashley" }, { IdLead: 68847, Name: "Caroline Clarke" }, { IdLead: 67256, Name: "Chiquita Davis"}], EmailClicked: [{ IdLead: 21704, Name: "Ameni" }, { IdLead: 35317, Name: "Ashley" }, { IdLead: 68847, Name: "Caroline Clarke"}], EmailSentValidated: [{ IdLead: 24519, Name: "Chris Walton" }, { IdLead: 36025, Name: "Elaine Garcia"}], EmailSubscribed: [{ IdLead: 21704, Name: "Ameni"}] };
            var total = dummydata.EmailSent.length;
            var opened = dummydata.EmailOpened.length;
            var clicked = dummydata.EmailClicked.length;
            var validated = dummydata.EmailSentValidated.length;
            var subscribed = dummydata.EmailSubscribed.length;
            var data = $.extend({}, options, dummydata, { total: total, opened: opened, clicked: clicked, validated: validated, subscribed: subscribed,
                wrapped: function () {
                    return function (text, render) {
                        var text = render(text);
                        text = Math.round(text / total * 100) + "%";
                        return text;
                    };
                }
            });

            api.setViewCache("totalEmail", total);
            this.$el.html(UIManager.getTemplate({ template: "massemaildetail", data: data }));
            UIManager.formatView(this);

            $(".easy-pie-chart").easyPieChart({
                lineWidth: 8,
                size: 90,
                lineCap: "square",
                barColor: "#6e97aa",
                scaleColor: "#6B787F",
                animate: 600
            });

            return this;
        },

        events: {
            "click .action-nav-button": "emailDetail",
            "click .btn-lead-detail": "navigateToDetail"
        },

        emailDetail: function (e) {
            var $target = $(e.target);
            var name = $target.closest("a").attr("class");
            var value = parseFloat($target.closest("a").data("email"));
            //console.log(value);

            if (api.getViewCache("activeEmail") == name) return false;
            else {
                $(".easy-pie-chart").data('easyPieChart').update(Math.round(value / api.getViewCache("totalEmail") * 100));
                $(".easy-pie-chart").find("span").html(value);

                $("#emailDetail .chat-box").show();
                $("#emailDetail .content").find(".row").hide().end().find("." + name).show();
                $("#massEmailInfo .action-nav-button").children("span").hide();
                $target.closest(".action-nav-button").children("span").show();

                api.setViewCache("activeEmail", name);
            }
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).closest("a").data("id");
            UIManager.navigateTo("LeadDetail", { id: id });
        }

    });
});