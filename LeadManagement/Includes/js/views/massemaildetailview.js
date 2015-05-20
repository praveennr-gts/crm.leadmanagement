define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("activeEmail", null);
            api.setViewCache("totalEmail", null);
            api.setViewCache("id", options.id);
            this.render(options);
        },

        render: function (options) {
            //dummy data from api call


            //            var statsdata = {
            //                EmailSent: [{ IdContact: 1, IdLead: 21704, Name: "Ameni" }, { IdLead: 35317, Name: "Ashley" }, { IdLead: 68847, Name: "Caroline Clarke" }, { IdLead: 67256, Name: "Chiquita Davis" }, { IdLead: 24519, Name: "Chris Walton" }, { IdLead: 36025, Name: "Elaine Garcia"}],
            //                EmailOpened: [{ IdLead: 35317, Name: "Ashley" }, { IdLead: 68847, Name: "Caroline Clarke" }, { IdLead: 67256, Name: "Chiquita Davis"}],
            //                EmailClicked: [{ IdLead: 21704, Name: "Ameni" }, { IdLead: 35317, Name: "Ashley" }, { IdLead: 68847, Name: "Caroline Clarke"}],
            //                EmailSentValidated: [{ IdLead: 24519, Name: "Chris Walton" }, { IdLead: 36025, Name: "Elaine Garcia"}],
            //                EmailSubscribed: [{ IdLead: 21704, Name: "Ameni"}]
            //            };

            //            Unread = 0,
            //            Opened = 1,
            //            Unsubscribed = -1,
            //            Clicked = 10
            api.getMassEmailStats({ IdCampaign: api.getViewCache("id") }, $.proxy(function (response) {
                //TODO: Question to Brian how do I map them and what is subscribed? i changed to unsubscribed ... 
                if (response.Status) {
                    var result = response.Data.massEmailStats;
                    var statsdata = {};
                    $.each(result, function (ind, ele) {
                        ele["Detail"] = (ele.IdLead != 0) ? "LeadDetail" : "ContactDetail";
                        ele["IdLeadOrContact"] = (ele.IdLead != 0) ? ele.IdLead : ele.IdContact;
                    });
                    statsdata["EmailSent"] = result; //all users
                    statsdata["EmailOpened"] = result.filter(function (item) {
                        return (item.ValidationStatus == 1 || item.ValidationStatus == 10);
                    });
                    statsdata["EmailClicked"] = result.filter(function (item) {
                        return item.ValidationStatus == 10;
                    });
                    statsdata["EmailUnsubscribed"] = result.filter(function (item) {
                        return item.ValidationStatus == -1;
                    });
                    statsdata["EmailBounced"] = [];
                    statsdata["EmailBounced"] = result.filter(function (item) {
                        return item.ValidationStatus == -100;
                    });

                    var total = statsdata.EmailSent.length;
                    var opened = statsdata.EmailOpened.length;
                    var clicked = statsdata.EmailClicked.length;
                    var bounced = statsdata.EmailBounced.length;
                    var unsubscribed = statsdata.EmailUnsubscribed.length;
                    var data = $.extend({}, options, statsdata, { total: total, opened: opened, clicked: clicked, bounced: bounced, unsubscribed: unsubscribed,
                        wrapped: function () {
                            return function (text, render) {
                                var text = render(text);
                                text = Math.round(text / total * 100) + "%";
                                return text;
                            };
                        }
                    });
                    console.log(data);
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
                }

            }, this));
            return this;
        },

        events: {
            "click .action-nav-button": "emailDetail",
            //"click .btn-lead-detail": "navigateToDetail",
            "click #btnToCSV": "downloadCSV"
        },
        downloadCSV: function (e) {
            var $target = $(e.currentTarget);
            var verifiedStatus = $target.data("verifiedstatus");
            verifiedStatus = verifiedStatus.split("-")[1];
            api.getUtilityServiceContext({}, function (data) {
                var path = '/campaignStatsToCSV?verifiedstatus=' + verifiedStatus + '&idcampaign=' + api.getViewCache("id") + '&token=' + data.Token;
                console.log(path);

                $("<iframe/>").attr({
                    src: data.ServiceUrl + path,
                    style: "visibility:hidden;display:none"
                }).appendTo('body');

                /*$("<iframe/>").attr({
                    src: "http://localhost:9411" + path,
                    style: "visibility:hidden;display:none"
                }).appendTo('body');*/
                
            });
        },
        emailDetail: function (e) {
            var $target = $(e.target);
            var name = $target.closest("a").attr("class");
            $("#emailDetail").find("#btnToCSV").data("verifiedstatus", name);
            //console.log(name);
            var html = $target.closest("a").data("email");
            var value = parseFloat($target.closest("a").text());
            //console.log(value);

            if (api.getViewCache("activeEmail") == name) return false;
            else {
                $(".easy-pie-chart").data('easyPieChart').update(Math.round(value / api.getViewCache("totalEmail") * 100));
                $(".easy-pie-chart").find("span").html(html);

                $("#emailDetail .chat-box").show();
                $("#emailDetail .content").find(".row").hide().end().find("." + name).show();
                $("#massEmailInfo .action-nav-button").children("span").hide();
                $target.closest(".action-nav-button").children("span").show();

                api.setViewCache("activeEmail", name);
            }
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).closest("a").data("id");
            var navigateTo = $(e.currentTarget).closest("a").data("navigate");
            UIManager.navigateTo(navigateTo, { id: id });
        }

    });
});