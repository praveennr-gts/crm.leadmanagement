define(["uimanager", "addonmanager", "api", "backbone"], function (UIManager, AddonManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",
        initialize: function (options) {
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("activeEmail", null);
                api.setViewCache("totalEmail", null);
                api.setViewCache("id", options.id);
                me.render(options);
                UIManager.formatView(me);
            });
        },

        render: function (options) {
            var me = this;
            api.getContactGroups({}, function (contactGroups) {
                api.getMassEmailStats({ IdCampaign: api.getViewCache("id") }, function (response) {
                    //TODO: Question to Brian how do I map them and what is subscribed? i changed to unsubscribed ... 
                    if (response.Status) {
                        api.getMassEmailReciepientGroups({ idcampaign: api.getViewCache("id") }, function (responseData) {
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

                            // getting reciepient groups
                            if (responseData.Status) {
                                var groups = responseData.Data.groups;
                                var temp;
                                var displayGroups = [];
                                var idstatusgroups = groups["IdStatusGroups"];
                                var statusgroups = [];
                                if (idstatusgroups) {
                                    temp = idstatusgroups.split(",");
                                    var statusGroups = api.getLeadStatus();
                                    $.each(temp, function (ind, ele) {
                                        var lg = statusGroups.filter(function (g) {
                                            return g.Value == ele;
                                        });
                                        if (lg.length > 0) {
                                            statusgroups.push(lg[0].Key);
                                        }
                                    });

                                    displayGroups.push({ "name": "Lead Status Group", "value": statusgroups.join(",") });
                                }

                                var idleadtypegroups = groups["IdLeadTypeGroups"];
                                var leadtypegroups = [];
                                if (idleadtypegroups) {
                                    temp = idleadtypegroups.split(",");
                                    var leadTypeGroups = api.getLeadType();
                                    $.each(temp, function (ind, ele) {
                                        var lg = leadTypeGroups.filter(function (g) {
                                            return g.Value == ele;
                                        });
                                        if (lg.length > 0) {
                                            leadtypegroups.push(lg[0].Key);
                                        }
                                    });
                                    displayGroups.push({ "name": "Lead Type Group", "value": leadtypegroups.join(",") });

                                }

                                var taggroups = groups["IdTagGroups"];
                                if (taggroups) {
                                    displayGroups.push({ "name": "Tag Group", "value": taggroups });
                                }

                                var idcontactgroups = groups["IdContactGroups"];
                                var contactgroups = [];
                                if (idcontactgroups) {
                                    temp = idcontactgroups.split(",");

                                    $.each(temp, function (ind, ele) {
                                        var cg = contactGroups.filter(function (g) {
                                            return g.Key == ele;
                                        });
                                        if (cg.length > 0) {
                                            contactgroups.push(cg[0].Value);
                                        }
                                    });
                                    displayGroups.push({ "name": "Contact Group", "value": contactgroups.join(",") });
                                }
                                //api.setViewCache("groups", displayGroups);


                                // end getting reciepient groups
                                var data = $.extend({}, options, statsdata,
                                    {
                                        total: total,
                                        opened: opened,
                                        clicked: clicked,
                                        bounced: bounced,
                                        unsubscribed: unsubscribed,
                                        groups: displayGroups,
                                        wrapped: function () {
                                            return function (text, render) {
                                                var text = render(text);
                                                text = Math.round(text / total * 100) + "%";
                                                return text;
                                            };
                                        }
                                    });

                                api.setViewCache("totalEmail", total);

                                me.$el.html(UIManager.getTemplate({ template: "massemaildetail", data: data }));
                                UIManager.formatView(me);


                                $(".easy-pie-chart").easyPieChart({
                                    lineWidth: 8,
                                    size: 90,
                                    lineCap: "square",
                                    barColor: "#6e97aa",
                                    scaleColor: "#6B787F",
                                    animate: 600
                                });


                            }
                           

                        });
                    }

                });
            });
            return this;
        },

        events: {
            "click .action-nav-button": "emailDetail",
            "click #btnToCSV": "downloadCSV"
        },

        downloadCSV: function (e) {
            var $target = $(e.currentTarget);
            var verifiedStatus = $target.data("verifiedstatus");
            verifiedStatus = verifiedStatus.split("-")[1];
            api.getUtilityServiceContext({}, function (data) {
                var path = '/campaignStatsToCSV?verifiedstatus=' + verifiedStatus + '&idcampaign=' + api.getViewCache("id") + '&token=' + data.Token;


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

            var $target = $(e.currentTarget);
            var name = $target.find("a").attr("class");

            $("#emailDetail").find("#btnToCSV").data("verifiedstatus", name);

            var html = $target.find("a").data("email");
            var value = parseFloat($target.find("a").data("value"));

            if (api.getViewCache("activeEmail") == name) return false;

            else {

                $(".easy-pie-chart").data('easyPieChart').update(Math.round(value / api.getViewCache("totalEmail") * 100));
                $(".easy-pie-chart").find("span").html(html);

                $("#emailDetail .chat-box").show();
                $("#emailDetail .content").find(".row").hide().end().find("." + name).show();
                $("#massEmailInfo .action-nav-button").children(".label-green").hide();
                $target.closest(".action-nav-button").children(".label-green").show();

                api.setViewCache("activeEmail", name);
            }
        }

    });
});